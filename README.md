Task2

.NET MAUI application (Login → Users → Edit) that manages people in a local SQLite database through Dapper. 

Setup & Run

1. Restore packages:
   ```
   dotnet restore Task2.Core/Task2.Core.csproj
   ```
2. Pick your target:
   - **Android emulator/device** (recommended):  
     ```
     dotnet build Task2.Core/Task2.Core.csproj -t:Run -f net10.0-android
     ```
   - **Windows** (if you have the Windows App SDK workload):  
     ```
     dotnet build Task2.Core/Task2.Core.csproj -t:Run -f net10.0-windows10.0.19041.0
     ```
3. The app starts in the Login page. Any non-empty email/password lets you continue to the users list, where you can add or edit entries that are saved to `users_task2.db`.

