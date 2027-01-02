using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;

namespace EngineTests.Core.Initialization
{
	public sealed class FunctionServiceTests
	{
		[Fact]
		public void AddFunction_Throws_ForADuplicateNameOfTheSameType()
		{
			var service = new FunctionService();
			service.AddFunction<Func<string>>("Greet", () => "first");

			var exception = Assert.Throws<InvalidOperationException>(() => service.AddFunction<Func<string>>("Greet", () => "second"));

			Assert.Contains("'Greet'", exception.Message);
			Assert.Contains("Func<String>", exception.Message);
		}

		[Fact]
		public void AddFunction_AddsTheFunction_ForANewName()
		{
			var service = new FunctionService();

			service.AddFunction<Func<string>>("Greet", () => "hi");

			Assert.True(service.TryGetFunction<Func<string>>("Greet", out _));
		}

		[Fact]
		public void AddFunction_AllowsTheSameName_ForFunctionsOfDifferentTypes()
		{
			var service = new FunctionService();
			Func<string> greet = () => "hi";
			Func<int, int> triple = e => e * 3;

			service.AddFunction("Shared", greet);
			service.AddFunction("Shared", triple);

			Assert.Same(greet, service.GetFunction<Func<string>>("Shared"));
			Assert.Same(triple, service.GetFunction<Func<int, int>>("Shared"));
		}

		[Fact]
		public void AddFunction_GroupsAFunctionPassedAsADelegate_ByItsOwnType()
		{
			var service = new FunctionService();
			Func<int, int> triple = e => e * 3;
			Delegate untyped = triple;

			service.AddFunction("Triple", untyped);

			Assert.Same(triple, service.GetFunction<Func<int, int>>("Triple"));
		}

		[Fact]
		public void AddFunctions_AddsEveryFunctionInTheGroup_UnderTheGroupType()
		{
			var service = new FunctionService();
			Func<int, int> triple = e => e * 3;
			Func<int, int> halve = e => e / 2;
			var functions = new FunctionGroup<Func<int, int>>
			{
				["Triple"] = triple,
				["Halve"] = halve,
			};

			service.AddFunctions(functions);

			Assert.Same(triple, service.GetFunction<Func<int, int>>("Triple"));
			Assert.Same(halve, service.GetFunction<Func<int, int>>("Halve"));
		}

		[Fact]
		public void AddFunctions_Throws_WhenAFunctionOfTheSameTypeHasTheName()
		{
			var service = new FunctionService();
			service.AddFunction<Func<string>>("Greet", () => "first");
			var functions = new FunctionGroup<Func<string>>
			{
				["Greet"] = () => "second",
			};

			var exception = Assert.Throws<InvalidOperationException>(() => service.AddFunctions(functions));

			Assert.Contains("'Greet'", exception.Message);
		}

		[Fact]
		public void TryAddFunction_ReturnsTrue_ForANewName()
		{
			var service = new FunctionService();

			Assert.True(service.TryAddFunction<Func<string>>("Greet", () => "hi"));
		}

		[Fact]
		public void TryAddFunction_ReturnsFalse_AndKeepsTheFirstFunction_ForADuplicateName()
		{
			var service = new FunctionService();
			Func<string> first = () => "first";
			Func<string> second = () => "second";
			_ = service.TryAddFunction("Greet", first);

			var added = service.TryAddFunction("Greet", second);

			Assert.False(added);
			_ = service.TryGetFunction<Func<string>>("Greet", out var stored);
			Assert.Same(first, stored);
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		public void TryAddFunction_Throws_ForAMissingName(string? name)
		{
			var service = new FunctionService();

			Assert.ThrowsAny<ArgumentException>(() => service.TryAddFunction<Func<string>>(name!, () => "hi"));
		}

		[Fact]
		public void TryAddFunction_Throws_ForAMissingFunction()
		{
			var service = new FunctionService();

			Assert.Throws<ArgumentNullException>(() => service.TryAddFunction<Func<string>>("Greet", null!));
		}

		[Fact]
		public void TryGetFunction_ReturnsTheTypedFunction()
		{
			var service = new FunctionService();
			Func<int, int> triple = e => e * 3;
			_ = service.TryAddFunction("Triple", triple);

			var found = service.TryGetFunction<Func<int, int>>("Triple", out var typed);

			Assert.True(found);
			Assert.Equal(9, typed!(3));
		}

		[Fact]
		public void TryGetFunction_ReturnsFalse_WhenTheFunctionHasADifferentType()
		{
			var service = new FunctionService();
			_ = service.TryAddFunction<Func<int, int>>("Triple", e => e * 3);

			var found = service.TryGetFunction<Func<string>>("Triple", out var typed);

			Assert.False(found);
			Assert.Null(typed);
		}

		[Theory]
		[InlineData("Missing")]
		[InlineData("")]
		[InlineData(null)]
		public void TryGetFunction_ReturnsFalse_ForAMissingName(string? name)
		{
			var service = new FunctionService();
			_ = service.TryAddFunction<Func<int>>("Present", () => 1);

			var found = service.TryGetFunction<Func<int>>(name!, out var typed);

			Assert.False(found);
			Assert.Null(typed);
		}

		[Fact]
		public void GetFunction_ReturnsTheTypedFunction()
		{
			var service = new FunctionService();
			Func<int, int> triple = e => e * 3;
			service.AddFunction("Triple", triple);

			var result = service.GetFunction<Func<int, int>>("Triple");

			Assert.Same(triple, result);
		}

		[Theory]
		[InlineData("Missing")]
		[InlineData("")]
		[InlineData(null)]
		public void GetFunction_ThrowsNamingTheFunctionAndType_WhenNoneIsRegistered(string? name)
		{
			var service = new FunctionService();

			var exception = Assert.Throws<InvalidOperationException>(() => service.GetFunction<Func<int>>(name!));

			Assert.Contains($"'{name}'", exception.Message);
			Assert.Contains("No Func<Int32>", exception.Message);
		}

		[Fact]
		public void GetFunction_ThrowsNamingBothTypes_WhenTheFunctionHasADifferentType()
		{
			var service = new FunctionService();
			service.AddFunction<Func<int, int>>("Triple", e => e * 3);

			var exception = Assert.Throws<InvalidOperationException>(() => service.GetFunction<Action<string>>("Triple"));

			Assert.Contains("'Triple'", exception.Message);
			Assert.Contains("Func<Int32, Int32>", exception.Message);
			Assert.Contains("Action<String>", exception.Message);
		}
	}
}
