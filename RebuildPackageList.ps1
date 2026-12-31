Write-Host "Rebuilding package list"
gh workflow run packages-manifest.yml -R kreaton/WindowsApps
Write-Host "Rebuilding package list completed"
pause
exit
