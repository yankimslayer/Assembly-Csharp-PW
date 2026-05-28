## Cursor Cloud specific instructions

- This repository is a decompiled C# `Assembly-CSharp` project for Pixel Worlds, not a full Unity project or standalone app. There are no local backend, Docker, dev-server, or game-launch commands in the repo.
- The startup update script runs `dotnet restore Assembly-CSharp.csproj`; it succeeds because the project has no NuGet package dependencies.
- `Assembly-CSharp.csproj` directly references Pixel Worlds/BepInEx IL2CPP interop DLLs from a Windows Steam install path (`F:\SteamLibrary\steamapps\common\Pixel Worlds\BepInEx\interop\...`). Build/run checks in Cursor Cloud cannot succeed until equivalent Unity, IL2CPP, PlayFab, TextMeshPro, Steamworks, and related DLLs are made available and the project references point to them.
- The committed project currently sets `<LangVersion>15.0</LangVersion>`, which the installed .NET SDK rejects. For investigation only, `dotnet build Assembly-CSharp.csproj --no-restore -p:LangVersion=preview` gets past that setting and then exposes the missing external interop assemblies.
- There is no test project. `dotnet test Assembly-CSharp.csproj --no-restore` only validates MSBuild test target discovery and reports no tests.
- `dotnet format` is the closest lint-style check, but running it across the whole decompiled tree produces very large whitespace output. Prefer focused checks such as `dotnet format Assembly-CSharp.csproj --verify-no-changes --no-restore --include <file.cs>`.
