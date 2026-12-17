# SpaceNet_Interface

Windows of **SpaceNet**, a world editor for Gothic 1, Gothic Sequel and Gothic 2: Night of the Raven.
C#, .NET Framework 4. Builds `SpaceNet_Interface.dll`, one for all three games.

The editor itself, `SpaceNet.exe` and the installation: [SpaceNET](https://github.com/PanGur25/SpaceNET).

## Build

Needed: Visual Studio 2022 or its Build Tools with MSBuild, the .NET desktop tools and the C++ (x86) tools.

Once, to restore the package DllExport 1.7.4:

```bat
DllExport.bat -action Restore
```

Build:

```bat
build.cmd
```

Result: `SpaceNet_Interface\bin\x86\Release\SpaceNet_Interface.dll`.

The scripts of SpaceNET take the DLL from there if both repositories are in the same folder and this one is named
`SpaceNet_Interface`. Use both repositories from the same date: they call each other's functions.

## Contents

| Path | Contents |
| --- | --- |
| `SpaceNet_Interface\Windows` | windows |
| `SpaceNet_Interface\Common\Imports.cs` | functions taken from `SpaceNet_Union.dll` |
| `SpaceNet_Interface\Common\Exports.cs` | functions called by `SpaceNet_Union.dll` |
| `SpaceNet_Interface\Common\LocalizedStrings.cs` | captions: Ukrainian, English, German, Polish, Czech |
| `docs` | guide to the group selection: [English](docs/GROUP_SELECTION.md), [Polish](docs/GROUP_SELECTION.pl.md) |
| `tests` | tests of the group selection |

## Tests

Run from an x86 Visual Studio Developer Command Prompt after the build:

```bat
tests\run-interface-selection-tests.cmd
```

The .NET Framework 4.0 reference assemblies are needed. If they are not in the standard folder, set `NET40_REFERENCE_PATH`.

## Origins

Based on [SpacerNET_Interface](https://github.com/postm1/SpacerNET_Interface) by Liker.
The group selection comes from the [fork](https://github.com/Bezimienny111/SpacerNET_Interface) by Bezimienny111.

## License

[MIT](LICENSE.md)
