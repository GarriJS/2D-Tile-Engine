using Engine.Cameras.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Engine.Graphics.Models;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.RunTime.Services.Contracts;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using Xunit.Abstractions;
using static EngineIntegrationTests.Hosting.IntegrationTestHelpers;

namespace EngineIntegrationTests.Performance
{
	/// <summary>
	/// Measures real frames of the engine and writes a report to <c>TestResults/EngineIntegrationTests/frame-report.md</c>.
	/// </summary>
	/// <remarks>
	/// It takes a few seconds and its timings depend on the machine, so it only runs when the <c>ENGINE_FRAME_SCENARIO</c>
	/// environment variable is <c>1</c>, and never fails on a slow frame. It is for measuring, not for guarding.
	/// </remarks>
	[Collection(EngineCollection.Name)]
	public sealed class FrameScenarioTests(EngineHost engineHost, ITestOutputHelper output)
	{
		/// <summary>
		/// The environment variable that turns the scenario on.
		/// </summary>
		private const string EnableVariable = "ENGINE_FRAME_SCENARIO";

		/// <summary>
		/// How many frames run before measuring, so first-use costs such as loading the texture are left out.
		/// </summary>
		private const int WarmUpFrames = 60;

		/// <summary>
		/// How many frames are measured.
		/// </summary>
		private const int MeasuredFrames = 600;

		/// <summary>
		/// How many tiles wide and high the tile grid is.
		/// </summary>
		private const int GridSize = 100;

		/// <summary>
		/// The width and height of a tile, in pixels.
		/// </summary>
		private const int TileSize = 32;

		[SkippableFact]
		public void FrameScenario_WritesAReport_ForAnEmptySceneAndATileGrid()
		{
			Skip.IfNot(engineHost.IsAvailable, engineHost.UnavailableReason);
			Skip.IfNot("1" == Environment.GetEnvironmentVariable(EnableVariable), $"Set {EnableVariable}=1 to run the frame scenario.");

			var report = engineHost.Invoke(this.RunScenario);
			var reportPath = Path.Combine(GetResultsDirectory(), "frame-report.md");
			File.WriteAllText(reportPath, report);
			output.WriteLine(report);
			output.WriteLine($"Report written to {reportPath}");

			Assert.True(File.Exists(reportPath));
		}

		/// <summary>
		/// Measures an empty scene, then a grid of tiles in full frames and in the world draw alone, and builds the report.
		/// </summary>
		/// <param name="engine">The engine.</param>
		/// <returns>The report, in Markdown.</returns>
		private string RunScenario(Engine.Engine engine)
		{
			var worldDrawService = engine.Services.GetRequiredService<IRuntimeWorldDrawService>();
			var camera = engine.Services.GetRequiredService<ICameraService>().Camera;
			var emptyScene = this.MeasureFrames("Empty scene, full frames", () => engineHost.RunFrame(engine));
			var tiles = CreateTileGrid(engine);

			foreach (var tile in tiles)
				worldDrawService.AddDrawable(tile);

			try
			{
				var visibleArea = camera.VisibleArea;
				var visibleTiles = tiles.Count(e => visibleArea.Intersects(new Rectangle((int)e.Position.X, (int)e.Position.Y, TileSize, TileSize)));
				var gridFrames = this.MeasureFrames($"{tiles.Count:N0} tiles, full frames", () => engineHost.RunFrame(engine));
				var gameTime = new GameTime();
				var gridWorldDraw = this.MeasureFrames($"{tiles.Count:N0} tiles, world draw only", () => ((IDrawable)worldDrawService).Draw(gameTime));
				var result = BuildReport([emptyScene, gridFrames, gridWorldDraw], tiles.Count, visibleTiles, visibleArea);

				return result;
			}
			finally
			{
				foreach (var tile in tiles)
					worldDrawService.RemoveDrawable(tile);
			}
		}

		/// <summary>
		/// Runs the warm-up frames, then measures the time and managed allocations of each measured frame.
		/// </summary>
		/// <param name="name">What is measured.</param>
		/// <param name="frame">One frame of the work.</param>
		/// <returns>The measurement.</returns>
		private FrameMeasurement MeasureFrames(string name, Action frame)
		{
			for (var warmUp = 0; warmUp < WarmUpFrames; warmUp++)
				frame();

			var milliseconds = new double[MeasuredFrames];
			var collectionsBefore = GC.CollectionCount(0);
			var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
			var stopwatch = new Stopwatch();

			for (var index = 0; index < MeasuredFrames; index++)
			{
				stopwatch.Restart();
				frame();
				stopwatch.Stop();
				milliseconds[index] = stopwatch.Elapsed.TotalMilliseconds;
			}

			var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
			var collections = GC.CollectionCount(0) - collectionsBefore;
			Array.Sort(milliseconds);
			var average = milliseconds.Average();
			var result = new FrameMeasurement
			{
				Name = name,
				Frames = MeasuredFrames,
				AverageMilliseconds = average,
				MedianMilliseconds = milliseconds[MeasuredFrames / 2],
				SlowestMilliseconds = milliseconds[^1],
				AverageAllocatedBytes = allocated / MeasuredFrames,
				GarbageCollections = collections,
			};
			output.WriteLine($"Measured {name}");

			return result;
		}

		/// <summary>
		/// Creates a square grid of tiles in the world, each an independent graphic of one 32 pixel texture, starting at the
		/// world origin.
		/// </summary>
		/// <param name="engine">The engine.</param>
		/// <returns>The tiles, not yet added to any draw service.</returns>
		private static List<IndependentGraphic> CreateTileGrid(Engine.Engine engine)
		{
			var textureColors = new Color[TileSize * TileSize];

			for (var index = 0; index < textureColors.Length; index++)
				textureColors[index] = ((index / TileSize) + (index % TileSize)) % 2 == 0 ? Color.ForestGreen : Color.DarkGreen;

			RegisterTexture(engine, "integration_tile", TileSize, textureColors);
			var independentGraphicService = engine.Services.GetRequiredService<IIndependentGraphicService>();
			var result = new List<IndependentGraphic>(GridSize * GridSize);

			for (var row = 0; row < GridSize; row++)
				for (var column = 0; column < GridSize; column++)
				{
					var model = new IndependentGraphicModel
					{
						DrawLayer = 0,
						Position = new PositionModel
						{
							X = column * TileSize,
							Y = row * TileSize,
						},
						Graphic = new SimpleImageModel
						{
							TextureName = "integration_tile",
							TextureRegion = new TextureRegionModel
							{
								TextureRegionType = TextureRegionType.Simple,
								TextureBox = new Rectangle(0, 0, TileSize, TileSize),
							},
						},
					};
					var tile = independentGraphicService.GetIndependentGraphicFromModel(model);
					result.Add(tile);
				}

			return result;
		}

		/// <summary>
		/// Builds the report: one table row per measurement, and how many tiles were on screen.
		/// </summary>
		/// <param name="measurements">The measurements.</param>
		/// <param name="tileCount">How many tiles were drawn.</param>
		/// <param name="visibleTiles">How many tiles were inside the camera's visible area.</param>
		/// <param name="visibleArea">The camera's visible area.</param>
		/// <returns>The report, in Markdown.</returns>
		private static string BuildReport(FrameMeasurement[] measurements, int tileCount, int visibleTiles, Rectangle visibleArea)
		{
			var culture = CultureInfo.InvariantCulture;
			var builder = new StringBuilder();
			_ = builder.AppendLine("# Frame report");
			_ = builder.AppendLine();
			_ = builder.AppendLine(culture, $"Window {EngineHost.WindowWidth}x{EngineHost.WindowHeight}, vsync off, {WarmUpFrames} warm-up frames, then {MeasuredFrames} measured frames per row. Times depend on the machine; allocations are managed memory only.");
			_ = builder.AppendLine();
			_ = builder.AppendLine("| Scenario | Average ms | Median ms | Slowest ms | Bytes allocated per frame | Garbage collections |");
			_ = builder.AppendLine("|---|---|---|---|---|---|");

			foreach (var measurement in measurements)
				_ = builder.AppendLine(culture, $"| {measurement.Name} | {measurement.AverageMilliseconds:F3} | {measurement.MedianMilliseconds:F3} | {measurement.SlowestMilliseconds:F3} | {measurement.AverageAllocatedBytes:N0} | {measurement.GarbageCollections} |");

			_ = builder.AppendLine();
			_ = builder.AppendLine(culture, $"Tiles inside the camera's visible area ({visibleArea.X}, {visibleArea.Y}, {visibleArea.Width}x{visibleArea.Height}): {visibleTiles:N0} of {tileCount:N0}. Every tile is drawn whether or not it is on screen.");
			var result = builder.ToString();

			return result;
		}
	}
}
