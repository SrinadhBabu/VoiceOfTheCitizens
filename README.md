# Voice of the Citizens 0.2.0

[Paradox Mods release 173047](https://mods.paradoxplaza.com/mods/173047/Windows) for Cities Skylines II. Tested with game version 1.7.0f1.

Open City hall after the simulation starts. At 200 residents, petitions start appearing when the city falls short of a service goal. Counts are estimates. Approval and decision history reset on reload. Close the panel before building or bulldozing because clicks can reach the city underneath.

## Source and build

Mod.cs registers the simulation system, samples city counts every 4,096 updates and draws the panel. Council.cs implements petitions, scoring and history. Tests.cs and Stress.cs are independent test programs for the council logic.

Use PowerShell 7 with the bundled Microsoft.CodeAnalysis assemblies and a local Windows installation of the game. Run from this directory.

    ./Build.ps1 -GameRoot "D:\SteamLibrary\steamapps\common\Cities Skylines II"

Substitute your installation directory. The script reads the managed game assemblies and produces VoiceOfTheCitizens.dll locally. It does not install or publish anything.

## Release identification

SHA-256 of the original packaged DLL (builds can differ due to compiler-generated identifiers)

    E55B2FA9ED94EDCC906707AE7E1F8A93D38D0F923E89DDBD7E2739D73D4275BB
