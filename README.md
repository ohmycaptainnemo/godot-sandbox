# Godot .NET dev container

Everything needed to work on this game lives in one Docker image: the Godot
editor, the .NET SDK and the system libraries Godot needs. The host machine
only needs Docker and VS Code.

## Files

| File | Purpose |
|---|---|
| `Dockerfile` | Recipe for the image. Godot and .NET versions are set at the top. |
| `linux/devcontainer.json` | How to run the image on a Linux host. |
| `windows-wsl/devcontainer.json` | How to run the image on Windows through WSL. |
| `../.vscode/tasks.json` | "build" and "godot: open editor" tasks. |
| `../.vscode/launch.json` | F5: run the game with the C# debugger attached. |

## Host requirements

**Linux**
- Docker Engine (not Docker Desktop: it runs containers in a VM that cannot
  reach your display or GPU).
- VS Code with the "Dev Containers" extension.
- NVIDIA card: also the NVIDIA Container Toolkit, then switch the two
  commented NVIDIA lines in `linux/devcontainer.json`.

**Windows**
- WSL 2 with a Linux distro, and WSLg (included in Windows 11 and current WSL).
- Docker available inside WSL: Docker Engine installed in the distro, or
  Docker Desktop with WSL integration turned on.
- VS Code with the "WSL" and "Dev Containers" extensions.
- Keep the project inside the WSL filesystem (for example `~/games/mygame`),
  not under `/mnt/c`, and open it in VS Code from WSL (`code .`).

## First run

1. Put the `.devcontainer` and `.vscode` folders in the project's root folder
   (the one that holds, or will hold, `project.godot`).
2. Open that folder in VS Code.
3. Run "Dev Containers: Reopen in Container" from the command palette and
   pick the config for your host. The first build takes several minutes.
4. Open the editor: Terminal > Run Task > "godot: open editor".
   For a brand new project, run `godot` in the VS Code terminal instead to
   get the Project Manager, and create the project in the workspace folder.

## Daily use

- **Godot editor**: scenes, assets, Play button. Start it with the
  "godot: open editor" task.
- **VS Code**: C# editing. Ctrl+Shift+B builds, F5 runs the game with
  breakpoints working.
- `dotnet build` needs the `.sln`/`.csproj` files. Godot creates them the
  first time you add a C# script (or Project > Tools > C# > Create C# solution).

## Changing versions

Edit the two `ARG` lines in the `Dockerfile`, then run
"Dev Containers: Rebuild Container". Godot 4.8 needs .NET 10; older 4.x
releases use .NET 8. Opening a project in a newer Godot upgrades it, and that
is not reversible, so match the version the project was created with unless
you mean to upgrade.

## If something does not work

| Symptom | Likely cause |
|---|---|
| Container will not start, error mentions `/dev/dri` or `/dev/dxg` | Wrong config for this host (Linux vs Windows), or no GPU device. Remove that `runArgs` line to fall back to slow software rendering. |
| Container will not start, error mentions `pulse/native` | No PulseAudio/PipeWire socket on the host. Remove that mount and `PULSE_SERVER`. |
| `Authorization required` / `cannot open display` | Run `xhost +SI:localuser:$(id -un)` on the host and check `echo $DISPLAY` there is not empty. |
| Editor opens but is very slow | It fell back to software rendering. Run `godot --verbose` and look at the "Using Device" line. |
| Windows: black window or Vulkan errors | Create projects with the Compatibility renderer, or start with `godot --editor --rendering-driver opengl3`. |
| No sound | Usually harmless for development; check `PULSE_SERVER` and the audio mount. |
