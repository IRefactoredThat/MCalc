<p align="center">
  <img src="assets/app-icon.svg" width="72" height="72" alt="MCalc app icon">
</p>

<h1 align="center">MCalc</h1>

<p align="center"><big>A clean, high-precision calculator and numeral-system converter for Android, built with .NET 11 MAUI. MCalc prioritizes readability, customization, and the advanced functions most basic mobile calculators leave out.</big></p>

<p align="center">
  <img src="https://img.shields.io/badge/version-1.6.0-blue" alt="App version 1.6.0">
  <img src="https://img.shields.io/badge/Android_API-24%2B-green" alt="Minimum Android API 24">
  <img src="https://img.shields.io/badge/source_lines-32.9k-informational" alt="32.9 thousand tracked C# and XAML source lines">
</p>

<h2 align="center">Download</h2>

<p align="center">
  <a href="https://apps.obtainium.imranr.dev/redirect?r=obtainium%3A%2F%2Fapp%2F%257B%2522id%2522%253A%2522com.mcalc.app%2522%252C%2522url%2522%253A%2522https%253A%2F%2Fgithub.com%252FIRefactoredThat%252FMCalc%2522%252C%2522author%2522%253A%2522IRefactoredThat%2522%252C%2522name%2522%253A%2522MCalc%2522%257D"><img src="assets/badge_obtainium.png" width="240" alt="Get it on Obtainium"></a>
  <br><br>
  <a href="https://github.com/IRefactoredThat/MCalc/releases"><img src="assets/badge_github.svg" width="240" alt="Get it on GitHub"></a>
</p>

### Verifying the APK

Every release is signed with the same key. To check that an APK is genuine, compare its signing certificate with this SHA-256 fingerprint (for example with [AppVerifier](https://github.com/soupslurpr/AppVerifier), or `apksigner verify --print-certs`):

```
com.mcalc.app
84:B2:A3:3B:1B:E2:B7:1A:AC:EC:C0:1E:5F:92:CA:72:04:64:12:41:C3:D8:D0:46:3A:43:B9:56:A9:35:64:60
```

## Features

MCalc consists of a calculator, a programmer calculator, a numeral system converter, and a date calculator, plus a lot of settings, both shared and per-page.

### Calculator

- **High precision** - custom numeric type to support accuracy and precision
- **Real-time calculation** - results update as you update the expression, not just when you press =
- **Arithmetic operations** - add (`+`), subtract (`-`), divide (`÷`), multiply (`×`)
- **Scientific operations** - power (`^`), square root (`√`), cube root (`∛`), natural log (`ln`), base-10 log (`log`), factorial (`n!`), modulo (`%`)
- **Trigonometric operations** - standard (`sin`, `cos`, `tan`), inverse (`asin`, `acos`, `atan`), reciprocal (`sec`, `csc`, `cot`), their inverses (`asec`, `acsc`, `acot`), and the complete **hyperbolic** set: `sinh`, `cosh`, `tanh`, `csch`, `sech`, `coth`, `asinh`, `acosh`, `atanh`, `acsch`, `asech`, `acoth`
- **Inverse functions at a tap** - toggle between trigonometric and hyperbolic functions and their inverses without cluttering the UI
- **Angle modes** - switch between radians (RAD) and degrees (DEG)
- **Constants** - built-in `π` and `e`

### Programmer Calculator

- **Four bases** - evaluate expressions in binary, octal, decimal, or hexadecimal
- **Bitwise operators** - `and`, `or`, `xor`, `not`, `nand`, `nor`, `xnor`, and bit shifts (`lsh`, `rsh`)
- **One-tap base switching** - cycle the active base and the current input is converted to it

### Numeral System Converter

- **Four bases at once** - binary, octal, decimal, and hexadecimal fields stay in sync as you type
- **Tap to switch** - pick any field as the active base and keep the value intact while switching
- **Fractional conversion** - convert values with fractional parts, not just whole numbers
- **Repeating digits** - show recurring fractional digits in parentheses like `0.1(9)`, or turn the notation off
- **Two's complement** - represent negative values in non-decimal bases using two's complement
- **Own decimal places** - set how many fractional digits the converter shows, separately from the calculators

### Date Calculator

- **Time between dates** - type or pick two dates to see the years, months, weeks, and days between them
- **Add or subtract** - type any amount to get the resulting date
- **Optional time** - include hours and minutes, with a clock for picking them
- **Display options** - choose the order of day, month, and year, leading zeros, and which units amounts are shown in
- **Calendar events** - create an event on the resulting date in your calendar app

### Customizable Keypad

- **Three layouts** - `Simple` (classic phone layout), `Mixed` (adds scientific keys), or `Custom`
- **Fully custom layouts** - design your own keypad in the spreadsheet-style layout editor: set the grid size, place any function on any cell, and span cells across multiple rows or columns
- **Subgrid or carousel cells** - lay out each cell's buttons as a regular subgrid or as a carousel
- **Drag to reorder** - arrange the buttons inside a cell by dragging, then preview the layout before using it
- **Spacing and roundness** - adjust the gap between buttons and how round they are on every keypad

### Appearance & Theming

- **Material 3 dynamic theming** - seven scheme styles: Vibrant, TonalSpot, Expressive, Rainbow, FruitSalad, Content, Fidelity
- **Wallpaper-based colors** - on Android 12+, pull colors straight from your wallpaper
- **Derived color control** - pick a seed color and get the entire palette derived
- **Manual color control** - pick each color for the palette separately
- **Custom color presets** - a bunch of predefined palettes with base-16 schemes you know
- **Light, dark, or auto** - follow the system theme or lock to one
- **Darker mode** - darken the tone of colors to reduce eye strain and save battery
- **Fine-tuned typography** - Inconsolata, your system font, or a font file you import, with independent scaling for input, output, history, and every settings screen

### Usability

- **Expression history** - calculations save after clicking =; tap any entry to recall it. Each calculator keeps its own history
- **Click to copy** - automatically copies expression or result from history into the current calculation
- **Live formatting** - configurable decimal separator (comma or period) and thousand separator (comma, period, space, or none), used on every page
- **Smart E-notation** - force scientific notation on, off, or let it switch automatically by magnitude
- **Configurable animations** - toggle or set click, transition, and morph animations
- **Responsive layout** - every page adapts its display, keypad, and text when the device rotates

### In-app screenshots

| | | |
|:---:|:---:|:---:|
| <img src="screenshots/display.png" width="230" alt="Main calculator display"> | <img src="screenshots/history.png" width="230" alt="Expression history"> | <img src="screenshots/formatting.png" width="230" alt="Number formatting settings"> |
| <img src="screenshots/settings.png" width="230" alt="Settings"> | <img src="screenshots/appearance.png" width="230" alt="Appearance settings"> | <img src="screenshots/layout.png" width="230" alt="Custom layout editor"> |

## AI usage

Parts of MCalc's code, tooling, and documentation were written with the help of AI coding assistants, including Claude (Anthropic) through Claude Code. [`AGENTS.md`](AGENTS.md) describes the conventions these assistants follow. Every change is reviewed, tested, and committed by the maintainer.

## License

MCalc is licensed under the [MIT License](LICENSE). Bundled fonts and libraries keep their own licenses; see [`THIRD_PARTY_NOTICES.md`](THIRD_PARTY_NOTICES.md).
