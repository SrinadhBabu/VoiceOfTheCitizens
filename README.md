# Voice of the Citizens 0.3.0

[Paradox Mods 173047](https://mods.paradoxplaza.com/mods/173047/Windows) · Cities Skylines II 1.7.0f1


After the simulation starts, open City hall in the upper left. The panel can be dragged. Close it before using construction or demolition tools, since clicks can reach the city underneath.

CityTalk uses the current city name. The speakers are fictional groups. No real social media is involved. The last 36 messages are available in pages of three. Reviews run every 4096 simulation updates, so quick changes between reviews may go unnoticed.

Opinion charts 24 approval readings. Tax changes in four sectors affect approval by one point per percentage point in the opposite direction, with a combined tax contribution limited to +/-12. Changes to facilities, homelessness and happiness affect approval by up to four points per review. Active petition subjects score on resolution instead of receiving a second service reward.

Kept promises earn 6 approval and 10 trust. Missed promises cost 6 and 16. Declining costs 3 and 6. Ignoring a petition costs 2 and 4. Meeting a goal without pledging earns 2 and 4.
Trust below 35 gives 16 rounds and locks delays. At 75 or above a new petition gets 28 rounds. Otherwise it gets 24. Delay adds eight once. Below 30 approval, a virtual protest locks delays and removes petition cooldowns until recovery. No physical crowds, budget deductions or base-game service shutdowns.

## Build and test

Run ./Build.ps1 -GameRoot "D:\SteamLibrary\steamapps\common\Cities Skylines II" in PowerShell 7 with Roslyn, adjusting the path for your game. Check.ps1 builds with the default Steam paths and runs the regression, stress and reaction tests using .NET Framework 4.x.

Original Windows release DLL SHA-256

    96BC81F57C9333F6680B74C8BBC40E7971380A065D1C99B6F4C033505A279458
