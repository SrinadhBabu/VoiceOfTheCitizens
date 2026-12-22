param([string]$GameRoot)
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$roots=@($GameRoot,"D:\SteamLibrary\steamapps\common\Cities Skylines II","C:\Program Files (x86)\Steam\steamapps\common\Cities Skylines II")
$root=$roots | Where-Object {$_ -and (Test-Path "$_\Cities2_Data\Managed\Game.dll")} | Select-Object -First 1
if(!$root){throw "Supply -GameRoot with the Cities Skylines II folder."}
$managed="$root\Cities2_Data\Managed"
$refs=Get-ChildItem $managed -Filter *.dll | Where-Object {$_.BaseName -match "^(mscorlib|netstandard|System|System.Core|Game|Colossal.*|Unity.Entities|Unity.Collections|Unity.Mathematics|Unity.Burst|UnityEngine.*)$"} | ForEach-Object {"/reference:"+$_.FullName}

Add-Type -Path "$PSHOME\Microsoft.CodeAnalysis.dll","$PSHOME\Microsoft.CodeAnalysis.CSharp.dll"
$refs=[Microsoft.CodeAnalysis.MetadataReference[]]@($refs | ForEach-Object {[Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile($_.Substring(11))})
$trees=[Microsoft.CodeAnalysis.SyntaxTree[]]@('Mod.cs','Council.cs','CityTalk.cs','Memory.cs','Mandate.cs','Signals.cs','Desk.cs','WorldEffects.cs','League.cs','Discussion.cs','Sidebar.cs','March.cs','Road.cs','NativeChirps.cs','Voices.cs','Living.cs','City.cs','Society.cs','Reactions30.cs','Dashboard.cs','Live30.cs' | ForEach-Object {[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([string](Get-Content $_ -Raw))})
$options=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]::DynamicallyLinkedLibrary).WithDeterministic($true).WithOptimizationLevel([Microsoft.CodeAnalysis.OptimizationLevel]::Release)
$build=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create('VoiceOfTheCitizens',$trees,$refs,$options)
$out=[IO.MemoryStream]::new()
$result=$build.Emit($out)
$result.Diagnostics | Where-Object Severity -ne Hidden | ForEach-Object {$_.ToString()}
if(!$result.Success){throw "Build failed"}
[IO.File]::WriteAllBytes("$PSScriptRoot\VoiceOfTheCitizens.dll",$out.ToArray())
$out.Dispose()
Write-Host 'Build passed'











