# Gematria

A Windows desktop calculator for exploring the numerical value of Hebrew text.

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

## Getting started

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

## Built with

C#, .NET 8, WinUI 3, and the Windows App SDK.
