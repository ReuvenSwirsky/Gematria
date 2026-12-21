# Gematria

A desktop calculator for exploring the numerical value of Hebrew text. The Windows app uses WinUI 3; the Linux app uses Avalonia UI. Both share the same .NET 8 calculation library.

![Gematria app showing the full calculator and a total of 376](docs/gematria-app.png)

## Features

- Calculate totals as you type or use the on-screen Hebrew keypad.
- Choose from four calculation methods, including elevated values for final letters.
- Insert letters at the cursor, or use the clear, delete, and space buttons.
- Enter spaces, punctuation, and other characters freely: only Hebrew letters are scored.

## Calculation methods

| Method | How letters are scored |
| --- | --- |
| **Standard · Mispar Hechrechi** | Traditional values from 1 to 400; final forms use their base-letter values. |
| **Elevated finals · Mispar Gadol** | Standard values, except ך, ם, ן, ף, and ץ are worth 500, 600, 700, 800, and 900. |
| **Ordinal · Mispar Siduri** | Alphabet positions from 1 to 22; final forms share their base-letter position. |
| **Reduced · Mispar Katan** | Each standard letter value is reduced cyclically to a value from 1 to 9. |

For example, שלום has a standard value of **376**: ש (300) + ל (30) + ו (6) + ם (40).

## Shared calculation library

`Gematria.Core` is a plain `net8.0` class library. It owns the letter tables, final-letter values, ordinal values, the 27-letter Hebrew keypad, and scoring for Hechrechi, Gadol, Siduri, and Katan. The WinUI 3 window and the Avalonia Linux window both call this library.

## Windows (WinUI 3)

### Requirements

- Windows 10 version 1809 or later, or Windows 11.
- Visual Studio with the **.NET desktop development** and **Windows application development** workloads, including WinUI and MSIX tooling.
- .NET 8 SDK and a Windows SDK compatible with the project.

### Run from source

1. Clone the repository and open `Gematria.csproj` in Visual Studio.
2. Restore NuGet packages if prompted.
3. Select the platform matching your machine (`x64`, `x86`, or `ARM64`).
4. Build and run the packaged app with **F5**.

Select a calculation method, then type Hebrew text or select letters on the keypad. The total updates as the text or method changes.

## Linux (Avalonia UI)

The Linux GUI lives in `Gematria.Linux` and targets `net8.0`. It provides the same calculator flow: right-to-left Hebrew input, the 27-letter keypad, the four methods, a live total and letter breakdown, and Clear / Backspace / Space controls.

![Linux Avalonia Gematria calculator showing שלום with a total of 376](docs/gematria-linux-app.png)

### Requirements

- .NET 8 SDK
- A desktop session with X11 or Wayland
- Hebrew-capable fonts, for example:

```bash
sudo apt-get update
sudo apt-get install -y fonts-noto fonts-noto-core
```

`Noto Sans Hebrew` is the preferred face. The app also falls back through Noto Serif Hebrew, DejaVu Sans, Liberation Sans, and other installed fonts.

### Build and run from source

```bash
dotnet restore Gematria.Linux/Gematria.Linux.csproj
dotnet build Gematria.Linux/Gematria.Linux.csproj -c Release
dotnet run --project Gematria.Linux/Gematria.Linux.csproj -c Release
```

Optional startup arguments:

```bash
dotnet run --project Gematria.Linux/Gematria.Linux.csproj -- --text שלום --method hechrechi
```

`--method` accepts `hechrechi`, `gadol`, `siduri`, or `katan`.

### Publish a standalone Linux executable

Self-contained single-file builds include the .NET runtime and Avalonia native libraries (`libSkiaSharp` and `libHarfBuzzSharp`).

**linux-x64**

```bash
dotnet publish Gematria.Linux/Gematria.Linux.csproj -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true
```

The executable is written to:

```text
Gematria.Linux/bin/Release/net8.0/linux-x64/publish/Gematria
```

Run it with:

```bash
chmod +x Gematria.Linux/bin/Release/net8.0/linux-x64/publish/Gematria
./Gematria.Linux/bin/Release/net8.0/linux-x64/publish/Gematria
```

**linux-arm64**

```bash
dotnet publish Gematria.Linux/Gematria.Linux.csproj -c Release -r linux-arm64 --self-contained -p:PublishSingleFile=true
```

The executable is written to:

```text
Gematria.Linux/bin/Release/net8.0/linux-arm64/publish/Gematria
```

Copy that file to an ARM64 Linux machine, mark it executable, and run `./Gematria`.

### Tests

```bash
dotnet test Gematria.Linux.sln
dotnet test Gematria.Tests/Gematria.Tests.csproj
```

The tests cover all four methods, final letters ך ם ן ף ץ, multi-word phrases, punctuation and other non-Hebrew characters, and empty input.

## Built with

C#, .NET 8, WinUI 3, the Windows App SDK, and Avalonia UI.
