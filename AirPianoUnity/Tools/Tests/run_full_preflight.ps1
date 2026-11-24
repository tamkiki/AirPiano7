[CmdletBinding()]
param([ValidatePattern('^[A-Za-z0-9_-]+$')][string]$LogPrefix='Preflight',[switch]$SkipKeyboard)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$exe=Join-Path $projectRoot 'Build/Windows/AirPiano.exe'
if(!(Test-Path -LiteralPath $exe)){throw 'Build Windows in Unity first.'}
$logFolder=Join-Path $projectRoot 'Reports/Logs'
[void](New-Item -ItemType Directory -Path $logFolder -Force)
$results=@()
$cases=@(@('Flower','-airPianoFlowerOnly'),@('Scenes','-airPianoScenesOnly'),@('Arduino','-bloomArduinoOnly'),@('Core',''),@('Controls','-bloomControlsOnly'),@('Scoring','-bloomScoringOnly'),@('PlayOnCue','-airPianoPlayOnCueOnly'),@('SlowPlay','-airPianoSlowPlayOnly'),@('Clicks','-bloomClickOnly'),@('Tempo','-bloomTempoOnly'),@('Dino','-bloomDinoOnly'),@('DinoUX','-bloomDinoUXOnly'),@('Demo','-bloomDemoOnly'),@('HarmonyOff','-bloomHarmonyOnly'),@('Square','-bloomControlsOnly','900','900'))
foreach($case in $cases){
    $log=Join-Path $logFolder ($LogPrefix+$case[0]+'.log')
    $width=1280;$height=720;if($case.Count -gt 2){$width=$case[2];$height=$case[3]}
    $playerArgs='-bloomVerify '+$case[1]+' -bloomBackgroundPointer -bloomDino -screen-fullscreen 0 -screen-width '+$width+' -screen-height '+$height+' -logFile "'+$log+'"'
    $player=Start-Process -FilePath $exe -ArgumentList $playerArgs -WindowStyle Normal -PassThru
    $null=$player.Handle
    $timeoutMs=240000;if($case[0] -in @('PlayOnCue','SlowPlay')){$timeoutMs=360000}
    if(!$player.WaitForExit($timeoutMs)){Stop-Process -Id $player.Id -Force;$code=124}else{$player.Refresh();$code=$player.ExitCode}
    $results+=[pscustomobject]@{suite=$LogPrefix+$case[0];exit=$code;log=$log}
    $results | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $logFolder ($LogPrefix+'Results.json')) -Encoding UTF8
    Write-Output ($case[0]+' exit '+$code)
}
if(!$SkipKeyboard){
    try {& (Join-Path $PSScriptRoot 'verify_keyboard.ps1') -LogName ($LogPrefix+'Keyboard.log') -ExtraArgs '-bloomDino';$code=$LASTEXITCODE}
    catch {Write-Warning $_;$code=2}
    $results+=[pscustomobject]@{suite=$LogPrefix+'Keyboard';exit=$code;log=(Join-Path $logFolder ($LogPrefix+'Keyboard.log'))}
    $results | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $logFolder ($LogPrefix+'Results.json')) -Encoding UTF8
}
if(@($results | Where-Object exit -ne 0).Count -gt 0){exit 2}
Write-Output 'FULL_PREFLIGHT_PASS (software and simulated serial; no physical USB upload)'
