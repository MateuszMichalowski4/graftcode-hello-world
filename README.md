# How to Run the Project

## 1. Build the backend service

From the root folder:

```bash
dotnet build .\graftcode-hello-world\graftcode-hello-world.csproj -c Release
```

## 2. Start Graftcode Gateway
Go to the folder where gg.exe is located and run:

```bash
gg.exe --projectKey "<projectKey>" --modules "C:\FULL\PATH\TO\graftcode-hello-world.dll"
```
Replace `<projectKey>` with the actual project key you have in Graftcode.

After set up:
- WebSocket `ws://localhost:80/ws`
- Vision UI `http://localhost:81/GV`

## 3. Run the client
In a new terminal:

```bash
dotnet run --project .\HelloClient\HelloClient.csproj
```