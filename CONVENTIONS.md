# Conventions & Naming Approaches

This document captures the naming, code, XAML, settings and project-structure
conventions used across the solution (`Calculator.sln`: `CalculatorApp`,
`Calculator`, `Essentials`, `Tests`). The conventions below reflect the actual
codebase, so existing code and new code match them.

---

## 1. C# Naming Conventions

| Kind | Convention | Example |
|---|---|---|
| Private instance fields | `_camelCase` | `_entry`, `_presets`, `_tapCount` |
| Private `static readonly` | `PascalCase` (treated as constants) | `Mapper`, `AmoledColors`, `LanczosGammaCoefficients` |
| Private `const` | `PascalCase` | `MaxFontFactor`, `DefaultDecimalSeparator` |
| `public` / `protected` / `internal` members (properties, `BindableProperty` fields, singletons) | `PascalCase` | `PreviewBordersColor`, `IsToggledProperty`, `PiToken.Instance` |
| Interfaces | `I` prefix + noun | `IGridViewModel`, `IStorage<T>`, `IReload`, `IPopupMenu` |
| Local variables | `camelCase` | `firstToken`, `logicalPosition`, `insertIndex` |
| Method parameters | `camelCase` | `fontFamily`, `availableWidth`, `source` |
| Type parameters | `T`, `TResult`, descriptive when constrained | `IStorage<T>`, `Result<TValue>` |

### Variable name quality

Names should express **what the value is**, not just abbreviate or echo its type.

- Prefer a noun that states the role: `minSize`/`maxSize`/`bestSize` → best font size;
  `firstToken`/`lastToken` → first/last number token of a sequence.
- Name loop/binary-search values by role: `low`/`high`/`midIndex`/`firstIndex`, not `lo`/`hi`/`first`.
- Name split substrings by meaning: `mantissa`/`exponentPart`/`exponentSign`, not `leftE`/`rightE`/`next`.
- Name collection sizes by what they count: `insertCount`, `addedLength`, not bare `count`.
- Avoid: `val`, `first`, `last`, `start`, `best`, `mid` used alone when a role exists
  (`value`, `firstToken`, `lastToken`, `startIndex`, `bestSize`, `midSize`).
- Legitimate exceptions: standard loop counters (`i`), coordinates (`x`, `y`, `row`, `column`),
  event args (`e`, `sender`), and framework-required overrides.

### Files and types

- File name matches the primary type: `LayoutSettings.cs`, `StepSliderSetting.xaml`,
  `NumeralSystemConverter.cs`.
- Interfaces live in their own file named after them: `ITextExtensions.cs`, `IReload.cs`.
- Small, tightly related types may share one file when one is the clear subject
  (`AnimationSettings.cs` also declares the three animation enums; `Categories.cs`
  holds the button view-model categories). Split only when the file stops reading
  as one topic.
- XML docs/comments are used sparingly; names carry the intent.

## 2. Naming Approaches (behavioral patterns)

### BindableProperty change callbacks: `On<Property>Changed`

Every `BindableProperty.Create(..., propertyChanged: ...)` callback is named after the
property it observes: `property + Changed`, prefixed with `On`.

```csharp
public static readonly BindableProperty PreviewBordersColorProperty =
    BindableProperty.Create(
        nameof(PreviewBordersColor),
        typeof(Color),
        typeof(MyControl),
        defaultValue: Colors.Transparent,
        propertyChanged: OnPreviewBordersColorChanged);

private static void OnPreviewBordersColorChanged(
    BindableObject bindable, object oldValue, object newValue) => RedrawGrid(bindable);
```

- **One callback per property.** Sharing one callback across properties is avoided; shared
  logic belongs in a private helper (e.g., `RedrawGrid`, `RebuildItems`).
- Callback methods are `private static`.
- `BindableProperty.Create` always uses `nameof(Property)` and an explicit declaring type.
  Match the surrounding style for argument labels: `defaultValue:` and
  `defaultBindingMode:` are written out when used.

### Commands: `<Action>Command`, action-named

Commands express the intent of the action they perform, and their bodies are plain action
methods with the same verb.

```csharp
public ICommand EvaluateCommand { get; }
// ...
EvaluateCommand = new Command<IInputOutput>(Evaluate);
// ...
private void Evaluate(IInputOutput inputOutput) { ... }
```

| Command | Body |
|---|---|
| `ToggleAngleModeCommand` | `ToggleAngleMode` |
| `ClearInputCommand` | `ClearInput` |
| `DeleteTokenCommand` | `DeleteToken` |
| `EvaluateCommand` | `Evaluate` |
| `ToggleInverseModeCommand` | `ToggleInverseMode` |
| `CopyErrorsCommand` | `CopyErrors` |
| `DeleteAllCommand` | `DeleteAllItems` |

- Use the framework `Command`/`Command<T>` with a method group; this project does not use
  an MVVM source generator.
- When the body name is more specific, keep the command named after the action
  (`DeleteAllCommand` → `DeleteAllItems`).
- View models implement `INotifyPropertyChanged` directly with a private
  `OnPropertyChanged([CallerMemberName] string? propertyName = null)` helper.

### Event handlers: `On<Event>`, named after the event

Handler methods are named after the event they handle.

- `Clicked` → `OnClicked`, `OnTitleClicked`, `OnOpenClicked`, `OnNavigateClicked`
- `Loaded` → `OnLoaded`, `TextChanged` → `OnTextChanged`, `SizeChanged` → `OnSizeChanged`
- `StartInteraction` / `DragInteraction` / `EndInteraction` → `OnStartInteraction`,
  `OnDragInteraction`, `OnEndInteraction`
- Collection changes → `OnItemsCollectionChanged`
- `PropertyChanged` handlers → `OnPropertyChanged`

### Verb prefixes say what the method does

The leading verb is meaningful and should be kept consistent:

| Prefix | Meaning | Examples |
|---|---|---|
| `Get` | pure lookup/calculation, no side effects | `GetFontSize`, `GetCornerRadius`, `GetCurrentSize`, `GetColorByName` |
| `Create` / `Build` | construct a new object/graph | `Create`, `BuildDecimalPreview`, `BuildENotationPreview` |
| `Load` | read state from a store/asset | `LoadColorRoles`, `LoadFromModel`, `LoadReleaseNotesAsync` |
| `Resolve` | choose a value from several sources | `ResolveButtonColors` |
| `Apply` | write derived/shared state | `ApplyScale`, `ApplyOrientation`, `ApplyAndNotify` |
| `Update` | recalculate the state of an existing control | `UpdateCornerRadius`, `UpdateFontSize`, `UpdateContent` |
| `Sync` | align existing children with a value | `SyncOptionStates` |
| `Rebuild` | recreate children/items | `RebuildItems` |
| `Notify` | raise change notifications | `NotifyAllSizeScales` |
| `Toggle` | flip a boolean or two-state mode | `ToggleAngleMode`, `ToggleInverseMode` |
| `Show` | display UI/dialog | `ShowColorPicker` |
| `On` | framework event callback only | `OnClicked`, `OnSizeAllocated` |

### Others

- User-visible strings live in code-behind/`x:Static` sources (e.g., `fonts:MaterialSymbols`),
  not inline magic strings.
- A command property and its body share the same verb: `ToggleAngleModeCommand` executes
  `ToggleAngleMode`, `CopyErrorsCommand` executes `CopyErrors`. Never name them
  `On…Requested` or use past-tense verbs.
- UI icons are referenced through the `MaterialSymbols` constants
  (`{x:Static fonts:MaterialSymbols.Grid}`), never raw glyph strings.

## 3. XAML Conventions

### Resource layers: `Colors.xaml`, `Typography.xaml`, `Styles.xaml`

Resources are split by responsibility and merged in this order in `App.xaml`:

1. `Resources/Styles/Colors.xaml` — semantic color slots only. The `<Color x:Key="…"/>`
   entries are intentionally value-less; `AppearanceSettings` writes the resolved colors
   into the application resource dictionary at runtime.
2. `Resources/Styles/Typography.xaml` — `x:Double` size keys and the `AppFont` string.
   Keys mirror the `TypographySettings` size constants/properties
   (`DefaultFontSize`, `InputSize`, `IconSize`, …). `TypographySettings.ApplyScale()`
   updates these values; code that needs the current number uses
   `TypographySettings.GetCurrentSize(key, defaultSize)`.
3. `Resources/Styles/Styles.xaml` — all keyed and implicit styles. This is the only file
   that may contain color/typography `DynamicResource` references.

### Resources: `DynamicResource` lives only in `Styles.xaml`

`DynamicResource` is used **only** inside `CalculatorApp/Resources/Styles/Styles.xaml`
(keyed/implicit styles). Pages and controls reference those styles via
`Style="{StaticResource <Key>}"` — never use `DynamicResource` directly in a page.

Shared visuals used by pages are keyed styles in `Styles.xaml` (`PrimaryIcon`,
`TertiaryButton`, `ErrorButton`, `ExceptionLogHeader`, …) and are consumed with
`StaticResource`.

- When a value must stay live (theme color, scaled font size, app font), expose it through
  a style in `Styles.xaml` and apply that style in the page.
- Add a dedicated style when a control needs a live resource that is not part of its
  implicit style — e.g. the layout-preview canvas gets the app font through
  `LayoutPreviewCanvas`:

  ```xml
  <Style x:Key="LayoutPreviewCanvas" TargetType="display:CalculatorLayoutPreview">
      <Setter Property="FontFamily" Value="{DynamicResource AppFont}"/>
  </Style>
  ```

  and the page uses `Style="{StaticResource LayoutPreviewCanvas}"`.
- Constants, fonts, enums and `Type` values use `x:Static` / `x:Type` instead of resources.

### Style keys and composition

- Keyed style names are PascalCase role names: `PrimaryButton`, `SettingName`,
  `SettingDescription`, `ShellTitle`, `LayoutPreviewCanvas`, `HistoryItem`.
- Give custom controls an **implicit** style so every instance picks up the shared
  background/typography without repeating it in pages:

  ```xml
  <Style TargetType="options:OptionsSetting" ApplyToDerivedTypes="True">
      <Setter Property="BackgroundColor" Value="{DynamicResource SurfaceContainerHigh}"/>
  </Style>
  ```

  `ApplyToDerivedTypes="True"` is used when a style should also cover
  `ExpandableOptionsSetting`/`ExpandableToggleSetting`.
- Compose with `BasedOn="{StaticResource ParentKey}"` instead of copying setters
  (`SettingsIcon` is based on `Icon`, `PrimaryIcon` on `Icon`, …).

### Setting-row rounding convention

Settings rows are visually grouped. Within a group:

| Position | `CornerRadius` |
|---|---|
| first row | `15, 15, 5, 5` |
| middle rows | `5, 5, 5, 5` |
| last row | `5, 5, 15, 15` |
| single row | `15, 15, 15, 15` |

A `SettingSubheader` label starts a new group. Apply the radius directly on the
setting control, not on a wrapper.

### Self-binding custom controls

Reusable setting controls are `ContentButton` subclasses whose XAML binds to itself:

- The root declares `x:Name="Root"` and `x:DataType` for its own type.
- Inner labels bind with `{Binding Source={x:Reference Root}, Path=…}` so the control's
  `BindingContext` stays free for the page's settings model.
- Children that the code-behind drives get an `x:Name` (`Switch`, `Options`,
  `IndicatorView`).
- Event handlers are wired on the root (`Clicked="OnClicked"`) or on the child that
  owns the interaction.
- All reusable controls expose the same triple: `Icon`, `Name`, `Description`, plus their
  value property (`IsToggled`, `Value`, `SelectedOption`, …). Value properties that two-way
  bind use `defaultBindingMode: BindingMode.TwoWay`.

### `xmlns:` aliases match the namespace they point to

Alias prefixes mirror the folder/namespace they resolve to; keep every alias in sync with
its target namespace.

| Alias | Namespace |
|---|---|
| `buttons` | `...Calculator.Buttons` |
| `base` | `...Settings.Base` or the base type namespace in use |
| `display` | `...MainGrid.Display` |
| `history`, `input`, `output`, `page` | the corresponding sub-folder namespaces |
| `options`, `toggle`, `stepSlider`, `pageNavigation`, `expandable` | `...Settings.Types.*` |
| `fonts` | `CalculatorApp.Resources.Fonts` |
| `contentButton` | `...PlatformShared.Visuals.ContentButton` |

### Compiled bindings

- Pages, data templates and self-binding controls declare `x:DataType` so bindings are
  compiled.
- When a binding reaches through `x:Reference` to a different type, specify the target
  type inline: `Path=ClickAnimation, x:DataType='options:OptionsSetting'`.
- `BindingContext` is assigned once in the page constructor to the injected settings/view
  model; avoid per-control `BindingContext` assignments.

### Multi-value attributes

Comma-separated values in XAML attributes use a space after each comma. This
applies to values such as `CornerRadius`, `Padding`, `Margin`, `RowDefinitions`,
`ColumnDefinitions`, and `StrokeShape` arguments:

```xml
<Border CornerRadius="15, 15, 5, 5" Padding="12, 10"/>
```

Do not put the values together, e.g. `CornerRadius="15,15,5,5"`.

### Grid star sizing

Always write the number in star-sized rows/columns, even for a single share. Use `1*`,
never a bare `*`.

```xml
<Grid RowDefinitions="Auto, 1*, Auto" ColumnDefinitions="1*, 1*"/>
```

Use explicit proportions when the ratio is not `1` (`0.25*, 0.75*`, `1*, 3*`, `1.5*, 1*`).

### Indentation & attribute layout

- One nesting level = **4 spaces**;
- `xmlns` declarations come first on the root element, then `x:Class` /
  `x:DataType` / event-handler attributes.
- XAML uses LF endings and a final newline, same as C#.
- Enforced by `.editorconfig` (`[*.xaml]`, `indent_size = 4`) and
  `Calculator.sln.DotSettings` (XmlFormatterSettings).

## 4. Settings & Preferences Architecture

Settings are modeled as one plain class per settings domain, one page per class, and
one persisted preference per property.

### `*Settings` model

```csharp
public class LayoutSettings(
    IPreferences preferences,
    CustomModelStorage customModelStorage,
    SimpleGridViewModel simpleGridViewModel,
    MixedGridViewModel mixedGridViewModel)
    : INotifyPropertyChanged, IReload
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
```

- Constructor injection only; primary constructors are preferred for settings classes.
- Implement `INotifyPropertyChanged` directly and `IReload` when the class reads persisted
  state.
- `Reload()` re-reads every property from `IPreferences` with an explicit default. It is
  called once at startup (via `IReadOnlyList<IReload>`), before the shell is created.
- Settings classes are registered as singletons in `App/Extensions/IServiceCollectionExtensions.cs`
  (`AddSettings()`), and also added to the `IReadOnlyList<IReload>` registration.

### Constants for bounded values

Every range/choice exposes named constants next to the property:

```csharp
public const double MinRoundness = 0;
public const double MaxRoundness = 1;
public const double DefaultRoundness = 1;
public const double RoundnessStep = 0.05;
```

- Naming: `Min<Name>`, `Max<Name>`, `Default<Name>`, `<Name>Step`.
- Visible groups for conditional rows are exposed as `Required<Name>`
  (`RequiredLayoutForCustomModel`, `RequiredThousandForDecimalSeparator`).
- Pages bind these constants with `{x:Static ...}` instead of repeating literals, so the
  slider and the model clamp from one source of truth.

### Persisted property pattern

```csharp
public double Roundness
{
    get;
    set
    {
        field = Math.Clamp(value, MinRoundness, MaxRoundness);
        preferences.Set(nameof(Roundness), field);
        OnPropertyChanged();
    }
}
```

- Use the C# `field` keyword for auto-property backing; do not declare a separate
  `_camelCase` field for simple settings.
- Compute/normalize first (`Math.Clamp`, `Snap`, rounding), store the normalized value,
  then persist it, then notify.
- The preference key is always `nameof(Property)` — never a string literal. Compound or
  conditional keys (per theme, per role, …) are built by private helpers from named
  `const` prefixes (`GetManualColorKey`, `GetColorPresetKey`), not inline interpolation.
- Enums persist as `(int)value` and read back with an explicit cast.
- Guard no-op updates when the setter drives expensive work
  (`if (field == value) return;`, or an epsilon check for doubles).
- Computed/read-only properties use expression bodies and raise their own notification
  from the setter of the property they depend on.
- Persist only the current key. Do **not** add migration code or superseded-key constants
  for replaced preferences.

### Choosing a setting control

Pick the control from the shape of the value; do not build a raw layout for standard
settings.

| Need | Control | Bindings |
|---|---|---|
| Adjustable number in a range | `StepSliderSetting` | `Value`, plus `Minimum`, `Maximum`, `Step`, `ResetValue` |
| 0–1 fraction shown as a percentage | `StepSliderSetting` with `IsPercent="True"` | `Value` |
| One option from a fixed set (enum) | `OptionsSetting` | `SelectedOption` |
| Boolean on/off | `ToggleSetting` | `IsToggled` |
| Navigate to another settings page | `PageNavigationSetting` | `Route="{x:Type ...}"` |
| Open an external app/URL | `OpenExternalAppSetting` | `Uri` |
| Pick a color | `ColorWheelSetting` | `Color` |
| Show/hide rows based on an enum option | `ExpandableOptionsSetting` | `SelectedOption`, `ExpandableValues`, `ExpandableView`, `NonExpandableView` |
| Show/hide rows based on a toggle | `ExpandableToggleSetting` | `IsToggled`, `ToggledBehavior`, `ExpandableView`, `NonExpandableView` |
| Composite preview/editor specific to a domain | derive from `ContentButton` and give it its own implicit/keyed style (e.g. `NumberPreview`) | domain-specific |

All of these live in `Pages/Settings/Types/` (or the owning domain folder) and share the
`Icon`/`Name`/`Description` triple and the implicit settings background style.

### StepSlider conventions

- Use `StepSliderSetting` for **every** numeric range; do not use a raw `Slider` in a
  settings page.
- Bind `Minimum`, `Maximum`, `Step` and `ResetValue` to `x:Static` constants.
- `Step` is the smallest user-visible increment: `0.05` for fractions, `0.5` for spacing,
  `1` for integer counts.
- `IsPercent="True"` formats the value as `value * 100` with a `%` suffix; use it for
  0–1 factors (roundness, font scale).
- Integer-backed values need the `IntToDoubleConverter` and the `Double` markup extension:

  ```xml
  <stepSlider:StepSliderSetting
      Minimum="{stepSlider:Double {x:Static history:HistorySettings.MinMaxEntryCount}}"
      Maximum="{stepSlider:Double {x:Static history:HistorySettings.MaxMaxEntryCount}}"
      ResetValue="{stepSlider:Double {x:Static history:HistorySettings.DefaultMaxEntryCount}}"
      Step="{stepSlider:Double {x:Static history:HistorySettings.EntryCountStep}}"
      Value="{Binding MaxEntryCount, Converter={StaticResource IntToDoubleConverter}}"/>
  ```

### Settings page pattern

```csharp
public partial class LayoutSettingsPage
{
    public LayoutSettingsPage(LayoutSettings layoutSettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = layoutSettings;
    }
}
```

- Derive from `SettingsBasePage`; pass `AnimationSettings` to the base constructor.
- Root attributes: `x:DataType="<domain>:XSettings"` and `Header="…"`.
- Put rows in a `VerticalStackLayout` under `SettingsBasePage.SettingsContent`.
- Group rows with `<Label Style="{StaticResource SettingSubheader}" Text="…"/>`.
- Use `x:Name` on a page only when a binding needs `x:Reference` back to a page property
  (e.g. `DerivedRoot` for `LayoutHeight`).
- Register the page as transient in `AddPages()` and register its route in the `AppShell`
  constructor with `Routing.RegisterRoute(nameof(XSettingsPage), typeof(XSettingsPage))`.
- Top-level settings pages are linked from `AllSettingsPage` (grouped under
  `General` / `Calculator` subheaders) with a `PageNavigationSetting`; sub-pages (color
  roles, per-category font sizes, custom layout) are linked from their parent page.

### Settings rows are declared, not composed

`SettingsBasePage` walks its content tree and applies the shared click animation and
expandable transitions. Because of that, use the reusable setting controls as direct
children (or inside a `VerticalStackLayout`) and let the base page decorate them; do not
hand-wire animation bindings per row.

## 5. Project-Structure Conventions

### Solution layout

```
Calculator.sln
├─ Essentials/      pure primitives: tokens, numerics, result/error types   (net11.0)
├─ Calculator/      expression model, parsing, composition, operators        (net11.0)
├─ CalculatorApp/   MAUI UI and Android platform code                        (net11.0-android)
└─ Tests/           NUnit tests for the portable projects                    (net11.0)
```

Dependency direction: `Essentials ← Calculator ← CalculatorApp`, and `Tests → Calculator`
(which brings `Essentials` transitively). Keep MAUI types out of `Calculator` and
`Essentials`.

### `CalculatorApp` folder layout

| Folder | Responsibility |
|---|---|
| `App/` | Composition root: `MauiProgram.cs`, `Base/` (`App`, `AppShell`, `AppShellItem`), `Extensions/` (DI, handlers, fonts) |
| `Pages/` | Feature-first UI, one folder per page/feature |
| `Pages/Calculator/` | `Buttons/`, `History/{Converters,Storage}/`, `Input/`, `Output/`, `Page/`, `MainGrid/{Cells,Display,Models,Parts}/` |
| `Pages/Converter/` | Converter page, display and keypad |
| `Pages/Settings/` | `Base/` (shared page + preferences), `Types/` (reusable setting controls), one folder per settings domain |
| `PlatformShared/` | Abstractions portable code depends on: `Services/` interfaces, `Visuals/` custom controls |
| `Platforms/Android/` | Implementations and MAUI handlers: `Handlers/`, `Popups/<Feature>/`, `Appearance/`, `ColorWheel/`, `Menus/`, `Shell/`, `Extensions/`, `Behaviors/`, `Common/` |
| `Resources/` | `Styles/`, `Fonts/`, `AppIcon/`, `Splash/` |

- A feature folder holds its page (`XPage.xaml` + `XPage.xaml.cs`), its view model
  (`XViewModel.cs`), and supporting types. Do not scatter one feature across the tree.
- `Pages/Settings/<Domain>/` holds the pair `<Domain>Settings.cs` +
  `<Domain>SettingsPage.xaml(.cs)`. Shared controls go in `Pages/Settings/Types/<Control>/`.
- `PlatformShared` contains no Android types; it defines the interface or portable custom
  control, while `Platforms/Android` supplies the platform behavior.
- Android handlers live in `Platforms/Android/Handlers/` and are registered in
  `App/Extensions/MauiAppBuilderExtensions.cs` (`ConfigureHandlers`).

### File naming

| Suffix | Meaning | Example |
|---|---|---|
| `*Settings.cs` | persisted settings model | `LayoutSettings.cs`, `TypographySettings.cs` |
| `*SettingsPage.xaml(.cs)` | settings UI for a model | `HistorySettingsPage.xaml` |
| `*ViewModel.cs` | bindable state/commands | `CalculatorPageViewModel.cs` |
| `*Page.xaml(.cs)` | top-level/navigation page | `ConverterPage.xaml` |
| `I*.cs` | abstraction | `IGridViewModel.cs`, `IStorage.cs` |
| `*Extensions.cs` | extension members/helpers | `MauiAppBuilderExtensions.cs` |
| `*Converter.cs` | `IValueConverter` / JSON converter | `IntToDoubleConverter.cs`, `CellRangeJsonConverter.cs` |
| `*Handler.cs` | MAUI handler | `StepSliderHandler.cs` |
| `*Storage.cs` | persistence adapter | `CustomModelStorage.cs`, `AppearanceSchemeStorage.cs` |
| `*Dialog.cs` / `*PopupMenu.cs` | platform dialog/menu implementation | `ChangeLogDialog.cs` |
| `*Behavior.cs` | platform behavior | `AndroidBottomInsetBehavior.cs` |

### Tests

- NUnit (`[TestFixture]`, `[Test]`, `[TestCase]`, `[SetUp]`), not xUnit.
- Folder mirrors the subject area: `Tests/Expression`, `Tests/Nodes`, `Tests/Numerics`,
  `Tests/Tokens`. One test class per subject: `<Subject>Tests.cs`.
- Test names are assertive sentences: `AdditionOfTwoNumbersIsEvaluated`,
  `FormatZeroReturnsZeroForEverySystem`, `ExponentiationIsEvaluatedRightToLeft`.
- Group related assertions in `using (Assert.EnterMultipleScope()) { … }`.
- Use `[TestCase(...)]` for table-driven cases; use seeded random/property tests for
  invariants (`RandomKeystrokesNeverMakeTheEvaluatorThrow(int seed)`).
- Shared helpers for a subject live in the same folder (`TokenSession`,
  `ExpressionNodeComparer`).
- Run `dotnet test Tests/Tests.csproj`; the portable projects must stay testable without a
  device/emulator.

## 6. C# Formatting & Structural Conventions

### Indentation, line endings, encoding

- **4 spaces** per level; continuation lines indent **4 spaces** past the construct
  they wrap — no alignment to the opening parenthesis.
- UTF-8, LF endings, final newline. Enforced by `.editorconfig` (`root = true`,
  `[*]` defaults) and the shared `Calculator.sln.DotSettings`. The per-user
  `Calculator.sln.DotSettings.user` stays local and untracked.

### Braces: Always present

- `{` goes on its **own line** for types, methods, properties, accessors, and
  control flow. `else`, `catch`, `finally`, and do-`while` open on a new line
  after the closing brace.

```csharp
public void SetSizeScale(string sizeName, double value)
{
    if (_factors.TryGetValue(sizeName, out double previous))
    {
        ...
    }
    else
    {
        ...
    }
}
```

- **Braces are always written**, even for single-statement bodies — no
  brace-less `if`/loop bodies.
- Members whose body is a single expression use `=>` instead
  (expression-bodied): `public string AppFont => UseSystemFont ? ... : ...;`,
  `{ get => GetSizeScale(name); set => SetSizeScale(name, value); }`.

### Spacing around keywords, parens, and operators

- Space after control keywords: `if (`, `while (`, `for (`, `foreach (`,
  `switch (`, `catch (`, `lock (`. Method **calls** attach the paren directly:
  `Evaluate(x)`, `Preferences.Set(name, value)`.
- No space inside parentheses: `if (x > 1)`, never `if ( x > 1 )`.
- Space around binary operators: `startIndex + count`, `operand >= 0`,
  `z + 7.5`. No space before the `(` of a call or after `[`/`]` in indexers.
- `?` / `:` in ternaries: spaces around them (`a ? b : c`).

### Declarations and members

- File-scoped namespaces; the body is one level deep (4 spaces).
- One declaration per line; wrapped parameter lists indent 4 (see the
  `BindableProperty.Create(` example in section 2).
- Arrays/collections initialized with one entry per line and a trailing comma;
  closing `];` on its own line. Collection expressions (`[]`, `[.. items]`) are
  preferred over `new[] { ... }` / `new List<T> { ... }`.
- Primary constructors are preferred for settings classes, view models and small
  services that only store their dependencies.
- Use the C# `field` keyword for property backing in auto-properties; do not add a
  separate private field unless the property needs custom logic beyond the pattern
  in section 4.
- Extension members are grouped in `<Noun>Extensions` classes using C# `extension(...)`
  blocks:

  ```csharp
  public static class ServiceCollectionExtensions
  {
      extension(IServiceCollection services)
      {
          public IServiceCollection AddSettings() => …;
      }
  }
  ```

- `nameof()` is used for member names in bindings, `Preferences`/dictionary
  keys, and `BindableProperty.Create` — never string literals.
- Null-conditional `?.` and C# pattern matching (`is { }`, property patterns)
  are preferred over null checks with `== null` guards where they read clearest
  (`e.AffectedPart is { } affectedPart`).
- Guard clauses return early; avoid nesting the happy path.

### Call chains

Chained fluent calls start a new line indented 4 spaces, one call per line
(`.SelfMap(...)`, `.SelectMany(...)`, `.Where(...)`).

## 7. Dependency Injection & Startup

- Dependencies are injected through constructors; no service locator
  (`Application.Current.Handler.MauiContext.Services`, `GetService` in pages).
- Registrations are grouped by concern as extension methods on `IServiceCollection` in
  `App/Extensions/IServiceCollectionExtensions.cs`:
  `AddPersistence()`, `AddSettings()`, `AddViewModels()`, `AddPages()`,
  `#if ANDROID .AddAndroidServices()`.
- Settings are singletons; view models are mostly transient (shared grid models such as
  `SimpleGridViewModel`/`MixedGridViewModel` are singletons); pages are transient.
- MAUI handlers are registered with `ConfigureHandlers()`; fonts with `RegisterFonts()`.
- Startup order in `App`’s constructor: `InitializeComponent()` → settings `Initialize`
  → `Reload()` each `IReload` → create `AppShell`.
- Pages that need multiple dependencies receive them all in the constructor; the page
  assigns `BindingContext` and leaves child controls' contexts alone.

## 8. Git & Change Hygiene

- Commits follow Conventional Commits: `<type>(<scope>): <imperative summary>`.
  Use the types `feat`, `fix`, `refactor`, `chore`, `tests`, `style`, `docs`.
- Scopes name the affected area/type, in the casing it has in code:
  `feat(layout): …`, `refactor(pages): …`, `fix(CalculatorInputHandler): …`,
  `tests(NumeralSystemConverter): …`.
- Keep commits single-purpose; large mechanical changes use `refactor(...)` and do not
  mix behavior changes.
- `CONVENTIONS.md` is the shared source of truth for structure and style; keep it in sync
  with the code.

## Tooling & enforcement

| File | Scope | Used by |
|---|---|---|
| `.editorconfig` (repo root) | indentation, braces, spacing, XAML layout | Rider, Visual Studio, `dotnet format` |
| `Calculator.sln.DotSettings` | ReSharper-native formatting keys (shared layer) | Rider / ReSharper |
| `Calculator.sln.DotSettings.user` | machine-local settings — **not committed** | Rider |

Adjusting a rule in Rider and saving to the `Calculator.sln` layer updates the
shared `.DotSettings`; `.editorconfig` changes apply to every IDE and CLI
formatter that honors it.
