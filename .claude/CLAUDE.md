# Code style guide

Conventions observed in this codebase (C#, .NET 8, MonoGame). Match them when adding or modifying code.
## Solution layout (`src/`)

- `Engine` – core engine (controls, graphics, physics, runtime, disk models, initialization).
- `Common` – shared game-level features built on Engine (cursors, tiling, user interface).
- `BaseContent` – content/assets and content exporters.
- `LevelEditor` – the level editor application.
- `Tests/Mocks/EngineTests`, `Tests/Mocks/CommonTests`, `Tests/Mocks/LevelEditorTests` – xUnit tests that use mocks in place of the graphics device.
- `Tests/Integration/EngineIntegrationTests` – xUnit tests against the real engine, with a real window and graphics device (see the README).

Folders are organized by feature, then by kind: `Feature/Models`, `Feature/Services`, `Feature/Services/Contracts`, `Feature/Enums`, `Feature/Constants`. Namespaces match the folder path exactly (`Common.Tiling.Services.Contracts`).

## Files

- One top-level type per file, file named after the type.
- UTF-8 **with BOM** and **CRLF** line endings (see `.gitattributes`). Preserve this when editing; don't normalize.
- **Tabs** for indentation.
- Block-scoped namespaces (`namespace X { ... }`), not file-scoped. Everything inside is indented one level.
- `using` directives go above the namespace, sorted alphabetically with `System` namespaces last (after `Microsoft.*`). `using static` goes last. Test projects use implicit usings.
- Allman braces (opening brace on its own line).

## Modifier order

Use the standard C# order: **access modifier first**, then the other modifiers.

```csharp
public sealed class Foo
public static class Foo
public abstract class Foo
private readonly IFooService _fooService;
public required int Row { get; set; }
private static int Helper()
internal static ...
```

## Types

- Classes are `sealed` unless designed for inheritance.
- Services use **primary constructors** and an interface in a `Contracts` subfolder (`IFooService` in `Services/Contracts/`, `FooService` in `Services/`).
- Contract interfaces for lifecycle compose small marker interfaces: `IConfigure`, `ILoadContent`, `IPrepare`.
- Models use `public required` properties with `{ get; set; }` and are built with object initializers.
- Disk (serialization) models live in `DiskModels/` and end in `Model`. Live objects expose `ToModel()`; services expose `GetXFromModel(model)`. Private helpers that build one kind from its model use the same naming (`GetSimpleImageFromModel`), not `CreateX`.
- Enums: explicit values (`Start = 0`), a `[JsonConverter(typeof(JsonStringEnumConverter<T>))]` attribute when serialized.
- **Named types** (identifiers the project defines and the engine only compares, such as `CollisionType`) are one-line sealed records deriving from `NamedType` (`public sealed record CollisionType : NamedType;`), named `XType`. Projects declare shared instances in a static holder class (`CollisionTypes.WATER`, a `public static ... { get; }`). Disk models store the `Name` string, and services rebuild the record on load. Records are only for named types; other models stay classes.
- Collection expressions (`[]`) for initialization.

## Dependency fields

Fields that hold injected dependencies form **one contiguous block with no blank lines** between them, directly under the class brace, assigned from the primary-constructor parameter:

```csharp
public sealed class TileService(ICursorService cursorService, IAreaService areaService) : ITileService
{
	private readonly ICursorService _cursorService = cursorService;
	private readonly IAreaService _areaService = areaService;
```

## Naming

- Private fields: `_camelCase`. Properties, methods, types: `PascalCase`. Locals and parameters: `camelCase`.
- Constants: `PascalCase` for private `const` and private `static readonly` fields (`ScrollNotchPixels`); `UPPER_SNAKE_CASE` for public static constant properties (`TileConstants.TILE_SIZE`, a `public static ... { get; }`).
- Interfaces: `I` prefix; "capability" interfaces use `IAm...` / `IHave...` / `ICan...` / `IDo...` (`IAmSubDrawable`, `ICanBeSerialized`). Start-up phase interfaces are named `I<Verb>` after their phase, with a method of the same name (`IConfigure.Configure`, `ILoadContent.LoadContent`, `IPrepare.Prepare`).
- **Anything that holds a service ends in `Service`**: `fontService`, `_fontService`, never `font` or `fontSvc`. This applies to locals, parameters, and fields, including composition roots (`ServiceExporter`, initializers).
- **`Manager` is reserved for MonoGame game components.** A class deriving from `GameComponent` or `DrawableGameComponent` ends in `Manager`, lives in a `Managers/` folder, and is exposed through an `I...Service` interface. Everything that holds one still follows the `Service` rule above (`_runtimeDrawService`, not `_runtimeDrawManager`). Do not use `Manager` for other classes.
- Descriptive, full-word names. Avoid abbreviations except established ones (`Ui`, `FPS`).
- Tests: `Subject_Behavior_Condition` method names (`Column_StacksChildren_WithPaddingMarginAndGap`), `[Fact]` / `[Theory]` + `[InlineData]`.

## `this.`

Always qualify instance members with `this.` (fields, properties, methods): `this._cursorService`, `this.GetLocalTileCoordinates(...)`.

## Comments and docs

- **Disk models (`DiskModels/`, types ending in `Model`) do not get XML doc comments.** Don't add them, and don't remove their attributes.
- Every other type and member (including private fields, properties, and interface members) gets an XML doc comment, with `<summary>`, `<param>` for each parameter, and `<returns>`. Primary-constructor parameters are documented on the class.
- **Boilerplate docs are not required.** Don't write a `<remarks>` or summary that only restates the signature (for example "Initializes a new instance of the X"). A one-line `<summary>` is enough, and the `<param>`/`<returns>` tags stay. Spend prose only on what the name and signature don't already say: the why, constraints, side effects, or ordering requirements. Injected dependency fields (see "Dependency fields") and trivial members whose name says it all may omit docs.
- **Members that implement a documented interface member use `/// <inheritdoc />`** instead of repeating the interface's docs. This includes members that come from marker and capability interfaces (`LoadContent`, `Configure`, `Draw`, `ToModel`), and external interfaces such as `IDisposable`. The contract (summary, params, returns, exceptions, null results) is written once, on the interface; if an implementation documents more than the interface does, move that detail up to the interface. Detail that is only true of one implementation goes in a `<remarks>` under the `<inheritdoc />`. Overrides already follow this rule. Type-level docs on the implementing class stay, since they document the primary-constructor parameters.

```csharp
/// <inheritdoc />
/// <remarks>Loads every sprite font, as the service uses all of them for as long as it lives.</remarks>
public void LoadContent()
```

- Summary phrasing: properties `Gets or sets the ...` / `Gets the ...`; methods start with a verb (`Gets`, `Sets`, `Loads`, `Determines if`); booleans return `A value indicating whether ...`; types `Represents a ...`.
- Inline `//` comments are sparse and explain why. Existing markers: `//TODO ...`, `//LOGGING` (placeholder where logging would go).
- No `#region`.

## Control flow and expressions

- **Constant on the left for boolean comparisons**: `if (false == x)`, `if (true == dict.TryGetValue(...))`, `var result = true == this.List?.Contains(key);`. Used pervasively; follow it for new `bool` checks. Null checks use `is null` / `is not null`.
- Single-statement `if` and loop (`for`, `foreach`, `while`) bodies are **not braced** and sit on the next line, indented. This still applies when the condition wraps across several lines. Multi-line conditions wrap with each `&&`/`||` operand on its own line, parenthesized, aligned under the first.

```csharp
// Wrong
if ((row is null) ||
	(0 == row.Length))
{
	continue;
}

// Right
if ((row is null) ||
	(0 == row.Length))
	continue;
```

- See "Returns, jumps and function calls" below for `return`/`continue`/`break` and call-placement rules.
- `var` for locals. Use `out var`, pattern matching (`is X x`), `switch` expressions, `_ =` for discarded results, `ArgumentNullException.ThrowIfNull`.
- Object initializers put each property on its own line, even for small ones (`new Vector2 { X = ..., Y = ... }`). Trailing commas are inconsistent; either is acceptable.
- LINQ method syntax with single-letter lambda parameter `e` (`.Any(e => e.Subject == key)`), chained calls aligned.

## Returns, jumps and function calls

`return`, `continue` and `break` are treated alike: each stands on its own, set apart by a blank line.

Never resolve a function call inside a `return` statement or inside an object creation. Resolve it into a local variable first, then use the variable.

- **Returns:** `return` only returns a variable, literal, or other value that needs no call or object creation. Not `return this.GetFoo();`, `return a.Bar(b);` or `return new SubArea { ... };`.
- **Property accessors are exempt.** A `get`/`set` (including expression-bodied ones such as `{ get => this.Coordinates.ToPoint(); }`) may call functions directly.
- **Object creation:** object initializers, constructor arguments and collection expressions use variables, not function calls, for their values.
- **Index only variables.** Never apply an indexer to the result of a call (`this.GetSources()[assetName]`). Resolve the call into a local variable and index that, or add a method that takes the key and does the lookup (`this.GetSource(assetName)`). Chained indexers on a variable or property (`this.TextureRegions[0][0]`) are fine.
- **A `return`, `continue` or `break` is always separated from the other logic in the method by a blank line.** The only exception is when it is the sole statement in the method or block (including the body of an `if`, such as `if (x is null)` followed by `continue;`).

```csharp
// Wrong
return this._graphicService.GetGraphicFromModel(tileModel.Graphic);

var tile = new Tile
{
	Graphic = this._graphicService.GetGraphicFromModel(tileModel.Graphic),
};

// Right
var graphic = this._graphicService.GetGraphicFromModel(tileModel.Graphic);
var tile = new Tile
{
	Graphic = graphic,
};

return tile;
```

A new object is assigned to a variable before it is returned, including in early-exit guards:

```csharp
// Wrong
if ((this.TextureRegions is null) ||
	(0 == this.TextureRegions.Length))
{
	return new SubArea
	{
		Width = 0,
		Height = 0,
	};
}

// Right
if ((this.TextureRegions is null) ||
	(0 == this.TextureRegions.Length))
{
	var emptyArea = new SubArea
	{
		Width = 0,
		Height = 0,
	};

	return emptyArea;
}
```

Compute into a local (named `result` when it is the method's value), then `return result;`.

## Blank lines

- Blank line between members, and between logical steps within a method.
- No blank line between consecutive dependency fields (see above).

## Composition roots

`ServiceExporter` / `ServiceInitializer` resolve earlier-layer services with `GetRequiredService<T>()` into `xService` locals, construct new services in dependency order, and return the registration array. Registration order determines configuration and content-loading order.

## Tests

xUnit in `Tests/Mocks/EngineTests` / `Tests/Mocks/CommonTests` / `Tests/Mocks/LevelEditorTests`, mirroring the source folder structure; tests against the real engine go in `Tests/Integration/EngineIntegrationTests`. Shared helpers live in a `...TestHelpers` static class imported with `using static`. Use arrange / act / assert separated by blank lines.

# Project reviews

The project reviews are in `Reviews/`. Before writing or updating one, read `.claude/REVIEW_GUIDE.md` and follow it.
