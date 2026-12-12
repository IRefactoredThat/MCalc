<p align="center">
  <img src="assets/app-icon.svg" width="72" height="72" alt="MCalc app icon">
</p>

<h1 align="center">MCalc</h1>

<p align="center"><big>A clean, high-precision calculator and numeral-system converter for Android, built with .NET 11 MAUI. MCalc prioritizes readability, customization, and the advanced functions most basic mobile calculators leave out.</big></p>

<p align="center">
  <img src="https://img.shields.io/badge/version-1.3.0-blue" alt="App version 1.3.0">
  <img src="https://img.shields.io/badge/Android_API-24%2B-green" alt="Minimum Android API 24">
  <img src="https://img.shields.io/badge/source_lines-26.8k-informational" alt="26.8 thousand tracked C# and XAML source lines">
</p>

<h2 align="center">Download</h2>

<p align="center">
  <a href="https://apps.obtainium.imranr.dev/redirect?r=obtainium%3A%2F%2Fapp%2F%257B%2522id%2522%253A%2522com.mcalc.app%2522%252C%2522url%2522%253A%2522https%253A%2F%2Fgithub.com%252FIRefactoredThat%252FMCalc%2522%252C%2522author%2522%253A%2522IRefactoredThat%2522%252C%2522name%2522%253A%2522MCalc%2522%257D"><img src="assets/badge_obtainium.png" width="240" alt="Get it on Obtainium"></a>
  <br><br>
  <a href="https://github.com/IRefactoredThat/MCalc/releases"><img src="assets/badge_github.svg" width="240" alt="Get it on GitHub"></a>
</p>

## Features

### Expression Evaluation

- **High precision** - custom numeric type to support accuracy and precision
- **Real-time calculation** - results update as you update the expression, not just when you press =
- **Arithmetic operations** - add (`+`), subtract (`-`), divide (`÷`), multiply (`×`)
- **Scientific operations** - power (`^`), square root (`√`), cube root (`∛`), natural log (`ln`), base-10 log (`log`), factorial (`n!`), modulo (`%`)
- **Trigonometric operations** - standard (`sin`, `cos`, `tan`), inverse (`asin`, `acos`, `atan`), reciprocal (`sec`, `csc`, `cot`), their inverses (`asec`, `acsc`, `acot`), and the complete **hyperbolic** set: `sinh`, `cosh`, `tanh`, `csch`, `sech`, `coth`, `asinh`, `acosh`, `atanh`, `acsch`, `asech`, `acoth`
- **Angle modes** - switch between radians (RAD) and degrees (DEG)
- **Constants** - built-in `π` and `e`

### Numeral System Converter

- **Four bases at once** - binary, octal, decimal, and hexadecimal fields stay in sync as you type
- **Tap to switch** - pick any field as the active base and keep the value intact while switching
- **Fractional conversion** - convert values with fractional parts, not just whole numbers
- **Repeating digits** - show recurring fractional digits in parentheses like `0.1(9)`, or turn the notation off
- **Two's complement** - represent negative values in non-decimal bases using two's complement
- **Shared formatting** - follows your decimal and thousand separator settings

### Customizable Keypad

- **Three layouts** - `Simple` (classic phone layout), `Mixed` (adds scientific keys), or `Custom`
- **Fully custom layouts** - design your own keypad in the spreadsheet-style layout editor: set the grid size, place any function on any cell, and span cells across multiple rows or columns
- **Subgrid or carousel cells** - lay out each cell's buttons as a regular subgrid or as a carousel
- **Drag to reorder** - arrange the buttons inside a cell by dragging, then preview the layout before using it
- **Spacing and roundness** - adjust the gap between buttons and how round they are across all layouts
- **Inverse functions at a tap** - toggle between trigonometric and hyperbolic functions and their inverses without cluttering the UI

### Appearance & Theming

- **Material 3 dynamic theming** - seven scheme styles: Vibrant, TonalSpot, Expressive, Rainbow, FruitSalad, Content, Fidelity
- **Wallpaper-based colors** - on Android 12+, pull colors straight from your wallpaper
- **Derived color control** - pick a seed color and get the entire palette derived
- **Manual color control** - pick each color for the palette separately
- **Custom color presets** - a bunch of predefined palettes with base-16 schemes you know
- **Light, dark, or auto** - follow the system theme or lock to one
- **Darker mode** - darken the tone of colors to reduce eye strain and save battery
- **Fine-tuned typography** - three monospace fonts or your system font, with independent scaling for input, output, history, and every settings screen (open to changing fonts)

### Usability

- **Expression history** - calculations save after clicking =; tap any entry to recall it
- **Click to copy** - automatically copies expression or result from history into the current calculation
- **Live formatting** - configurable decimal separator (comma or period)
- **Smart E-notation** - force scientific notation on, off, or let it switch automatically by magnitude
- **Configurable animations** - toggle or set click, transition, and morph animations
- **Responsive layout** - calculator controls and text adapt when the device orientation changes

### In-app screenshots

| | | |
|:---:|:---:|:---:|
| <img src="screenshots/display.png" width="230" alt="Main calculator display"> | <img src="screenshots/history.png" width="230" alt="Expression history"> | <img src="screenshots/formatting.png" width="230" alt="Number formatting settings"> |
| <img src="screenshots/settings.png" width="230" alt="Settings"> | <img src="screenshots/appearance.png" width="230" alt="Appearance settings"> | <img src="screenshots/layout.png" width="230" alt="Custom layout editor"> |
