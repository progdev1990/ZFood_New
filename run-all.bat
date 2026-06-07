@echo off
echo ====================================================
echo Starting Jamkaran Lottery System (Backend + Frontend)
echo ====================================================
echo.

echo Starting .NET 8 Web API...
start cmd /k "cd src\WebAPI && dotnet build && echo Running... && dotnet run"

echo Waiting 5 seconds for API to initialize...
timeout /t 5 /nobreak > nul

echo Starting Vue 3 Frontend...
start cmd /k "cd frontend && npm install && echo Running... && npm run dev"

echo.
echo Both services are starting in new windows!
echo - Web API (Swagger) will be at: https://localhost:7xxx/swagger
echo - Frontend will be at: http://localhost:5173
pause
