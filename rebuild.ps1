Write-Host "Stopping running API processes..." -ForegroundColor Yellow
Get-Process -Name StudentManagement.API -ErrorAction SilentlyContinue | Stop-Process -Force
Get-Process -Name iisexpress -ErrorAction SilentlyContinue | Stop-Process -Force

Write-Host "Cleaning solution..." -ForegroundColor Yellow
dotnet clean "StudentManagementSystem.slnx"

Write-Host "Building solution..." -ForegroundColor Yellow
dotnet build "StudentManagementSystem.slnx"

Write-Host "Done." -ForegroundColor Green
