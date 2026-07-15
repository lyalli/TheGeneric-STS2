# The Generic

## Setup Instructions

1. Copy `Directory.Build.props.template` to `Directory.Build.props`.
2. Open `Directory.Build.props` and configure `GodotPath` to point to your local MegaDot 4.5.1 executable.
3. If the game directory cannot be automatically discovered, you can uncomment and set `<Sts2Path>` in your `Directory.Build.props`.
4. Run `dotnet build`.

## Latest Config
- STS2 Version: v0.108.0 (beta)
- MegaDot Version: 4.5.1
- BaseLib Version: 3.3.5
- Language: C# 14, .NET 9 (.NET 10 required for build)
- Date: 2026-07-15
- OS Tested On: Linux (Fedora 44)
