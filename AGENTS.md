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
3. `Resources/Styles/Styles.xaml` — implicit styles and keyed styles that more than one
   page or view uses. Styles used by a single page or view live in that page's/view's
   own resources (see below).

### Resources: app-wide vs page-only

The application dictionary is built at startup, whether or not the first page needs
it. Keep it to what is shared, and give each page or view its own styles.

| Style is used by | Where it lives |
|---|---|
| more than one page or view, or any implicit style | `Styles.xaml` |
| one page | that page's `<ContentPage.Resources><ResourceDictionary>` |
| one view (a control with its own XAML) | the view's root `.Resources` (`<contentButton:ContentButton.Resources>`, `<Grid.Resources>`) |
| the root element of a view used on one page | the page's resources; the page sets `Style` where it places the view (`<app:ExceptionLog Style="{StaticResource ExceptionLogHeader}"/>`) |

- A `StaticResource` in a view's XAML only sees the view's own resources and the
  application dictionary, never those of the page that hosts it. That is why a view
  keeps its styles in its own root resources, and why the root element's `Style` is
  set by the page.
- Declare the resources before the content that uses them: first child of the root,
  styles before the `DataTemplate`s that reference them.
- When a second page or view starts using a page-only style, move it to `Styles.xaml`.
- Code-behind reads a page-only style from the page's own `Resources`
  (`Resources["CustomLayoutFallbackOption"]`), an app-wide one from
  `Application.Current?.Resources`.
- The shell (`AppShell`, `AppShellItem`) and the shared settings base
  (`SettingsBasePage`: `ShellTitle`, `SettingHeader`) count as app-wide.
- Every style has a user. Remove a style (or an implicit style for a control the app
  no longer uses) together with its last reference.

`DynamicResource` appears only inside styles, in `Styles.xaml` or a page-/view-level
resource dictionary. Pages and controls apply those styles with
`Style="{StaticResource <Key>}"`; never set a `DynamicResource` directly on an element.

Shared visuals are keyed styles in `Styles.xaml` (`SettingName`, `ToolbarButton`,
`CustomLayoutButton`, `Option`, …); page-only ones sit with their page
(`CustomLayoutRemoveButton` in `CellEditorPopupPage`, `HistoryItem` in `HistoryView`).

- When a value must stay live (theme color, scaled font size, app font), expose it through
  a style and apply that style to the element.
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

- Keyed style names are PascalCase role names: `SettingName`, `SettingDescription`,
  `ShellTitle`, `LayoutPreviewCanvas`, `HistoryItem`.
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
  (`SettingsIcon` is based on `Icon`, `ToolbarButton` on `IconButton`, …). A page-only
  style may be based on an app-wide one (`HistoryDeleteButton` on `IconButton`).

### Color roles (Material 3)

Every color comes from a Material 3 role in `Colors.xaml`/`MaterialScheme`. There are no
hex literals or `Colors.*` constants in pages or styles; the only literal is
`Transparent`.

- **Pair each fill with its `On…` role**: `Primary` ↔ `OnPrimary`, `Error` ↔ `OnError`,
  `SurfaceVariant` ↔ `OnSurfaceVariant`, `Tertiary` ↔ `OnTertiary`. Button styles
  follow this (`CustomLayoutButton`, `CustomLayoutRemoveButton`, the `*Preset` styles).
- Surface tiers, from back to front:

  | Role | Used for |
  |---|---|
  | `Surface` | page background (implicit `ContentPage` style), flyout, unchecked shell item, the boxes inside `DateDisplay` (`DateTimeBox`) |
  | `SurfaceContainerLow` / `SurfaceContainer` | calculator keypad buttons (`SurfaceBackPreset` / `SurfaceFrontPreset`), bottom sheet (`SurfaceContainerLow`), dialog list entries |
  | `SurfaceContainerHigh` | **every settings row/card** and dialog backgrounds |
  | `SurfaceContainerHighest` | the display above the keypad (`InputOutput`, `ConverterDisplay`, `DateDisplay`), popup menus |
  | `SurfaceVariant` | `NumberPreview`, inactive slider track |
  | `InverseSurface` | snackbar (`InverseOnSurface` text, `InversePrimary` action) |

  `SurfaceVariant` has (nearly) the same tone as `SurfaceContainerHighest` in light
  schemes, so never use it as a fill on a `SurfaceContainerHigh`/`Highest` surface.
- Selection indicators (selected flyout item, selected converter row), tonal icon
  buttons and keypad operators use `SecondaryContainer` with `OnSecondaryContainer`
  content.
- Option chips and fields inside settings cards are outlined: transparent fill with an
  `OutlineVariant` (chips) or `Outline` (fields) stroke. A checked chip fills with
  `Primary`/`OnPrimary`.
- Text: `OnBackground` (default `Label`), `OnSurface` (titles/primary text, the input
  expression), `OnSurfaceVariant` (secondary text, the result preview, toolbar icons,
  inactive states). `Outline` is for borders, switch thumbs and indicators, never text.
- Accent/state: `Primary` marks the active or selected thing (checked option, selected
  converter row text, slider track, text cursor, positive dialog button); `Error` is
  only for destructive/error UI (`ClearButtonViewModel`, `ErrorPreset`, `CustomLayoutRemoveButton`,
  remove badges).
- Contrast targets, which presets and `SystemScheme` must meet: 4.5:1 for every
  `On…` role on its fill, for accents on `SurfaceContainerHigh` and for
  `OnSurface`/`OnSurfaceVariant` on `SurfaceContainerHighest`; 3:1 for `Outline` on
  `SurfaceContainerHighest`. `ColorPresets` keeps the palette's hues and only moves
  tones (HCT) until a target is met; its surface tiers are tone steps from the palette
  background, in the Material 3 order.
- Calculator buttons map by role: equals → `Primary`, clear → `Error`, primary
  operators → `SecondaryContainer`, numbers/backspace → `SurfaceContainer`, secondary and
  special → `SurfaceContainerLow`. `CalculatorLayoutPreview.ResolveButtonColors` and
  the `*Preset` styles must keep the same mapping.
- C# and Android code read a role with
  `appearanceSettings.GetColorByName(nameof(MaterialScheme.<Role>))`, never a string
  literal and never a cached copy. Read it each time a dialog or view is built, so it
  follows theme changes.
- A new role needs: a property on `MaterialScheme`, an empty `<Color x:Key>` in
  `Colors.xaml`, a row in `ColorRole.GetAllDefinitions()`, and the entry in
  `SystemScheme`.

### Typography sizes

Font sizes are never written as literals in pages. Each text role has one size key that
the user can scale.

- A size is a `public const double <Role>Size` in `TypographySettings`, with a key of the
  same name in `Typography.xaml` and a `DynamicResource` setter in a `Styles.xaml` style.
- To add a scalable size, add all of these: the `<Role>Size` constant, an entry in the
  `FontSizes` table, a `<Role>Scale` property (`get => GetSizeScale(...)`,
  `set => SetSizeScale(...)`), the `Typography.xaml` key, a style that uses it, and a
  `StepSliderSetting` row on the matching `*FontSizeSettingsPage`.
- Code that sizes text itself (handlers, Android dialogs, auto-fit) reads the live value
  with `TypographySettings.GetCurrentSize(nameof(TypographySettings.XSize),
  TypographySettings.XSize)`. Dialogs use `DialogFontApplier`.
- The app font is `TypographySettings.AppFont`, chosen by `FontSource`: the bundled
  `DefaultFont` (Inconsolata), `"System"`, or the path of a font the user imported into
  `FileSystem.AppDataDirectory/fonts/` (`IFontFileLoader` turns the file into a font
  family). Native code gets a typeface for it from MAUI's `IFontManager`
  (`fontManager.GetTypeface(Font.OfSize(appFont, size))`), never `Typeface.Create`, which
  only knows system fonts. `Microsoft.Maui.Graphics` only loads asset fonts, so canvas
  drawing (`CalculatorLayoutPreview`) uses the system font for an imported one.
- Icons are `Label`s with the `Icon` style family (font `TypographySettings.Icons`, size
  `IconSize`). Filled variants (`IconsFilled`) mark the checked state only.
- The icon fonts (`MaterialSymbols.ttf`, `MaterialSymbolsFilled.ttf`) are Material Symbols
  Rounded with only the icons in `MaterialSymbols.cs`. To add an icon, add its constant
  with the code point from Google's current list (`\uXXXX`), run
  `dotnet run Tools/UpdateIconFonts.cs` from the repository root, and commit the fonts.
  An icon without a constant is not in the fonts. The filled font holds only the constants
  marked `[FilledIcon]`: mark every icon a filled style can show (today the navigation
  drawer icons, through `ShellItemIcon`). `IconFontTests` fail when a constant is missing from its font.
- Text that must fit its box (calculator buttons, input) is sized from the box:
  `CalculatorButton.GetFontSize` (60% of the short side, never below `ButtonMinFontSize`)
  and `ITextExtensions.BestFontSize` (binary search between the scaled input min/max).
- A `TextButton` that isn't `IsSizedByText` draws text that is too wide smaller. A cell in
  star columns whose text changes while typing (`DateCell`) also measures as empty;
  otherwise the columns move with the text.

### Spacing, sizes and corner radii

Reuse the existing values. Only add a new one when no existing value fits.

| Value | Where |
|---|---|
| `2` | spacing between settings rows (`SettingsBasePage.ItemSpacing`), keypad cell margin |
| `Padding="0, 10, 0, 10"` | inner grid of every setting control (icon / name+description / trailing control) |
| `12, 0` | settings icon padding (`SettingsIcon`) |
| `10` | page side padding in settings, input/output field margins (`10, 0, 10, 0`) |
| `8` | small fields (`CustomLayoutField`): radius `8`, padding `8, 6` |
| `15` / `5` | setting-row group corners (see below) |
| `20` → `10` | option chip radius, unchecked → checked (`Option`) |
| `20` / `8` | outer and inner corners of the `DateDisplay` boxes and amounts; the cells and buttons inside the boxes use `12` |
| `24` | toolbar buttons, converter display bottom corners |
| `28` dp | Android dialog corners |
| `40` | calculator display bottom corners, bottom sheet top corners, toolbar height |
| `56` | flyout/cell-editor row height |
| `Opacity 0.3` | disabled buttons and options |

Native views convert these dp values with `context.ToPixels(...)`; they are not
hardcoded as pixels.

### State-driven visuals: style triggers

- Visuals that depend on state are style triggers (in `Styles.xaml` or page resources).
  Code never calls `VisualStateManager.GoToState` and never sets colors or fonts for a
  state.
- Checked/selected state is the `IsChecked` property of `TextButton` (option chips) or
  `ContentButton` (selected converter row, flyout items). Bind it where the state is
  bindable (`AppShellItem`: `IsChecked="{Binding IsChecked}"`); otherwise code sets only
  `IsChecked` (`SyncOptionStates`, `ConverterDisplay.SetSelectedState`).
- The button style uses `<Trigger Property="IsChecked" Value="True">`; a `TextButton`
  style sets the text color there too (`Option`). Content inside a `ContentButton`
  follows with a `DataTrigger` on the nearest `ContentButton`:

  ```xml
  <DataTrigger
      TargetType="Label"
      Binding="{Binding IsChecked, Source={RelativeSource AncestorType={x:Type contentButton:ContentButton}}, x:DataType=contentButton:ContentButton}"
      Value="True">
  ```
- Controls with their own state property trigger on it directly (`Switch.IsToggled`,
  `CalculatorButton.IsEnabled`).
- No visual states remain; a framework-driven state (such as `CollectionView` selection)
  is the only reason to add one.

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
- Children that the code-behind drives get an `x:Name` (`Options`, `IndicatorView`).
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
| `buttons` | `...Shared.Buttons` |
| `base` | `...Settings.Base` or the base type namespace in use |
| `display` | `...Shared.Display` |
| `keypad` | `...Shared.Keypad.Display` |
| `history`, `input`, `output` | the corresponding `...Shared.*` namespaces |
| `calculator`, `programmer`, `converter`, `date` | the page folder namespaces |
| `dateDisplay`, `dateKeypad` | `...Date.Display`, `...Date.Keypad` |
| `options`, `toggle`, `stepSlider`, `pageNavigation`, `expandable`, `action` | `...Settings.Types.*` |
| `fonts` | `CalculatorApp.Resources.Fonts` |
| `contentButton` | `...PlatformShared.Visuals.ContentButton` |
| `textButton` | `...PlatformShared.Visuals.TextButton` |
| `outlinedSwitch` | `...PlatformShared.Visuals.OutlinedSwitch` |

### Compiled bindings

- Pages, data templates and self-binding controls declare `x:DataType` so bindings are
  compiled.
- When a binding reaches through `x:Reference` to a different type, specify the target
  type inline: `Path=ClickAnimation, x:DataType='options:OptionsSetting'`.
- Never bind through `BindingContext.` in a path: `BindingContext` is `object`, so the
  binding silently falls back to a string path, which is slower and not trim-safe. To reach
  an outer view model from a template, bind to its type:
  `{Binding RemoveCellCommand, Source={RelativeSource AncestorType={x:Type customLayout:CustomLayoutViewModel}}, x:DataType='customLayout:CustomLayoutViewModel'}`.
- Release builds trim with `TrimMode=partial`. `TrimMode=full` is a useful check:
  it fails on any binding or reflection that trimming would break.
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
- Pass enums and `Color`s to `Set` and `Get` as they are, with a default of the same type
  (`preferences.Get(nameof(GridLayout), GridLayout.Simple)`). `SettingsPreferences` stores
  both as `int`, so never change the numeric value of a persisted enum member.
- Guard no-op updates when the setter drives expensive work
  (`if (field == value) return;`, or an epsilon check for doubles).
- Computed/read-only properties use expression bodies and raise their own notification
  from the setter of the property they depend on.
- Persist only the current key. Do **not** add migration code or superseded-key constants
  for replaced preferences.
- When a group of setters must do the same follow-up work, put it in one helper named for
  what it does (`ApplyAndNotify`, `ApplyScale` + `NotifyAllSizeScales`) and call it from
  each setter.
- When many properties share one shape, back them with a table and one get/set pair
  instead of repeating the full pattern: `TypographySettings.FontSizes` +
  `GetSizeScale`/`SetSizeScale`.
- A flag that suppresses side effects while loading (`_suspendApply` in
  `AppearanceSettings`) is set at the start of `Reload()` and cleared at the end, followed
  by one `Apply`/`Update` call.

### `IPreferences` is the backup source

`IPreferences` is registered as `SettingsPreferences`. It records every key that is read
or written, and backup/restore uses it (`IStorage<StoredEntry[]>`). For that reason:

- Always inject `IPreferences`. Never use `Preferences.Default` or the static
  `Preferences` class; a value stored that way would be left out of backups.
- A preference that nothing has read or written since the app started is left out of a backup.
  If a restored app needs it, add it with `SettingsPreferences.IncludeInBackup`; only a class
  that calls it injects `SettingsPreferences` instead of `IPreferences`.
- Store primitive types only (`int`, `bool`, `double`, `string`, …): `SettingsPreferences`
  converts enums and `Color`s to `int`.

### `Initialize` vs `Reload`

- `Reload()` (from `IReload`) only reads persisted values. It may run again after a backup
  restore, so it must be safe to call more than once.
- `Initialize(...)` runs once at startup, from `App`, before `Reload()`. It takes what DI
  cannot provide (`ResourceDictionary`) and subscribes to app-wide events
  (`RequestedThemeChanged`, unhandled exceptions). Settings that write resources
  (`AppearanceSettings`, `TypographySettings`) write into the `ResourceDictionary` passed
  here.

### File-backed storage

Data that is not a simple preference (history, custom layout, error
log, backup file) is a JSON file in `FileSystem.AppDataDirectory`:

- The path is a `private static readonly string` built with `Path.Combine`, and the file
  name is snake_case (`history.json`, `custom_model.json`, `errors.json`).
- Serialization uses a source-generated context declared next to the type:
  `[JsonSerializable(typeof(X))] internal sealed partial class XJsonContext : JsonSerializerContext { }`.
  Pass its `JsonTypeInfo` (`XJsonContext.Default.X`) to `JsonSerializer`; do not use
  the reflection-based overloads (the Android build is AOT-compiled).
- Adapters implement `IStorage<T>` (`Get`, `Save`, `SaveAsync`), are named `*Storage`
  and registered as singletons in `AddPersistence()`.
- If a file is corrupt, fall back to an empty/default value (catch `JsonException`/
  `IOException`). Never crash on startup because of a bad file.
- Read a file only when something first needs it, never in a constructor that runs at
  startup: `public ObservableCollection<T> Items => field ??= LoadItems();`
  (`HistoryViewModel.Items`, `AppSettings.Exceptions`) or `Lazy<T>`
  (`LayoutSettings` custom model). Write only when the data changes.
- Do not cache computed values in a file to speed up startup without measuring on a
  device. On a cold start, reading and parsing a small JSON file took about 21 ms, while
  computing the whole color scheme took about 4 ms.

### Choosing a setting control

Pick the control from the shape of the value; do not build a raw layout for standard
settings.

| Need | Control | Bindings |
|---|---|---|
| Adjustable number in a range | `StepSliderSetting` | `Value`, plus `Minimum`, `Maximum`, `Step`, `ResetValue` |
| 0–1 fraction shown as a percentage | `StepSliderSetting` with `IsPercent="True"` | `Value` |
| One option from a fixed set (enum) | `OptionsSetting` | `SelectedOption`, plus `WordSeparator` for names of several words |
| Boolean on/off | `ToggleSetting` | `IsToggled` |
| Navigate to another settings page | `PageNavigationSetting` | `Route="{x:Type ...}"` |
| Run an action (import, export) | `ActionSetting` | `Command` |
| Open an external app/URL | `OpenExternalAppSetting` | `Uri` |
| Pick a color | `ColorWheelSetting` | `Color` |
| Show/hide rows based on an enum option | `ExpandableOptionsSetting` | `SelectedOption`, `ExpandableValues`, `ExpandableView`, `NonExpandableView` |
| Show/hide rows based on a toggle | `ExpandableToggleSetting` | `IsToggled`, `ToggledBehavior`, `ExpandableView`, `NonExpandableView` |
| Any number of date units | `DateUnitsSetting` | `SelectedUnits` |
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

### Setting names and descriptions

- Sentence case, no trailing period, one short line.
- **Name**: a noun phrase for the thing being set (`Button spacing`, `AC button`,
  `System font`). No verbs (`Use…`, `Set…`, `Include…`), no `enabled`, and no words
  the page or subheader already says (rows on a font-size page are `Panel title`,
  not `Panel title scale`). It must be clear without the description: `Result to input`, not `Result`.
- **Description** by control:
  - toggle: what turning it on does, verb in present tense
    (`Shows repeating digits in parentheses, like 0.(3)`);
  - options and sliders: what the value controls, as a noun phrase
    (`Space between keypad buttons`) or `What to do when …`;
  - page link: what the page contains, as a list (`Decimal places, separators and E notation`);
  - action or external link: imperative verb (`Restore app data from a backup file`,
    `Open the project repository`).
- A page's `Header` is the name of the row that opens it.
- One word per concept: `keypad` (not grid), `result` (not output), `navigation drawer`
  (not flyout), `app bar` (not shell), `error log` (not exception log).
- `Calculator` as a subheader or name means the calculator page only. Settings that other
  pages share are named after the part they change (`Keypad`, `Display`, `Calculations`).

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
  `Interface` / `Calculations` / `Converter and date` / `App` subheaders) with a
  `PageNavigationSetting`; sub-pages (color roles, per-category font sizes, custom layout)
  are linked from their parent page.

### Settings rows are declared, not composed

`SettingsBasePage` walks its content tree and applies the shared click animation and
expandable transitions. Because of that, use the reusable setting controls as direct
children (or inside a `VerticalStackLayout`) and let the base page decorate them; do not
hand-wire animation bindings per row.

## 5. Project-Structure Conventions

### Solution layout

```
Calculator.sln
├─ Essentials/      pure primitives: tokens, numerics, dates, result/errors (net11.0)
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
| `Pages/Calculator/` | Calculator page and its view model only |
| `Pages/Converter/` | Converter page, display and keypad |
| `Pages/Programmer/` | Programmer page, its view model and grid model |
| `Pages/Date/` | Date page and its view model, with the parts in `Display/`, `Keypad/`, `Calendar/` (`DateCalendar`, shown by `IDatePickerDialog`) and `Fields/` (the editable parts of the dates and the period). `DatePageViewModel` persists the choice made on the page itself (`IncludeTimeUnits`); `DateSettings` holds what its settings page offers |
| `Pages/Shared/` | Parts used by more than one page: `Buttons/`, `Display/` (`InputOutput`, `CalculatorPageViewModelBase`, `DisplayKeypadPage`, `DisplayKeypadLayout`), `History/{Converters,Storage}/`, `Input/`, `Output/`, `Keypad/{Cells,Display,Models,Parts}/` (`KeypadLayout` base), `Formatting/` (digit grouping), `Events/` (`SubscribeWeakly`) |
| `Pages/Settings/` | `Base/` (shared page + preferences), `Types/` (reusable setting controls), one folder per settings domain |
| `PlatformShared/` | Abstractions portable code depends on: `Services/` interfaces, `Visuals/` custom controls |
| `Platforms/Android/` | Implementations and MAUI handlers: `Handlers/`, `Popups/<Feature>/`, `Appearance/`, `ColorWheel/`, `Menus/`, `Shell/`, `Extensions/`, `Behaviors/`, `Typography/`, `Common/` |
| `Resources/` | `Styles/`, `Fonts/`, `AppIcon/`, `Splash/` |

- A feature folder holds its page (`XPage.xaml` + `XPage.xaml.cs`), its view model
  (`XViewModel.cs`), and supporting types. Do not scatter one feature across the tree.
- A part that a second page starts using moves to `Pages/Shared/<Part>/`; a page folder
  only holds what that page alone uses.
- `Pages/Settings/<Domain>/` holds the pair `<Domain>Settings.cs` +
  `<Domain>SettingsPage.xaml(.cs)`. Shared controls go in `Pages/Settings/Types/<Control>/`.
- `PlatformShared` contains no Android types; it defines the interface or portable custom
  control, while `Platforms/Android` supplies the platform behavior.
- Android handlers live in `Platforms/Android/Handlers/` and are registered in
  `App/Extensions/MauiAppBuilderExtensions.cs` (`ConfigureHandlers`).
- Partial types split by concern use `<Type>.<Concern>.cs`: `Number.Math.cs`,
  `Number.Bitwise.cs`, `Number.Text.cs`, `Number.NumeralSystem.cs`.

### Calculator-style pages share a base

The calculator and programmer pages derive their view models from
`CalculatorPageViewModelBase`. It owns input/output/history, the shared commands
(`ClearInputCommand`, `DeleteTokenCommand`, `EvaluateCommand`, `AppendTokenCommand`, …)
and evaluation. A page variant changes behavior only through `protected virtual`/
`abstract` hooks (`GridViewModel`, `CurrentAngleMode`, `CurrentNumeralSystem`); it does
not copy the evaluation flow.

- Number formatting has two paths, and the options of one never reach the other:
  - **Expression numbers** (calculator, programmer, history, input tokens) go through
    `FormattingSettings.Format(value, numberBase, useGrouping)` and are read with
    `Number.TryParse(text, numberBase, NumberFormatInfo, out value)`. Other numeral
    systems are written signed and without repeating groups (`Number.ToString(numberBase,
    decimalSeparator, thousandSeparator, roundFraction)`), so the text can be read back.
    Ungrouped text becomes an input token, so its E notation uses
    `Number.ExactScientificFormat` and loses no digits; only the display rounds it.
    Likewise, in other numeral systems the display rounds the fraction to `Precision` digits
    (`roundFraction`), while ungrouped text has the digits it needs to be read back.
  - **Converter display** is the only caller of `NumeralSystemConverter.FormatRational`,
    the only API with two's complement and repeating parentheses. These and its decimal places
    (`DecimalPlaces`, separate from `FormattingSettings.Precision`) are taken from
    `ConverterSettings`.
  - "No grouping" is a `null` thousand separator, not `'\0'`. `ThousandSeparator.None` is the
    user setting for it; read the character with `ThousandSeparator.Character` (`char?`),
    never with a `(char)` cast.
- Every display + keypad page (calculator, programmer, converter, date) derives from
  `DisplayKeypadPage`, which switches between portrait and landscape. The page calls
  `InitializeLayout(...)` at the end of its constructor, so the first layout pass already
  has the right arrangement, and overrides `Overlay` if it has a history sheet.
  In portrait the display keeps the corner radius from its style.
  The display takes 25% of the portrait height; a page with a taller one (date) passes
  `portraitDisplayHeight` and uses the same share in its XAML.
- Do not add or rearrange children from `OnSizeAllocated` on the first layout: that
  forces another layout pass. Build them before it, predicting the orientation from
  the screen (`CalculatorLayout.IsLandscapeExpected`). A `TextButton` that fills a fixed
  cell returns `false` from `IsSizedByText`, so text and font changes only redraw it.
- `AppShellToolbarTracker` draws the menu button and the back button with `MaterialSymbols`
  glyphs in `IconSize` and the shell's `ForegroundColor` (`OnSurfaceVariant`), so they match
  `ToolbarButton`. Do not set `Shell.FlyoutIcon`: its size is fixed and it replaces the back arrow.
  The lines of the menu icon turn into those of the back arrow when a nested page opens, and back
  on the way to a top page. On the way back to another nested page the arrow leaves to the left
  and at once fades in from just right of its place, without waiting for that page.
  The pages share one toolbar: on the way back the icon starts to turn in `Navigating`, and the
  one that replaces it goes on from there (`TakeOverLines`), so the morph plays once.
  Shell updates the icon many times per navigation, so the tracker keeps the current
  `GlyphDrawable` while it looks the same (`LooksLike`); a new one would cut its animations short.
- `AppShellHandler` uses `DisplayKeypadPage.DisplayView` to split the app bar and status bar: the part above the display takes the display's
  color and the rest takes the page background.
- Keypads derive from `KeypadLayout` (`CalculatorLayout`, `ConverterKeypad`, `DateKeypad`). It applies
  `ButtonSpacing`, `Roundness`, `ClickAnimation` and `TransitionAnimation` to every
  `CalculatorButton` it holds, so bind those once on the keypad, never per button.
- A disabled `CalculatorButton` dims through the `CalculatorButtonText` style trigger;
  code only sets `IsEnabled`.
- The converter keeps its own string-based view model (`ConverterPageViewModel`): it has
  no tokens or evaluation, so it does not derive from `CalculatorPageViewModelBase`.
- The calculator and programmer pages each have their own `Tokens`, `ExpressionEngine`,
  `Calculation` and `HistoryStorage` (keyed singletons) and their own
  `CalculatorInputViewModel`, `CalculatorOutputViewModel` and `HistoryViewModel`
  (keyed transients). The key is the page view model name (`nameof(CalculatorPageViewModel)`,
  `nameof(ProgrammerPageViewModel)`); consumers take them with
  `[FromKeyedServices(nameof(...))]`. Do not subclass a type only to get a second
  instance.
- Button view models implement `IBaseButtonViewModel` (`Text`, `Category`, default
  `IsEnabled => true`, default no-op `NumeralSystemChange`). Token-backed buttons add
  `ICalculatorButtonViewModel.Token`. Fixed buttons are stateless classes with
  expression-bodied properties. Only buttons whose state changes implement
  `INotifyPropertyChanged`.

### Buttons: `TextButton` vs `ContentButton`

- A button whose content would be a single `Label` is a `TextButton`: one native view that
  draws a ripple background and centered text (`TextButtonHandler` / `TextButtonView`).
  `CalculatorButton`, toolbar buttons, history entries and option chips use it. Style it
  with `Text`, `TextColor`, `FontFamily`, `FontSize`, `Padding`, `CornerRadius`,
  `Stroke`/`StrokeThickness` and an `IsChecked` trigger. A keyed `TextButton` style
  replaces the implicit one, so it sets `FontFamily` itself.
- `ContentButton` (a `MaterialCardView` hosting MAUI content) is for composite content:
  settings rows, displays.
- Both implement `IPressableButton`, so `ScaleBehavior`/`ClickAnimation` work on either.
- A horizontal strip of a small, fixed set of items is a `ScrollView` over views built once
  (`BindableLayout`), not a `CollectionView`. Hide taken items with `IsVisible` instead of
  removing them, so no views are created or rebound while it is used.
- An animated `ScrollToAsync` takes 300 ms on Android (`SmoothScrollViewHandler`, which
  replaces MAUI's fixed 1000 ms); a new request cancels the running one, and only the latest
  request's task completes.

### Android dialogs and native popups

Every dialog sits behind a `PlatformShared/Services/I*Dialog` interface with a
`Show…` method that takes callbacks (`Action onConfirm`, `Action<Color> onColorSelected`).
View models and pages call only the interface. The Android implementation in
`Platforms/Android/Popups/<Feature>/` uses the same recipe each time:

1. `var activity = Platform.CurrentActivity;` and return early if it is `null`.
2. Resolve colors with `appearanceSettings.GetColorByName(nameof(MaterialScheme.…))`:
   background `SurfaceContainerHigh`, text `OnSurface`/`OnSurfaceVariant`, accent
   `Primary`.
3. Build with `MaterialAlertDialogBuilder`. User-facing button labels are short verbs
   (`"Clear"`, `"Cancel"`, `"Close"`).
4. Before showing: `SetWindowAnimations(ResourceStyle.AnimationDialog)` and a
   `MaterialShapeDrawable` background with all corners rounded `activity.ToPixels(28)`.
5. `dialog.Show();` then `DialogFontApplier.Apply(dialog, fontManager, typographySettings)`.
6. Color the buttons after `Show()`: positive/only button `Primary`, negative `OnSurface`,
   a destructive neutral button (`Clear` in the error log) `Error`, all `SetAllCaps(false)`. Title and message use `OnSurface`.

`TimePickerDialog` is the exception: it shows the stock `MaterialTimePicker` and colors its
views after `ShowNow`, because that dialog reads its colors from the Android theme.
It also moves the buttons as far from the corner as an alert dialog does.

Dialogs inject `AppearanceSettings`, `TypographySettings` and MAUI's `IFontManager`
through the constructor and are registered as transient in `AddAndroidServices()`.
Snackbars go through `IUserMessageDisplayer` (`InverseSurface`/`InverseOnSurface`,
action `InversePrimary`, `SnackbarSize`).

### Animations follow `AnimationSettings`

- Every animation is chosen by an enum on `AnimationSettings` (`ClickAnimation`,
  `TransitionAnimation`, `OutputToInputAnimation`, `IconAnimation`, `TitleAnimation`). Each enum has a `None` member, and
  code skips the animation for `None` (set the final value directly).
- Calculator and settings surfaces have separate settings (`CalculatorClickAnimation`
  vs `SettingsClickAnimation`). Settings rows get theirs from `SettingsBasePage`.
- App bar icons move when clicked: each `ToolbarButton` sets its `IconMotion` (`Spin`,
  `SpinBack`, `Wiggle`, `Pop`) and binds `IconAnimation` to
  `AnimationSettings.ShellIconAnimation`. `IconMotionAnimation` plays it on a spring that
  moves only the glyph: `Bouncy` overshoots, `Smooth` does not.
- `HeaderTitleTransition` hands a settings page title over from its header to the app bar, from the
  scroll offset alone (`AnimationSettings.ShellTitleAnimation`), so one of the two always shows.
  `Morph` moves and scales the title from the header; a header or title of several lines fades
  instead. The title leaves the app bar while it moves, so the bar's parents do not clip and the
  bar is drawn above the page.
- Use the `…ToAsync` APIs with an explicit `length:` and `easing:`. Fades use
  `CubicIn`/`CubicOut` (out/in pair) or `SinIn`/`SinOut`. Keep durations in the
  existing 200–350 ms range.

### Portable libraries (`Essentials`, `Calculator`)

- Operations that can fail return `Result<T>` instead of throwing. Errors are
  one-line `sealed record`s derived from the `closed record Error`, grouped by category in
  `Essentials/ErrorType/<Category>Errors.cs`. An error takes the operator only if several
  operators can cause it (`NumberOverflow`).
- The text of an error is its arm in `ErrorExtensions.GetMessage()`: a short, user-facing
  sentence that names the operation (`"Sqrt needs a non-negative number."`). Do not add a
  `_` arm, so the compiler reports an error without a message.
- `Result<T>` is a union of `T` and `Error`. Read it with pattern matching
  (`result is Number value`, or a `switch` with an arm for `T` and one for `Error`). To pass
  an error on, return the result itself when the type is the same (`BinaryNode`), or use an
  `Error error => error` arm when it changes. Only tests read `Value`. Never use
  `default(Result<T>)` as a result: it holds neither case.
- A base type whose full set of subtypes is known is `closed` (`Error`, `ExpressionNode`), and a
  `switch` expression over it has no `_` arm, so the compiler reports a missing subtype.
- `Number` results keep `WorkingGuardDigits` more digits than `Precision` and are rounded only
  when compared or shown, so an operation never rounds its result to `Precision` itself.
  `IsZero` and `IsInteger` ignore a rounding error left in the last guard digits.
- Stateless tokens are singletons: a `sealed` class with
  `public static readonly X Instance = new();` (`PlusToken.Instance`, `MinusToken.Instance`).
- Operators are described by data (`BinaryOperatorDefinition`,
  `UnaryOperatorDefinition`, … in `OperatorCatalog`). Add an operator by adding a
  definition, not by branching in the parser.
- Public API in the portable projects has XML doc comments (`<summary>`, `<param>`).
  This is the exception to "XML docs are used sparingly", which applies to
  `CalculatorApp`.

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
| `*Storage.cs` | persistence adapter | `CustomModelStorage.cs`, `HistoryStorage.cs` |
| `*Dialog.cs` / `*PopupMenu.cs` | platform dialog/menu implementation | `ChangeLogDialog.cs` |
| `*Behavior.cs` | platform behavior | `AndroidBottomInsetBehavior.cs` |

### Tests

- NUnit (`[TestFixture]`, `[Test]`, `[TestCase]`, `[SetUp]`), not xUnit.
- Folder mirrors the subject area: `Tests/Expression`, `Tests/Nodes`, `Tests/Numerics`,
  `Tests/Tokens`, `Tests/Dates`. One test class per subject: `<Subject>Tests.cs`.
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
(`.SelectMany(...)`, `.Where(...)`).

## 7. Dependency Injection & Startup

- Dependencies are injected through constructors; no service locator
  (`Application.Current.Handler.MauiContext.Services`, `GetService` in pages).
- Registrations are grouped by concern as extension methods on `IServiceCollection` in
  `App/Extensions/IServiceCollectionExtensions.cs`:
  `AddPersistence()`, `AddSettings()`, `AddViewModels()`, `AddPages()`,
  `#if ANDROID .AddAndroidServices()`.
- Lifetimes:

  | Kind | Lifetime |
  |---|---|
  | `*Settings`, `*Storage`, `Tokens`/`ExpressionEngine`/`Calculation` (keyed per page), `IPreferences` | singleton |
  | page/feature view models | transient (`ConverterPageViewModel` is a singleton so converter state survives navigation) |
  | grid models (`SimpleGridViewModel`, `MixedGridViewModel`) | registered transient, but `LayoutSettings` (a singleton) holds the one instance the app uses |
  | pages | transient; the four drawer pages with a keypad (`AddDrawerPage`) and the settings pages (`AddSettingsPage`) come from `PageCache` |
  | Android stateless services (`ISystemScheme`, `ITextExtensions`) | singleton |
  | Android dialogs/menus/messages | transient |

- The shell drops a page it got from DI as soon as the page is left, so a plain transient page is
  built again on every visit (about 1 MB of garbage for a drawer page). `PageCache` hands the same
  page back and never builds it again, so a page follows every setting it shows: it binds it, or
  its view model listens to the setting (`CalculatorPageViewModelBase` re-formats on a
  `FormattingSettings` change). A theme change needs no rebuild: a kept page takes the current
  `DynamicResource` values when the shell adds it back. State that should not survive leaving
  the page is reset in `OnDisappearing` (`HistorySheet.Close`); the shell does not reliably raise
  `NavigatedFrom` for drawer pages.
- A reused page gets new handlers on each visit. A view that subscribes to something while it
  has a handler subscribes again when it gets the next one (`CalculatorLayoutPreview`). One
  that must follow a change while its page is not shown stays subscribed weakly instead
  (`CalculatorLayout`).
- A transient object that subscribes to a singleton's event must not keep itself alive
  through that event. Either unsubscribe in a matching lifecycle hook, or subscribe
  through a `WeakReference<T>` that removes the handler once the target is gone
  (`DecimalSeparatorButtonViewModel`, or `SubscribeWeakly` for `PropertyChanged`).
- Every `+=` has a matching `-=` in the opposite hook: `OnBindingContextChanged`
  (old context), `DisconnectHandler`, `OnDetachingFrom`, or when a collection item is
  removed.
- MAUI handlers are registered with `ConfigureHandlers()`; fonts with `RegisterFonts()`.
- Startup order in `App`’s constructor: `InitializeComponent()` → settings `Initialize`
  → `Reload()` each `IReload` → create `AppShell`.
- Pages that need multiple dependencies receive them all in the constructor; the page
  assigns `BindingContext` and leaves child controls' contexts alone.
- Controls created by XAML cannot receive constructor injection. When one needs a
  service, the owning page passes it in through an `Initialize(...)` method called right
  after `InitializeComponent()`:
  `InputOutput.Initialize(typographySettings, textExtensions)`,
  `Display.Initialize(...)`.
- The only place that resolves services by hand is the factory lambda in a
  registration (`IPreferences` → `SettingsPreferences`, the `IReadOnlyList<IReload>`
  list, the keyed `Create{Input,Output,History}ViewModel` factories).
- Adding a settings domain touches: the `*Settings` class (`AddSettings()` + the
  `IReload` list), the page (`AddPages()` + `Routing.RegisterRoute` in `AppShell`), a
  `PageNavigationSetting` on `AllSettingsPage` or the parent page, and the implicit/keyed
  styles for any new control.

## 8. Git & Change Hygiene

- Commits follow Conventional Commits: `<type>(<scope>): <imperative summary>`.
  Use the types `feat`, `fix`, `refactor`, `chore`, `tests`, `style`, `docs`.
- Scopes name the affected area/type, in the casing it has in code:
  `feat(layout): …`, `refactor(pages): …`, `fix(CalculatorInputHandler): …`,
  `tests(NumeralSystemConverter): …`.
- Keep commits single-purpose; large mechanical changes use `refactor(...)` and do not
  mix behavior changes.
- `AGENTS.md` is the shared source of truth for structure and style; keep it in sync
  with the code.

### Release notes

- Before writing release notes, check whether the .NET SDK in use has the ReadyToRun LSE
  fix (dotnet/runtime#138926, the `release/11.0` backport of #137369; tracked in
  dotnet/android#13848). Without it, crossgen2 requires LSE atomics on android-arm64, so
  ARMv8.0 phones (no `atomics` in `/proc/cpuinfo`, e.g. Snapdragon 680) reject all
  ReadyToRun code and JIT the whole app at startup (about 3 s on a moto g32). Report
  the state to the user. Once the fix ships, mention the faster startup on older phones
  in the notes.
- Do not work around it with `--instruction-set:-lse`: phones with LSE then reject the
  ReadyToRun code instead and start about 2× slower.

## Tooling & enforcement

| File | Scope | Used by |
|---|---|---|
| `.editorconfig` (repo root) | indentation, braces, spacing, XAML layout | Rider, Visual Studio, `dotnet format` |
| `Calculator.sln.DotSettings` | ReSharper-native formatting keys (shared layer) | Rider / ReSharper |
| `Calculator.sln.DotSettings.user` | machine-local settings — **not committed** | Rider |

Adjusting a rule in Rider and saving to the `Calculator.sln` layer updates the
shared `.DotSettings`; `.editorconfig` changes apply to every IDE and CLI
formatter that honors it.
