using Engine.Core.Initialization.Services;

namespace EngineTests.Core.Initialization
{
	public class FunctionServiceTests
	{
		[Fact]
		public void AddFunction_Throws_ForADuplicateName()
		{
			var service = new FunctionService();
			service.AddFunction("Greet", () => "first");

			var exception = Assert.Throws<InvalidOperationException>(() => service.AddFunction("Greet", () => "second"));

			Assert.Contains("Greet", exception.Message);
		}

		[Fact]
		public void AddFunction_AddsTheFunction_ForANewName()
		{
			var service = new FunctionService();

			service.AddFunction("Greet", () => "hi");

			Assert.True(service.TryGetFunction("Greet", out var _));
		}

		[Fact]
		public void TryAddFunction_ReturnsTrue_ForANewName()
		{
			var service = new FunctionService();

			Assert.True(service.TryAddFunction("Greet", () => "hi"));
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
			_ = service.TryGetFunction("Greet", out Func<string>? stored);
			Assert.Same(first, stored);
		}

		[Fact]
		public void TryGetFunction_ReturnsTheStoredDelegate()
		{
			var service = new FunctionService();
			Func<int, int> double_ = e => e * 2;
			_ = service.TryAddFunction("Double", double_);

			var found = service.TryGetFunction("Double", out var function);

			Assert.True(found);
			Assert.Equal(6, function.DynamicInvoke(3));
		}

		[Fact]
		public void TryGetFunction_ReturnsFalse_ForAnUnknownName()
		{
			var service = new FunctionService();

			Assert.False(service.TryGetFunction("Missing", out var _));
		}

		[Fact]
		public void TryGetFunctionOfT_ReturnsTheTypedDelegate()
		{
			var service = new FunctionService();
			Func<int, int> triple = e => e * 3;
			_ = service.TryAddFunction("Triple", triple);

			var found = service.TryGetFunction("Triple", out Func<int, int>? typed);

			Assert.True(found);
			Assert.Equal(9, typed!(3));
		}

		[Fact]
		public void TryGetFunctionOfT_ReturnsFalse_WhenTheDelegateHasADifferentType()
		{
			var service = new FunctionService();
			_ = service.TryAddFunction("Triple", (Func<int, int>)(e => e * 3));

			var found = service.TryGetFunction("Triple", out Func<string>? typed);

			Assert.False(found);
			Assert.Null(typed);
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		public void TryGetFunctionOfT_ReturnsFalse_ForAMissingName(string? name)
		{
			var service = new FunctionService();

			var found = service.TryGetFunction(name!, out Func<int>? typed);

			Assert.False(found);
			Assert.Null(typed);
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		public void TryAddFunction_Throws_ForAMissingName(string? name)
		{
			var service = new FunctionService();

			Assert.ThrowsAny<ArgumentException>(() => service.TryAddFunction(name!, () => "hi"));
		}

		[Fact]
		public void TryAddFunction_Throws_ForAMissingFunction()
		{
			var service = new FunctionService();

			Assert.Throws<ArgumentNullException>(() => service.TryAddFunction("Greet", null!));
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
		public void GetFunction_ThrowsNamingTheFunction_WhenNoneIsRegistered(string? name)
		{
			var service = new FunctionService();

			var exception = Assert.Throws<InvalidOperationException>(() => service.GetFunction<Func<int>>(name!));

			Assert.Contains($"'{name}'", exception.Message);
			Assert.Contains("No function", exception.Message);
		}

		[Fact]
		public void GetFunction_ThrowsNamingBothTypes_WhenTheFunctionHasADifferentType()
		{
			var service = new FunctionService();
			service.AddFunction("Triple", (Func<int, int>)(e => e * 3));

			var exception = Assert.Throws<InvalidOperationException>(() => service.GetFunction<Action<string>>("Triple"));

			Assert.Contains("'Triple'", exception.Message);
			Assert.Contains("Func<Int32, Int32>", exception.Message);
			Assert.Contains("Action<String>", exception.Message);
		}
	}
}
