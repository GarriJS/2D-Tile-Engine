using Engine.Debugging.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Debugging
{
	public sealed class DebugRuntimeTests
	{
		[Fact]
		public void DebugDrawRuntime_DrawsItsDrawables_ByDrawLayer()
		{
			var calls = new List<string>();
			var runtime = new DebugDrawRuntime { DrawLayer = 0 };
			runtime.AddDrawable(new RecordingDebugDrawable("top", calls, 5));
			runtime.AddDrawable(new RecordingDebugDrawable("bottom", calls, 1));

			runtime.Draw(new GameTime(), CreateDrawContext(new Mock<IDrawingService>()));

			Assert.Equal(["bottom draw", "top draw"], calls);
		}

		[Fact]
		public void DebugDrawRuntime_StopsDrawingADrawable_OnceItIsRemoved()
		{
			var calls = new List<string>();
			var runtime = new DebugDrawRuntime { DrawLayer = 0 };
			var drawable = new RecordingDebugDrawable("removed", calls, 1);
			runtime.AddDrawable(drawable);

			runtime.RemoveDrawable(drawable);
			runtime.Draw(new GameTime(), CreateDrawContext(new Mock<IDrawingService>()));

			Assert.Empty(calls);
		}

		[Fact]
		public void DebugDrawRuntime_ChangeDrawableLayer_MovesTheDrawable_AndSetsItsLayer()
		{
			var calls = new List<string>();
			var runtime = new DebugDrawRuntime { DrawLayer = 0 };
			var moved = new RecordingDebugDrawable("moved", calls, 1);
			runtime.AddDrawable(moved);
			runtime.AddDrawable(new RecordingDebugDrawable("other", calls, 5));

			runtime.ChangeDrawableLayer(9, moved);
			runtime.Draw(new GameTime(), CreateDrawContext(new Mock<IDrawingService>()));

			Assert.Equal(9, moved.DrawLayer);
			Assert.Equal(["other draw", "moved draw"], calls);
		}

		[Fact]
		public void DebugUpdateRuntime_UpdatesItsUpdateables_ByUpdateOrder()
		{
			var calls = new List<string>();
			var runtime = new DebugUpdateRuntime { UpdateOrder = 0 };
			runtime.AddUpdateable(new RecordingDebugDrawable("late", calls, 5));
			runtime.AddUpdateable(new RecordingDebugDrawable("early", calls, 1));

			runtime.Update(new GameTime());

			Assert.Equal(["early update", "late update"], calls);
		}

		[Fact]
		public void DebugUpdateRuntime_StopsUpdatingAnUpdateable_OnceItIsRemoved()
		{
			var calls = new List<string>();
			var runtime = new DebugUpdateRuntime { UpdateOrder = 0 };
			var updateable = new RecordingDebugDrawable("removed", calls, 1);
			runtime.AddUpdateable(updateable);

			runtime.RemoveUpdateable(updateable);
			runtime.Update(new GameTime());

			Assert.Empty(calls);
		}

		[Fact]
		public void DebugUpdateRuntime_ChangeUpdateableOrder_MovesTheUpdateable_AndSetsItsOrder()
		{
			var calls = new List<string>();
			var runtime = new DebugUpdateRuntime { UpdateOrder = 0 };
			var moved = new RecordingDebugDrawable("moved", calls, 1);
			runtime.AddUpdateable(moved);
			runtime.AddUpdateable(new RecordingDebugDrawable("other", calls, 5));

			runtime.ChangeUpdateableOrder(9, moved);
			runtime.Update(new GameTime());

			Assert.Equal(9, moved.UpdateOrder);
			Assert.Equal(["other update", "moved update"], calls);
		}
	}
}
