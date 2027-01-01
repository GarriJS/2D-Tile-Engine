using Engine.Audio.Models;
using Engine.Audio.Services;
using Engine.DiskModels;
using Engine.DiskModels.Audio;
using Engine.DiskModels.Audio.Abstract;
using Engine.RunTime.Services.Contracts;
using Moq;
using System.Text.Json;
using static EngineTests.Audio.AudioTestHelpers;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Audio
{
	public class SoundServiceTests
	{
		private static SoundService CreateService(List<object> holders, Mock<IRandomService>? randomService = null)
		{
			var assetService = CreateAssetService(holders, "jump", "step1", "step2", "taunt");
			randomService ??= new Mock<IRandomService>();
			var result = new SoundService(assetService.Object, randomService.Object, CreateLoggingService().Object);

			return result;
		}

		private static SimpleSoundModel CreateSimpleSoundModel(string soundEffectName, string track = "World")
		{
			var result = new SimpleSoundModel
			{
				SoundEffectName = soundEffectName,
				Track = track,
			};

			return result;
		}

		[Fact]
		public void GetSoundFromModel_BuildsASimpleSound_WithItsTrackAndSettings()
		{
			var service = CreateService([]);
			var model = new SimpleSoundModel
			{
				SoundEffectName = "jump",
				Track = "World",
				Volume = 0.5f,
				Pitch = -0.25f,
			};

			var result = service.GetSoundFromModel<SimpleSound>(model);

			Assert.Equal("jump", result.SoundEffectName);
			Assert.Equal(WorldTrack, result.Track);
			Assert.Equal((0.5f, -0.25f), (result.Volume, result.Pitch));
			Assert.NotNull(result.SoundEffect);
		}

		[Fact]
		public void GetSoundFromModel_ChecksOutTheSoundEffect_WithTheSimpleSoundAsTheHolder()
		{
			var holders = new List<object>();
			var service = CreateService(holders);

			var result = service.GetSoundFromModel(CreateSimpleSoundModel("jump"));

			Assert.Same(result, Assert.Single(holders));
		}

		[Fact]
		public void SimpleSoundModel_DefaultsToFullVolumeAndUnchangedPitch()
		{
			var model = new SimpleSoundModel();

			Assert.Equal((1f, 0f), (model.Volume, model.Pitch));
		}

		[Fact]
		public void GetSoundFromModel_Throws_WhenTheSoundEffectIsNotRegistered()
		{
			var service = CreateService([]);

			var exception = Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(CreateSimpleSoundModel("missing")));

			Assert.Contains("missing", exception.Message);
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		public void GetSoundFromModel_Throws_WhenASimpleSoundHasNoSoundEffectName(string? soundEffectName)
		{
			var holders = new List<object>();
			var service = CreateService(holders);
			var model = new SimpleSoundModel { SoundEffectName = soundEffectName!, Track = "World" };

			var exception = Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(model));

			Assert.Contains("sound effect name", exception.Message);
			Assert.Empty(holders);
		}

		[Theory]
		[InlineData(null)]
		[InlineData(" ")]
		public void GetSoundFromModel_Throws_WhenASimpleSoundHasNoTrack(string? track)
		{
			var holders = new List<object>();
			var service = CreateService(holders);

			var exception = Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(CreateSimpleSoundModel("jump", track!)));

			Assert.Contains("track", exception.Message);
			Assert.Empty(holders);
		}

		[Fact]
		public void GetSoundFromModel_BuildsSoundVariants_WithEachSound()
		{
			var service = CreateService([]);
			var model = new SoundVariantsModel { Sounds = [CreateSimpleSoundModel("step1"), CreateSimpleSoundModel("step2")] };

			var result = service.GetSoundFromModel<SoundVariants>(model);

			Assert.Equal(["step1", "step2"], result.Sounds.Select(e => e.SoundEffectName));
		}

		[Fact]
		public void GetSoundFromModel_SeedsSoundVariants_FromTheRandomService()
		{
			var randomService = new Mock<IRandomService>();
			randomService.Setup(e => e.GetRandomInt(int.MinValue, int.MaxValue))
						 .Returns(-1);
			var service = CreateService([], randomService);
			var model = new SoundVariantsModel { Sounds = [CreateSimpleSoundModel("step1")] };

			var result = service.GetSoundFromModel<SoundVariants>(model);

			Assert.Equal(uint.MaxValue, result.RandomState);
		}

		[Fact]
		public void GetSoundFromModel_Throws_WhenSoundVariantsHaveNoSounds()
		{
			var service = CreateService([]);

			Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(new SoundVariantsModel { Sounds = [] }));
			Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(new SoundVariantsModel { Sounds = null }));
		}

		[Fact]
		public void GetSoundFromModel_Throws_WhenSoundVariantsHaveAMissingSound()
		{
			var service = CreateService([]);
			var model = new SoundVariantsModel { Sounds = [CreateSimpleSoundModel("step1"), null!] };

			var exception = Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(model));

			Assert.Contains("missing sound", exception.Message);
		}

		[Fact]
		public void GetSoundFromModel_BuildsACuedSound_WhoseCuesEqualTheSharedInstances()
		{
			var service = CreateService([]);
			var model = new CuedSoundModel
			{
				Entries =
				[
					new CuedSoundEntryModel { Cue = "Jump", Sound = CreateSimpleSoundModel("jump") },
					new CuedSoundEntryModel { Cue = "Hurt", Sound = new SoundVariantsModel { Sounds = [CreateSimpleSoundModel("step1")] } },
				],
			};

			var result = service.GetSoundFromModel<CuedSound>(model);

			Assert.IsType<SimpleSound>(result.Sounds[JumpCue]);
			Assert.IsType<SoundVariants>(result.Sounds[HurtCue]);
		}

		[Fact]
		public void GetSoundFromModel_BuildsAnEmptyCuedSound_WhenItHasNoEntries()
		{
			var service = CreateService([]);

			var result = service.GetSoundFromModel<CuedSound>(new CuedSoundModel { Entries = null });

			Assert.Empty(result.Sounds);
		}

		[Fact]
		public void GetSoundFromModel_Throws_WhenACuedSoundRepeatsACue()
		{
			var service = CreateService([]);
			var model = new CuedSoundModel
			{
				Entries =
				[
					new CuedSoundEntryModel { Cue = "Jump", Sound = CreateSimpleSoundModel("jump") },
					new CuedSoundEntryModel { Cue = "Jump", Sound = CreateSimpleSoundModel("taunt") },
				],
			};

			var exception = Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(model));

			Assert.Contains("'Jump' more than once", exception.Message);
		}

		[Fact]
		public void GetSoundFromModel_Throws_WhenACuedSoundEntryHasNoCueOrSound()
		{
			var service = CreateService([]);
			var noCue = new CuedSoundModel { Entries = [new CuedSoundEntryModel { Cue = "", Sound = CreateSimpleSoundModel("jump") }] };
			var noSound = new CuedSoundModel { Entries = [new CuedSoundEntryModel { Cue = "Jump", Sound = null! }] };
			var missingEntry = new CuedSoundModel { Entries = [null!] };

			Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(noCue));
			Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(noSound));
			Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(missingEntry));
		}

		[Fact]
		public void GetSoundFromModel_Throws_WhenACuedSoundHoldsACuedSound()
		{
			var service = CreateService([]);
			var model = new CuedSoundModel
			{
				Entries = [new CuedSoundEntryModel { Cue = "Jump", Sound = new CuedSoundModel { Entries = [] } }],
			};

			var exception = Assert.Throws<InvalidCastException>(() => service.GetSoundFromModel(model));

			Assert.Contains(nameof(CuedSound), exception.Message);
		}

		[Fact]
		public void GetSoundFromModel_Throws_ForAModelItCanNotBuild()
		{
			var service = CreateService([]);

			var exception = Assert.Throws<ArgumentException>(() => service.GetSoundFromModel(new UnknownSoundModel()));

			Assert.Contains(nameof(UnknownSoundModel), exception.Message);
		}

		[Fact]
		public void GetSoundFromModel_Throws_WhenTheModelMakesAnotherType()
		{
			var service = CreateService([]);

			var exception = Assert.Throws<InvalidCastException>(() => service.GetSoundFromModel<CuedSound>(CreateSimpleSoundModel("jump")));

			Assert.Contains(nameof(SimpleSound), exception.Message);
		}

		[Fact]
		public void CuedSound_SurvivesAJsonRoundTrip()
		{
			var service = CreateService([]);
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(SoundBaseModel).Assembly);
			var options = new JsonSerializerOptions { TypeInfoResolver = resolver };
			var cuedSound = new CuedSound
			{
				Sounds = new()
				{
					[JumpCue] = CreateSimpleSound("jump"),
					[HurtCue] = new SoundVariants { Sounds = [CreateSimpleSound("step1"), CreateSimpleSound("step2")], RandomState = 1 },
				},
			};

			var json = JsonSerializer.Serialize(cuedSound.ToModel(), options);
			var model = JsonSerializer.Deserialize<SoundBaseModel>(json, options)!;
			var result = service.GetSoundFromModel<CuedSound>(model);

			Assert.Equal("jump", Assert.IsType<SimpleSound>(result.Sounds[JumpCue]).SoundEffectName);
			Assert.Equal(["step1", "step2"], Assert.IsType<SoundVariants>(result.Sounds[HurtCue]).Sounds.Select(e => e.SoundEffectName));
			Assert.Contains("\"cue\":\"Jump\"", json);
			Assert.Contains("\"track\":\"World\"", json);
		}
	}
}
