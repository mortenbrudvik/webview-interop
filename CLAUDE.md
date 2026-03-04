# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run Commands

```bash
# Build entire .NET solution
dotnet build

# Build and run frontend (outputs to src/WebViewInterop.TodoApp/wwwroot/)
cd frontend && npm install && npm run build

# Run app (production mode, requires frontend built first)
dotnet run --project src/WebViewInterop.TodoApp

# Run app (dev mode, requires Vite dev server running separately)
dotnet run --project src/WebViewInterop.TodoApp -- --dev

# Start both Vite dev server + .NET app concurrently
pwsh scripts/dev.ps1

# Frontend dev server only (http://localhost:5173)
cd frontend && npm run dev

# Lint frontend
cd frontend && npm run lint
```

## Architecture

Tauri-inspired desktop framework: C# backend + React frontend communicating via JSON IPC over WebView2's `PostWebMessageAsJson`/`postMessage`.

### Project Dependency Graph

```
Core ← Ipc
Core ← Storage
Core + Ipc ← Host
Core + Ipc + Host + Storage ← TodoApp
```

- **Core** — Domain models (`TodoItem`), IPC message envelopes (`IpcRequest`/`IpcResponse`/`IpcEvent`), abstractions (`ICommandHandler`, `ICommandDispatcher`, `IIpcBridge`, `ITodoRepository`)
- **Ipc** — `CommandRegistry` (string→handler map), `CommandDispatcher`, `IpcMessageRouter` (JSON deserialization + dispatch + response via bridge)
- **Host** — `WebView2Bridge` (implements `IIpcBridge`, marshals to UI thread), `MainForm` (WinForms + WebView2, dev server or `app.local` virtual host)
- **Storage** — `JsonFileTodoRepository` (thread-safe via `SemaphoreSlim`, in-memory cache, persists to `%LOCALAPPDATA%/WebViewInterop/todos.json`)
- **TodoApp** — Command records, handlers, `Program.cs` composition root (no DI container)

### IPC Protocol

| Direction | Format |
|-----------|--------|
| JS → C# | `{ id, type: "invoke", command, payload }` |
| C# → JS (response) | `{ id, type: "response", success, data, error }` |
| C# → JS (event) | `{ type: "event", event, payload }` |

Frontend `invoke<T>(command, payload)` correlates by request ID (`req-{counter}`), with 10s timeout.

### Frontend Structure

- `bridge/ipc.ts` — `invoke<T>()` and `listen()` over `window.chrome.webview`
- `features/todos/todoApi.ts` — Type-safe wrappers calling `invoke` with command names
- `hooks/useTodos.ts` — React state management hook
- `App.tsx` — Todo list UI with inline styles

## Key Conventions

- **Command names** use snake_case strings: `get_todos`, `add_todo`, `update_todo`, `delete_todo`
- **JSON serialization** uses `JsonNamingPolicy.CamelCase` with `PropertyNameCaseInsensitive = true` everywhere
- **Handlers** implement `ICommandHandler.HandleAsync(JsonElement? payload)` — each handler deserializes the `JsonElement` to its own command record type
- **Handler registration** is manual in `Program.cs` via `CommandRegistry.Register(name, handler)`
- **Threading**: `WebView2Bridge` marshals to UI thread; `JsonFileTodoRepository` uses `SemaphoreSlim`
- **Production hosting**: `SetVirtualHostNameToFolderMapping("app.local", wwwroot/)` avoids `file://` CORS issues
- **Dev mode**: Pass `--dev` flag; navigates WebView2 to `http://localhost:5173` (Vite)
