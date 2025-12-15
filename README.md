# Blue Prince Overlay Toggle Mod

Basically just hides the overlay and cursor when you press T

Requires BepInEx 6+ to run [cuz of IL2CPP](https://docs.bepinex.dev/master/articles/user_guide/installation/unity_il2cpp.html)

Before:
![Before](./before.png)

After:
![After](./after.png)

## Download
Check the [Releases](https://github.com/VINXIS/Blue-Prince-Overlay-Toggle/releases) tab, then just dump that in the `BepInEx/plugins` folder

## Development
oh also net 6.0+ i guess

Create `Directory.Build.props` based on `Directory.Build.props.example`, and point it to ur local Blue Prince install

MAke sure u installed BepInEx IL2CPP in that Blue Prince install folder first tho

```
dotnet restore
dotnet build
```