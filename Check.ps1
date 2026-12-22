$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
& .\Build.ps1
foreach($test in 'Tests','Stress','Reactions','MandateTests','ThreadTests','MarchTests','ChirpTests','LivingTests','CityTests'){
 & "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo "/out:$test.exe" /reference:VoiceOfTheCitizens.dll "$test.cs"
 if($LASTEXITCODE){throw "Compile failed for $test"}
 & ".\$test.exe"
 if($LASTEXITCODE){throw "Failed $test"}
}





