# Voice of the Citizens
## The Living Society | 3.0 beta 1
This update fixes the repeated Panel.Text error when a welfare office tried to draw a rally label. The main panel now draws both locations.

## First visit
Use a duplicate city. Enable one copy of the mod, resume the simulation and select the default tool. Open City Hall and choose Society. Today shows the Gazette, local events and election night. Use Civic hub for parties and City pulse for diagnostics.

## Chirper
Look for #CityTalk. The normal heart stays in place. Mod posts add simulated likes, Dislike and Replies. Expand a thread to answer as mayor or reply to a specific resident. Locate appears on linked district posts. City Hall > CityTalk > Discuss is the fallback. The fictional discussions are local. Ordinary game posts keep their normal controls.

## Politics and neighborhoods
- Ballots offers surveys, consultations, project referendums, resident grants, alliances and corrections to false reports. Projects affect unrest. Turn on Treasury in Impact for budget effects.
- Locals shows annual representatives and priorities. An optional map overlay colors district labels by support. Income and land values use rotating samples. Shifts can flag displacement concerns.
- People and Inbox show resident interests, family and friend influence, recent mayor replies, influential voices, neighborhood reports and alerts.
- School, clinic, housing and air campaigns can escalate. Expect festivals, vigils after clusters of fires or floods, and general strikes during prolonged unrest.

## Streets and elections
At 30 unrest look for sign carriers at City Hall and a welfare office with a sidewalk. These figures share an adaptive limit. Experimental closures require a detour check. Election night shows district returns during the last quarter of campaign years.

## Live experiments
Society > Live starts off each session. Enable only on a copy. Options request real resident visits and return trips, police patrols, slower transit during strikes, relocation and local crime pressure. Some effects can persist in game saves. The game controls route choice, dispatch and completion. Sign carriers are visual figures, not the visiting agents. Voting uses district scores, not physical arrivals.

## Performance and compatibility
Rules changes frequency, difficulty and performance. The dashboard reports frame and review times. Separate CivicVoice30 records can import v2 automatic records. Same-name cities share a slot. Offline checks passed. Game startup, native UI layout, traffic and FPS remain unverified. Gallery images show earlier builds.

Report issues in the linked forum with your game version and the first error message.
## Build and test
Run Check.ps1 with PowerShell 7, Node.js and Cities Skylines II installed. Build.ps1 accepts -GameRoot. Package VoiceOfTheCitizens.dll and VoiceOfTheCitizens.js together. UI30.mjs checks the Chirper extension with mock bindings. OldFixture.cs targets the previous beta and ReadFixture.cs checks the new record reader.
