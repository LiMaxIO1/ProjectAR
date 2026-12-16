param([string]$Unity = '')
$ErrorActionPreference = 'Stop'
$Project = $PSScriptRoot
$Version = '2022.3.62f1'
$APK = Join-Path $Project 'Builds\OrangeAR-Honor200.apk'
$Log = Join-Path $Project 'build.log'
if (!$Unity) {
    $Default = Join-Path $env:ProgramFiles "Unity\Hub\Editor\$Version\Editor\Unity.exe"
    if (Test-Path $Default) { $Unity = $Default }
    else {
        $Folder = Join-Path $env:ProgramFiles 'Unity\Hub\Editor'
        if (Test-Path $Folder) {
            $Editors = @(Get-ChildItem $Folder -Directory | Where-Object Name -Like '2022.3.*' | Sort-Object Name -Descending)
            foreach ($Editor in $Editors) {
                $Candidate = Join-Path $Editor.FullName 'Editor\Unity.exe'
                if (Test-Path $Candidate) { $Unity = $Candidate; break }
            }
        }
    }
}
if (!$Unity -or !(Test-Path $Unity)) { throw 'Unity 2022.3 LTS not found. Install Unity and Android Build Support (SDK, NDK, OpenJDK) through Unity Hub, or pass -Unity path.' }
$Android = Join-Path (Split-Path $Unity) 'Data\PlaybackEngines\AndroidPlayer'
if (!(Test-Path $Android)) { throw 'Android Build Support missing. Add Android Build Support with SDK, NDK and OpenJDK in Unity Hub.' }
if (Test-Path $APK) { Remove-Item $APK }
$Args = @('-batchmode','-quit','-projectPath',('"'+$Project+'"'),'-buildTarget','Android','-executeMethod','OrangeARBuilder.Build','-logFile',('"'+$Log+'"'))
Write-Host 'Building Orange AR. Unity may download packages on the first run.'
$Process = Start-Process -FilePath $Unity -ArgumentList $Args -Wait -PassThru
if ($Process.ExitCode -ne 0 -or !(Test-Path $APK)) { throw "Build failed (exit $($Process.ExitCode)). See $Log" }
Write-Host "APK created: $APK"
Invoke-Item (Split-Path $APK)
