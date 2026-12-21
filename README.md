# Voice of the Citizens

[Paradox Mods • 173047](https://mods.paradoxplaza.com/mods/173047/Windows) · Cities: Skylines II · Windows · 1.0.0-rc4

[Feedback and bug reports](https://forum.paradoxplaza.com/forum/threads/voice-of-the-citizens.1956199/)

## RC4 in Chirper

Enable Chirper notifications and look for #CityTalk in the regular feed. Open City Hall → CityTalk → Discuss to reply or dislike a post. A sampled citizen represents the speaker, so the name may differ. Replies stay local to your city.

What happens when you promise a new school, raise taxes to pay for it, then miss the deadline? Families remember. Your approval drops, the Gazette covers the broken promise, and you may face a tougher election.

Voice of the Citizens adds local politics to Cities: Skylines II. Your city keeps its own name. Fictional residents respond to what changes in the simulation, and your decisions shape public trust, protests and election results.

## Start at City hall

Enable the mod, load a city and let the simulation run. With the default selection tool active, open City hall in the upper left. Drag the header to move the panel and use + or − to resize it. The panel hides while other tools are active. Close it before building or demolishing.

For a first run, open Services, choose a petition and watch CityTalk after you act. Budget and migration effects start off. Try this release candidate on a separate save.

## Listen to your city

**CityTalk** gives residents names, occupations and opinions. Follow reactions to taxes, traffic, transit lines, electricity prices, police funding, air pollution, lost homes, homelessness, parks, schools and healthcare. The feed holds 36 messages. Quick changes between reviews can be missed.

**The Gazette** shows breaking news, trending voices, weekly summaries and a 40-story archive. A missed promise can become a scandal. A successful negotiation can lead to recovery coverage.

**Districts** lets you compare local polls, read street interviews and review the last vote. Up to 64 districts are scored using citywide opinion, service sites inside each district and an air sample at each district center. These are simulated opinions. Each sampled district has equal weight on election day.

## Make promises carefully

At 200 residents, petitions can appear for schools, parks, fire stations, police stations, healthcare and homelessness. Services compares site counts with population targets. It cannot measure staffing or capacity. Petition shows the goal and time left.

- Keep a promise and earn 6 approval and 10 trust.
- Break one and lose 6 approval and 16 trust.
- Decline a request and lose 3 approval and 6 trust.
- Meet a request without pledging and earn 2 approval and 4 trust.
- Let an unanswered request expire and lose 2 approval and 4 trust.

A normal petition lasts 24 reviews. Below 35 trust you get 16, with no delay. At 75 trust you get 28. When eligible, delay once for eight more reviews. Below 30 approval, delays stop and new petitions can arrive immediately.

History tracks recent decisions. Opinion charts the last 24 approval readings and shows residential, commercial, industrial and office taxes alongside your record of kept and broken promises.

## Govern through a crisis

Call a press conference, hold a public hearing or negotiate a settlement. A hearing earns 3 trust but costs 2 approval. A briefing can backfire when trust is low. Council votes let you switch between a neutral budget, investment grants and mediation. Hold a referendum on mediation or propose four weekly reviews of incentives for a selected district. Votes and incentives share a six-review cooldown.

At 30 unrest, residents rally. At 65, a strike reduces business confidence. Below 40, workers return. Near a recognized City Hall, the mod can show temporary marchers with signs. It can request a temporary road closure on a connected street. Traffic rerouting remains experimental. Strikes do not remove workers from their jobs.

## Run for re-election

Every four in-game years, your Civic List faces Morgan Vale of Reform. Launch a campaign for 3 poll points and pledge to keep two new promises. Deliver for a 5-point election bonus or miss the target and lose 8. You need more than 50% to win. Track wins, losses, career badges and legacy. Choose Relaxed, Standard or Hard difficulty. An optional defeat penalty locks council actions for 16 reviews while you keep playing.

## Choose how much changes in your save

Impact previews business confidence, investment, tourism reputation, migration pressure and the weekly budget effect. These figures are estimates. Two optional controls can affect the game directly. Each requires a second click and resets to off on load.

- Budget effects can add or deduct up to 5,000 per observed week. They skip unlimited money and low reserves.
- Migration effects can adjust household arrival speed by up to 10%. Existing households are never forced out.

Turning a setting off does not undo money or population changes already saved.

## Performance and records

Choose Eco, Balanced or Immersive under Options. They review the city every 8,192, 4,096 or 2,048 simulation updates respectively. Intervals double at 250,000 residents. This changes how fast review-based deadlines pass. In-game FPS impact has not yet been measured.

Political records save locally each observed week. Opinion also offers manual save and restore. Saves with the same city name share one political history, so an older save can show later council decisions.

Optional community rankings require a separately hosted server. No server comes configured. You can review the destination, random city alias and poll score before sharing. No city name or save file is uploaded.

## Test a local build

1. Exit Cities II. Create a separate Skyve test playset based on your usual playset. Exclude the subscribed Voice of the Citizens from the test playset only. Leave other required content enabled.
2. Build the DLL first or extract the supplied test package. Copy only the VoiceOfTheCitizens folder containing the DLL to the game's local Mods folder under AppData/LocalLow/Colossal Order/Cities Skylines II. Never replace an existing mod folder. Refresh Skyve and enable the local copy only for testing. Confirm a single VoiceOfTheCitizens assembly loads in Modding.log.
3. Use a duplicate save, keeping autosave off. Open City hall while the default selection tool is active. The plus and minus buttons resize the panel. Drag its header to move it. Close the panel before using construction tools. Input can reach the game underneath.
4. Compare the same camera, simulation speed, weather and city with the mod disabled and enabled. Warm up first, then record three 60-second runs each for closed panel and open panel. Compare frame times, simulated time advanced, CPU and memory. Also verify loading, city switching, renaming, a four-year election, district changes and performance above 250k and 500k. No in-game FPS or compatibility claim has been verified.
5. To revert, quit the game, move the local test folder out of Mods, and switch to the original playset. Changes already saved in a test city's economy persist in that save.

## Optional community leaderboard
No public server is bundled or configured. A community operator can run league.py on Python 3.12 behind an HTTPS reverse proxy on /scores with request size limits, timeouts and rate limiting. The service listens on localhost port 8787. It stores a random city alias and latest poll score in SQLite. Ties share rank. This is a casual, self-reported leaderboard with no fraud protection.
To opt in, place a trusted HTTPS URL ending in /scores in CivicVoice/league.txt inside the game's user data folder. Under Options review the destination, alias and score before confirming. Only the alias and poll score are sent, and the server sees the network address. No automatic upload, city name or save file is sent. Other participants on that server can see top aliases and scores.


## Source
Run Check.ps1 from PowerShell 7 with the game installed. If needed supply the installation path to Build.ps1 with -GameRoot. Run python test_league.py for the leaderboard tests. Building does not publish, install or modify a game save.

