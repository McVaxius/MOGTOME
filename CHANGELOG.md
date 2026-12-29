2026-12-29 - 4.5.0.2 - Rotation cleanup

- **Fixed missing `/rotation cancel` messages when a duty stops or ends.** MogTome skips the optional command when Rotation Solver Reborn is unavailable.

2026-12-27 - 4.5.0.1 - ADS duty runs and GMC detection

- **Removed AutoDuty support.** Load AI Duty Solver (ADS) before starting a duty. MogTome now uses ADS even if your saved setup selected AutoDuty. You no longer need a Praetorium path file.
- **Fixed God Mod Companion detection.** Setup and Start now recognize GMC's bundled combat backend, including on systems that use a decimal comma. MogTome also restores your original combat distance using GMC's number format.

2026-12-26 - 4.5.0.0 - Compact status and warning dialogs

- **Updated Status.** Run controls follow the live state. Duty and party details sit above tomestone balances, with Shop beside the balances and secondary actions under More.
- **Updated warnings.** The shared-config warning keeps choices in one row when they fit. The first-use warning scrolls its text above the acknowledgement button.

2026-12-26 - 4.4.0.0 - Combat setup guidance

- **Updated combat setup.** Dependencies and Setup link to God Mod Companion for its bundled combat backend.

2026-12-24 - 4.3.0.6 - Guide window and Keybound Brawler typing speed

- **Fixed the Guide dimming the game and blocking the main window.** The guide opens in its own window so you can keep using the plugin while reading.
- **Raised the Keybound Brawler typing-speed limit to 9,999 WPM.** Both stage settings accept the higher limit.

2026-12-17 - 4.3.0.5 - First-run guide

- **Added a first-run guide.** Open **Guide** from the main window for the party roles, run limits and starting steps for duty farming, Blunderville and Keybound Brawler.

2026-12-13 - 4.3.0.4 - Praetorium combat startup

- **Fixed combat startup on stable BossMod Reborn.** MOGTOME now loads the duty rotation when the saved BossMod AI preset is empty.
- **Fixed combat startup after a failed death recovery.** The next duty can start combat again with the same BossMod instance and profile.

2026-12-13 - 4.3.0.3 - BossMod Reborn planner compatibility

- **Fixed BossMod Reborn combat startup.** MOGTOME selects GMC role presets and boss plans through the current BossMod Reborn planner and restores the previous selection when the run ends.

2026-12-12 - 4.3.0.2 - Optional plugin guidance

- **Updated optional plugin guidance.** Dependencies recommends DPS for background no-render and explains CustomResolution, ChillFrames, and Thick Thighs Save Lives. Use `/dps roff` to arm background no-render and `/dps ron` to restore rendering.

2026-12-12 - 4.3.0.1 - Dalamud compatibility

- **Updated Dalamud compatibility.** Rebuilt for Dalamud 15.0.4.3.

2026-12-07 - 4.3.0.0 - CN shop and Blunderville support

- **Updated Blunderville on the CN client.** Find the attendants, registrar and trader by game-data IDs, and recognize the localized leave-party prompt.
- **Fixed SHOP on the CN client.** The current and previous Itinerant Moogle exchanges appear with Chinese game sheets.

2026-12-07 - 4.2.0.39 - CN itinerant moogle shop

- **Fixed SHOP on the CN client.** The current and previous exchanges appear when the client has Chinese game sheets.

2026-12-06 - 4.2.0.38 - Tomestone balances and SHOP

- **Fixed SHOP currency selection.** The two newest exchanges are available in SHOP before visiting the Itinerant Moogle.
- **Updated tomestone title bars.** The title bars show two compact balances, with the newest tomestone you own first.

2026-12-06 - 4.2.0.37 - BossModReborn combat startup

- **Fixed BossModReborn combat startup.** MOGTOME now requires FrenRider on the BossModReborn path and briefly enables it to prepare combat presets before taking over.

2026-12-05 - 4.2.0.36 - Astronomy II tomestones

- **Fixed Astronomy II tomestones.** The title bar and farming target use Astronomy II during the event, and SHOP shows its rewards alongside Astronomy I offers.

2026-12-01 - 4.2.0.35 - Dalamud compatibility

- **Updated Dalamud compatibility.** Rebuilt for Dalamud 15.0.4.2.

2026-11-28 - 4.2.0.34 - Backdrop resource cleanup

- Release background blur and image resources while window fonts load or if glyph validation fails. The configured backdrop returns once fonts are ready.

2026-11-28 - 4.2.0.33 - On-demand interface resources

- Load window fonts and text shaping when the interface opens, then release them when it closes.
- Allocate background rendering and audio resources only while their appearance features are in use.

2026-11-27 - 4.2.0.32 - BossModReborn healer startup

- **Fixed BossModReborn healer startup.** Automatic combat uses `FRENRIDER - RANGED` and adds the equipped healer's rotation to the active copy when it is missing from the saved preset.

2026-11-22 - 4.2.0.31 - Combat host recovery

- **Fixed combat host recovery.** Stopping startup restores the selected combat host if MOGTOME temporarily disabled it.

2026-11-22 - 4.2.0.30 - Linux and Wine fonts

- **Fixed Linux and Wine font loading.** The plugin now uses bundled fonts for its interface.

2026-11-19 - 4.2.0.29 - Poetics shopping

- **Fixed Poetics delivery** so AutoRetainer starts only when this shopping run verified a purchase. The Inn or Stay choice still applies.
- **Fixed Poetics vendor recovery** so shopping can continue after a vendor fails when Lifestream is absent and no travel was submitted.

2026-11-19 - 4.2.0.28 - Combat provider replacement

- **Fixed combat provider replacement** so MOGTOME stops if its selected provider changes during startup retry or between duties.

2026-11-19 - 4.2.0.27 - Combat startup retry

- **Fixed combat startup retry** so rotation can start once the selected provider sees the player after loading.

2026-11-19 - 4.2.0.26 - GodMod manual presets in duty

- **Fixed GodMod follower movement:** Keep manual movement presets idle during duty travel and activate the exact saved preset when the party engages or the player enters combat.

2026-11-18 - 4.2.0.25 - Cooldown plan restoration

- **Fixed cooldown plan restoration** so MOGTOME restores an edited original plan after releasing its temporary selection.

2026-11-18 - 4.2.0.24 - Queued ADS repair

- **Fixed queued ADS repair** so MOGTOME checks the combat provider and duty state just before dispatch and clears requests it cannot start.

2026-11-18 - 4.2.0.23 - GodMod manual preset selection

- **Fixed GodMod manual preset selection** so an exact saved preset chosen after MOGTOME starts applies at duty startup or during an active duty.

2026-11-18 - 4.2.0.22 - Combat provider checks during startup

- **Fixed startup provider changes** so queued setup stops if the selected combat provider unloads or switches to another host. MOGTOME leaves the duty backend alone if the provider is lost during startup.

2026-11-18 - 4.2.0.21 - Follower combat and duty transitions

- **Fixed follower combat:** Start attacking eligible enemies when the party engages. The duty backend keeps control of movement until the follower enters combat.
- **Fixed duty transitions:** Preserve the selected combat provider through normal duty cleanup so combat can start in the next duty.
- **Updated combat provider support:** Use either GodMod alone or God Mod Companion with a ready BossModReborn. MOGTOME selects existing presets and plans supplied by the provider. On GodMod 7.5.8.4, use an existing exact manual preset or a matching bound plan until the suite defaults are available.
- **Fixed startup and status:** Show the provider requirement before starting. If the provider becomes unavailable, cancel queued startup actions and report the actual stop reason to DAD.
- **Fixed rotation settings:** Keep saved manual preset names when their definitions are unavailable and apply external RSR healing settings after combat preset preparation succeeds.

2026-11-17 - 4.2.0.20 - Beastmaster combat startup

- **Fixed Beastmaster combat startup** by using the standard duty startup flow. GMC or GodMod handles familiar setup.

2026-11-17 - 4.2.0.19 - Beastmaster preparation

- **Added Beastmaster preparation:** Confirm the familiar loadout and active familiar before starting GodMod or BossModReborn combat.
- **Fixed familiar preferences:** Preserve saved familiar choices and strategy overrides when refreshing combat presets, and wait for the selected loadout and active familiar to be confirmed before starting combat.
- **Fixed preparation cleanup:** Limit preparation and cleanup to the current combat session while preserving newer manual choices.

2026-11-16 - 4.2.0.18 - GMC combat and recovery

- **Fixed GMC combat handoff:** Keep the selected duty backend for routing while the active GodMod or BossModReborn host handles combat movement and rotations.
- **Fixed GMC healing presets:** Confirm GMC healer rotations are available and use the matching job preset or encounter plan, retaining its healing and cooldown modules.
- **Fixed death recovery:** Restore MOGTOME's combat presets and boss plans after death, including plans without a named runtime preset, while preserving newer manual choices.
- **Fixed combat cleanup:** Restore only settings changed by MOGTOME when stopping or leaving a duty, respecting logout, account and character changes.
- **Added Beastmaster fallback:** Include the native Beastmaster rotation with automatic targeting in the fallback melee preset.

2026-11-14 - 4.2.0.17 - GodMod compatibility

- **Added GodMod support:** Automatically uses an available compatible GodMod, BMR or VBM host while preserving saved combat preferences.
- **Updated Combat startup:** Blocks startup when native hosts conflict and keeps presets, companion rotations, commands and cleanup with the selected host.
- **Fixed Combat recovery:** Restores MOGTOME's previously active rotation when native death handling clears it, respecting observed manual changes, settings and Stop.

2026-11-12 - 4.2.0.16 - Highlight contrast

- Add Highlight contrast (0–100%) to Appearance and Colour, defaulting to 50% when absent. Preserve saved zero and custom values.
- Use AethertekUI 0.3.2 for clearer controls and selection states while retaining palettes, native styling, opacity, language and existing plugin behavior.

2026-11-12 - 4.2.0.15 - Keybound acknowledgement timing

- Start the existing 750 ms acknowledgement window when input is successfully posted, so work before the send cannot consume it. Preserve the missing-input stop, typing pace, key-release timing and control safeguards.

2026-11-09 - 4.2.0.14 - Continue Poetics shopping after a vendor failure

- Skip an unresolved or failing vendor for the current run and continue with other eligible vendors, including another vendor for the same item. Try vendors again on a fresh run.
- Preserve submitted-purchase reconciliation, verified items and delivery/return checks; wait for travel and owned shop UI to settle before continuing.

2026-11-09 - 4.2.0.12 - Poetics Grand Company shopping

- Add opt-in Poetics gear purchasing in SHOP, selecting affordable unowned expert-delivery gear by seals per cost from unlocked, reachable vendors. Recheck wallet, ownership, eligibility and exact transaction receipts after each purchase.
- Add optional AutoRetainer delivery and an independent choice of Stay or the seven existing inns. Require an admitted handoff, run-purchased gear absence and ten continuous readable idle seconds before returning; busy, unknown and loading states reset the wait.
- Preserve ordinary Moogle targets and other modes' destinations, purchase review holds and owned cleanup. Add focused selection, currency, configuration and delivery-settling regression coverage.

2026-11-09 - 4.2.0.11 - Shared UI library update

- Update shared text controls and glass rendering to the reviewed AethertekUI 0.3.1 baseline.
- Poetics shopping and optional delivery/return are in progress and are not included in this update.

2026-11-04 - 4.2.0.9 - God Mod Companion Dhog healer rotations (I745)

- Use Dhog WHM, SCH, AST and SGE in the distributed ranged preset; remove Xan healer modules and duplicate HealerAI while preserving other job strategies.
- Require registered God Mod Companion rotations and matching loaded preset strategies for automatic BMR healer activation. Warn clearly when unavailable; preserve manual presets, movement-only presets and optional rotation providers.

2026-11-04 - 4.2.0.8 - BMR defaults, repair cities and KBB corrections (I724/I734-I737/I739)

- Make BMR the default combat provider and migrate existing provider selections once. Preserve later choices, optional providers, custom presets and farming targets.
- Offer all seven repair cities for both NPC repair modes. Require the exact ADS capability for city-specific no-inn travel, wait for its terminal result and keep no-inn trips outside the inn.
- Display the fixed 10,000 MGC wallet capacity without changing the 5,470 farming default or saved targets. Count acknowledged phrase submissions across focus changes while retaining key-release timing.
- Correct KBB entry wording, fit one native title/status caption and wrap settings and status at narrow window widths.

2026-11-01 - Optional GMC combat support (unversioned)

- List God Mod Companion (BMRVariantLoader), public or private, as optional. When loaded, use its currently supported BMR autorotation without enabling BossMod AI movement; retain saved combat-provider preferences.
- Omit movement modules from a temporary copy of the active job-group preset, preserving its saved definition. Defer boss-plan selection until native combat entry without changing BMR's planned-pull safety setting.
- Use the current job and boss CD plan injected by GMC in Praetorium or Porta Decumana. Keep the existing group rotation until a matching plan is ready, and return to it when no plan exists. Restore owned native selections on cleanup without installing or rewriting plans.

2026-11-01 - KBB queue, titlebar and exchange warning (I727/I722/I720, unversioned)

- Accept a fresh matching KBB duty pop after another participant declines, once native matchmaking has resumed. Preserve one Commence per visible pop and existing queue ownership.
- Resolve the native exchange equipment warning by its Addon row, retaining the correct French/Japanese exchange wording instead of selecting an English-identical purchase warning. Preserve owned cancellation, receipt checks and the uncertain-purchase hold.
- Switch KBB's titlebar action between Start and Stop using current queued/active work. Prioritize status over the left title and retain the original caption font when replacing its glyphs, preventing overlap with the styled status.

2026-11-01 - BMR automatic target selection (unversioned)

- Confirm BMR automatic target selection before enabling combat or movement support for RSR. Restore the previous targeting choice during existing cleanup while preserving later external changes and independent RSR recovery.

2026-10-31 - RSR activation acceptance (unversioned)

- Require the current RSR operating-mode IPC to accept Auto activation instead of treating a submitted chat fallback as success. Preserve duty-stop guards, targeting, BossMod ownership and existing startup/cleanup behavior.
- Report the actual IPC failure in all fifteen languages without claiming that an unused chat fallback also failed.

2026-10-31 - Keybound equipment warning (I711, unversioned)

- Accept signed or unsigned zero for the standard equipment-warning indicator so owned gear warnings can be confirmed or cancelled. Preserve shop ownership, localized prompt, quantity, exact-receipt checks and the saved purchase-review hold.

2026-10-31 - Titlebar spacing (unversioned)

- Hide the styled window-name text when the titlebar needs its space for status and native controls, and restore it when the window is wide enough. Keep Keybound's wallet target and run count in its status without repeating the counters beside the name; preserve native window identities, saved geometry, icons and titlebar actions.

2026-10-29 - 4.2.0.4 shared appearance rollout

- Keep titlebar popup glass at its own window opacity, including collapsed and reopened windows, without applying foreground opacity twice.
- Add saved native/styled UI and movement/resize locks in Settings and titlebar actions, with `/mog style on|off|toggle`, `/mog lock` and `/mog unlock` recovery commands (also `/mogtome`). Preserve account storage, window geometry and the existing opacity/fade path.
- Use the shared Glasswork renderer only for Background surfaces, preserving foreground fills and selected tint. Add Waves, all three Lights effects and Image backgrounds with the native image picker; Glass defaults to 75% Frost/on, other styles off. Colour and Transparency share the session-only screenshot pause, initially off. Ship the three Glasswork assemblies and MIT notice.

2026-10-29 - Keybound cutscene-skip startup (unversioned)

- Enable XA Slave's cutscene skipping through the existing `/xa skipcutscenes on` startup action when an admitted Keybound Brawler session starts, before its entry loop begins. Preserve repeated-round progress, duplicate-Start guards and the existing warning behavior if XA Slave cannot handle the command.

2026-10-29 - Keybound run-count shopping trips (unversioned)

- In run-count mode with the MGC target disabled, pause between rounds at 9,500+ MGC, buy affordable missing rewards, then resume with the same run progress and captured limits. Enabled MGC targets retain their configured target-and-stop behavior.
- Allow shopping to make partial progress without funding the whole remaining list. Keep unaffordable targets for later, temporary trips in the Square, final ending preferences, manual Stop and purchase-receipt protections.

2026-10-29 - Keybound party return and stage speeds (unversioned)

- Keep returned leaders and members active for up to 20 minutes while party members leave the arena. Start the allowance once and refresh ordinary staging time when readiness returns. Preserve matching queue/pop progress, manual Stop and run/wallet limits.
- Recognize the existing localized member-changing-areas registration error and rearm only the rejected owned submission after a short readiness wait within the same bounded allowance.
- Replace Winner/Thrower with separate WPM controls for stages 1–2 and stage 3, selected from the current native director's published phase-image index. Carry saved effective speeds into both controls, including fractional legacy Thrower values; preserve party roles and input/mechanic safeguards.
- Double attempted character cadence without changing displayed speed values or fixed reaction/submission waits. Native acknowledgement and frame timing still govern actual throughput. Native party/stage/throughput acceptance remains pending; no version bump or deployment is included.

2026-10-28 - 4.2.0.1 Keybound late party return

- Wait for every visible party member to leave the previous KBB arena before the leader approaches/submits registration, following the existing main duty queue's member-territory check. A late member no longer causes an early registration request that leaves the loop waiting on its consumed submission.
- Treat a logged-in client with no local player as still transitioning, even when the area's loading flags have already cleared. Use the next native KBB duty-start event to clear the previous results/typing state when a returning client passes through loading without a stable lobby update. Preserve run counts, configured limits, manual stops and foreign-duty rejection. Log controller stop reasons and normal limit completion so future stops are distinguishable. Compiled marker kbb-focus-20261028-08 awaits native verification.

2026-10-28 - Keybound party admission and titlebar follow-up (unversioned)

- Keep party members active while the leader queues. Members wait for a verified KBB pop without treating their empty or stale local registration list as another duty. Wait for populated duty-pop identity and button readiness before accepting or rejecting a pop; retain foreign-pop and foreign-territory rejection. Add a bounded event-loop stop reason for failures.
- Add Start and Stop after next to the Keybound titlebar. Stop after next finishes and exits the current arena round, then stops without starting another round or shopping; outside the arena it stops immediately. Show current/goal MGC and completed runs for the current Start session. Preserve version 4.1.1.0; compiled marker kbb-focus-20261028-07 awaits native party verification.

2026-10-28 - Keybound focus and inactivity follow-up (unversioned)

- Restore the input component's active state after native focus selection, matching the upstream focus path. Use the observed text-input routing to admit typing; remove the tentative generic component flag requirement while retaining enabled, visibility, chat ownership and Letterlock checks.
- Refresh event activity every owned arena update, including focus/cast/wave waits. Use the HUD's published shown/director fields and exact input-addon identity. Match XeldarAlz 1.5.1.0's complete reset: clear both native idle/key-hold floats and all named general input/AFK/controller/mouse timers without the extra cached-territory veto; preserve histories, limits, status and unknown fields.
- Include both Dynamic Sensory Jammer actions in the localized Letterlock guard. Add bounded native-input/activity diagnostics, two pre-reset timer samples per attempt, a first-submission echo marker and compiled marker kbb-focus-20261028-03.
- Replace duty-pop callback numbers 8/9 with the typed native Commence/Withdraw buttons and their registered events. Wait for the Commence button to become ready before consuming its single dispatch; retain matching-queue and visible/enabled-button admission.
- Follow VERMAXION's existing native interaction helper by disabling the optional client line-of-sight check, fixing repeated "cannot see target" registrar requests after navigation. Describe dispatch as an interaction request rather than confirmed success. This follow-up is held for the next build (marker kbb-focus-20261028-04) while FTP1 tests marker 03.
- Regress input admission, continuous owned-arena activity, general timer resets and duty-pop readiness/dispatch in the existing Keybound tests. Initial FTP1 typing failed; FTP2 required manual Commence and was expelled despite reported working typing. FTP1 subsequently completed one round without inactivity expulsion. Further native acceptance remains pending; preserve the current release version 4.1.0.0.
- FTP1 marker-03 completed a roughly ten-minute round without inactivity expulsion, but automatic defeat-results exit and a gender-restricted gear purchase confirmation failed. Follow Xeldar's KTGResult button 48/addon-event path after a settling pause, removing the unverified result label/value-count requirements. Count admitted arena rounds from actual completion/results even when the input reader was unavailable, preserving one- and two-run limits.
- Handle the owned purchase's optional Proceed acknowledgement before consuming final confirmation; observe the checked state and enabled OK button on a later update, then confirm once. Preserve exact inventory/MGC receipts and the existing uncertain-purchase hold. Include the line-of-sight correction in next marker kbb-focus-20261028-05.
- Correct marker 05's rejected standard 13-value equipment warning. Match the client's localized warning, blocked shop, selected item row and single-transaction quantity; set the native Proceed checkbox before notifying the addon. Acknowledge warning OK separately from final purchase confirmation so either an immediate receipt or a following confirmation can finish the purchase. Reuse the same ownership checks for cancellation. Marker kbb-focus-20261028-06 preserves version 4.1.0.0; native shopping and results-exit acceptance remain pending.

2026-10-28 - 4.0.0.10 upstream KBB mechanics

- Review XeldarAlz AutoKeyboundBrawler 1.4.2.0 (74857808beec411100fd5f1f7a410e231ff8c46d) and 1.4.3.0 (54e186d50e9ceb47386ae57f19eb8e2809e2190c). Adapt timed Letterlock holds past vanished cast bars, barrier phrase/spot memory, per-component cast/gauge reading with one enemy per cast, and 1.5-second stale-word exclusion. Add named controller/mouse idle timer resets inside the existing matched KBB activity guard; preserve histories and undocumented fields.
- Add guarded, owned wake-key recovery for direct-chat/controller entry, preserving release through Stop and foreground changes. Require a ready field, visible words, no other text-input owner and no Letterlock hold; system key-down only targets a foreground game. Retain configurable Winner/half-speed Thrower pace and reading pauses.
- Use Japanese hiragana word-sheet readings, omit only optional punctuation, and recall concealed phrases only under the noise overlay. Invalidate readings across client-language changes; retain the complete original typed target when displayed text is trimmed.
- Preserve full event automation, registration callback, member waiting-in-place and scoped native AFK heartbeat. Update attribution and gameplay regressions; bump 4.0.0.9 to 4.0.0.10. Native focus, mechanics and party gameplay still require loaded-client validation.

2026-10-28 - 4.0.0.9 Keybound members wait in place

- Correct premade Member mode: wait in the current territory for the leader's matching KBB queue pop, then accept, play, leave Results and wait for the next queue. Members no longer travel to Keybound Square or submit registration; only Leader/Solo takes the registrar route.
- Restrict the direct registration callback to an actual solo player or party leader. Show the existing translated waiting-in-place help for Member mode. Keep limits, party-role admission, Stop and foreign-queue protections.
- Add member entry from outside the Square, return/repeat/limit and registration rejection coverage. Preserve the registration callback fix from 4.0.0.8 and bump all version/repository fields exactly one revision to 4.0.0.9. Live premade entry still needs an in-game test.

2026-10-28 - 4.0.0.8 Keybound registration callback

- Fix the reported Unexpected game UI stop at the KBB registration panel. Use the observed KTGEnterDialogue callback with update enabled and one Int 0 instead of looking for a button event.
- Accept the dedicated ready registration panel in Keybound Square even when it was opened before Start or the NPC target was cleared. Wait through dialog setup; retain actual party-role admission and consume registration before dispatch so it cannot repeat.
- Add callback payload/context, pre-opened/unready dialog and rejected-dispatch regressions. Keep Winner/Thrower speed, party roles, focus recovery, results and AFK handling unchanged. Bump all plugin/repository metadata exactly one revision, 4.0.0.7 to 4.0.0.8. Native queue entry still needs an in-game retest.

2026-10-28 - 4.0.0.7 Keybound input activation recovery

- Recover text entry after stun/level transitions by restoring addon/component focus and dispatching the KBB input's own registered mouse handler when selection alone does not activate it. Keep controller cursor focus off and wait for active native routing before typing.
- Recheck other text-input ownership at dispatch, respect disabled/hidden inputs, and suspend recovery during Letterlock. Log a bounded warning if visible phrases still cannot regain entry.
- Clarify that `/kbb` opens settings; Start or `/kbb start` starts the complete automatic loop. Keep configurable Winner speed and half-speed Thrower behavior.
- Add native mouse-dispatch and stun/chat/Letterlock recovery regressions. Live recovery still requires an in-game test. Bump all plugin/repository metadata from 4.0.0.6 to 4.0.0.7.

2026-10-28 - 4.0.0.6 complete Keybound event loop

- Add automatic travel to Keybound Square, identified-registrar registration, matching KBB entry acceptance, validated Results exit and repeat registration. Stop at either configured limit and hand off to the MGC shop after return. Cancel only owned queues/movement on Stop; never abandon active gameplay.
- Add saved Winner/Thrower and Party leader/Member choices. Thrower uses exactly half the configured Winner WPM; members accept matching premade participation/entry and never initiate/cancel the group queue.
- Incorporate XeldarAlz v1.2 combat reading and priorities: actual barrier-band phrases, interrupt counters, localized Cursed Gaze hold, smart shortest-word selection on crowded screens and demotion after three repeats without progress. Preserve configurable 80 WPM pacing and chat focus protection.
- Reset the dedicated KBB 60-second input-agent idle counter and native activity timers only for a matching owned arena/input-agent/HUD/addon session. Pulse on sent input and every 30 seconds, without extra keystrokes during Letterlock. Treat game-edited input as acknowledgement without replaying keys. Add translated automatic-loop states and update attribution.
- Pair with ADS 2.0.0.10, whose activity policy excludes the KBB arena and Square before duty/menu automation.
- Review and test registration/entry/result/repeat/limit/Stop/foreign-queue cases and combat decisions. Native loop and activity/purchase effects still require live-client validation. Bump 4.0.0.5 to 4.0.0.6.

2026-10-28 - 4.0.0.5 Keybound native auto typing

- Enable Start/Stop and `/kbb start` with the reference project's KTGInput/KTGEWord reader, native input permission and focus checks, exact text echo, word selection, owned key release and visible failure status. Retain client-language phrases independently of UI language.
- Integrate framework-thread cancellation, account/character/language ownership, other activity guards, confirmed-duty run limits, wallet targets and shop-on-finish after manual return. Queueing, entry acceptance and result dismissal remain manual because the reference has no verified callbacks for them.
- Add saved account typing speed, default 80 WPM, configurable from 10–300 WPM with ±20% character timing variation and phrase/submit pauses.
- Preserve shop targets and existing defaults. Bump version metadata and repository links from 4.0.0.4 to 4.0.0.5. Credit XeldarAlz and retain the adapted source license.
- Validate native-adapter compilation and automated controller tests. Live game input, completion delivery and the purchase/travel route remain unverified.

2026-10-26 - 4.0.0.4 shared appearance materials

- Add Glassmorphism, Spatial and Cyberpunk alongside Auto, Picker and LCARS, with distinct window, panel and control materials.
- Add independent palettes, per-colour and palette resets, four LCARS colour roles, and Glass animation/speed/wave-colour controls. Preserve the original automatic gold palette and font definitions.
- Apply materials across existing owners and popups while retaining native controls, account saving, privacy, activity and automation behavior; translate the new controls in all fifteen catalogs.
- Pin the release workflow to the published compatible AethertekUI revision.

2026-10-23 - LCARS appearance (unreleased)

- Add LCARS after Auto and Picker, with segmented window rails, inset framed panels and outlined native actions across Main, Settings, Stats, Shop, activity and warning windows. Retain Advanced before Window appearance and the existing compact boolean.
- Add default-muted UI tones shared by Window appearance and the native titlebar speaker. Preserve Picker RGB, active-account ownership and all existing activity, shop and privacy settings; translate new controls in fifteen catalogs.
- Pin the consumer workflow to the published AethertekUI baseline. Keep the current plugin version unchanged.

2026-10-22 - VBM preset-catalog compatibility (I507)

- Read the live preset database from the published TickService field or the newer registered RotationDatabase service. Select the demonstrated provider layout and validate the returned native type without constructing a service or reading generated constructor fields.
- Preserve BMR catalog behavior and existing IPC. All 141 focused duty-recovery tests passed with the complete Release/x64 plugin build, including both VBM catalog layouts; loaded-client acceptance remains unverified. No version or deployment change.

2026-10-22 - Keybound reward-collection defaults

- Default new Keybound configurations to one of each of the 19 non-coffer rewards, no run limit, a 5,470 MGC wallet target, and shopping when farming finishes. Keep the coffer at zero and the ending destination unchanged.
- Preserve saved targets, including an empty list or a manually selected coffer, and saved run/wallet/shopping choices. These defaults do not enable the pending event solver or start automation.

2026-10-22 - Approved Keybound shop layout and independent shopping

- Implement the approved compact layout: short activity navigation/actions, inline limits and finish settings, a full-height shop table, game item icons, category/search filters and responsive totals. Keep all 20 native offers and prices available for preparation before the festival opens.
- Select Missing includes all 19 other rewards and excludes the repeatable Keybound Coffer. Preserve larger targets and manually selected coffer quantities; skip owned rewards and unknown ownership.
- Add independent MGC shopping, Stop/Refresh and selected ending inn travel. Require exact trader/shop/currency/item/cost matching, current eligibility, inventory capacity, account/session ownership and exact purchase receipts. Persist uncertain-purchase review holds before dispatch and retain them across cancellation/reload. Preserve MGF validation as the existing default.
- Add original typing-impact and obstacle-course icons for Keybound and Blunderville, including native titlebars and Main navigation. These symbols use no game characters, assets or likenesses.
- Save the account's run/wallet limits, wanted quantities, Hide Owned, shop-on-finish and ending destination separately. Translate the controls in all 15 languages and retain existing Blunderville editor IDs and behavior.
- Retain `/keybound` and `/kbb` plus Main/Blunderville navigation; add explicit buy, refresh and stop actions. The event solver and automatic round entry/farming remain unavailable. Native shopping/travel and the rendered host UI still require live verification; preparing settings or opening a window starts nothing.

2026-10-21 - Keybound Brawler preparation (I622)

- Add a Keybound Brawler window from Main and `/mog keybound` or `/mogtome keybound`, using existing account appearance, language and window lifecycle. Opening it starts nothing; no extra settings are saved.
- Add explicit Start/Stop presentation and translated status in every supported language. Gameplay remains unavailable/TBD: native territory metadata and populated TurnBreak sheets do not establish the event surface, supported input, accepted action or round-end contract. Commands also reject Start; no keys, callbacks, travel, ownership or completion are produced.
- Keep basic play pending one identified manually entered round with verified input, progress acknowledgement, round-end transition and cancellation checks. No live game or score/reward verification is claimed.
- Reconcile the October 28 availability and current game-help contract: type a displayed word then Enter, withhold keys during Letterlock, and never use Escape for Stop because it abandons the game. Candidate addon/number-array identifiers and help labels remain distinct from unverified native buffer, progress and result mappings; gameplay stays disabled.

2026-10-20 - Prepare Astronomy II shop support

- Add the verified Company Hat, Company Tabard and Qiqirn Earring rewards to Select Missing; exclude the four additional dungeon coats while retaining Astronomy I classifications and saved targets.
- Recognize Astronomy II as the farming-target currency when the active newest exchange offers both Astronomy I and II. Keep both currencies' offers and every Uolon Horn cost; retain the existing festival checks and single-currency behavior.
- Resolve grid prices, eligibility, totals and Select Missing from the selected currency so rewards shared by Astronomy I and II stay usable. Keep ambiguous offers within one currency unavailable and preserve unrelated saved targets.
- Record the 30 Astronomy II offers and their game-sheet prices in docs/astronomy-ii-shop.md. The runtime catalog continues to come from current game sheets; this preparation does not activate the event or establish its start date.

2026-10-20 - Independent UI colours

- Add Auto (default) and Picker in Colour and Settings, with independent Background, Controls and Text choices. Preserve the existing automatic palette, saved manual choices, native controls and unrelated settings. Translate the editor in every supported language.
- Save through the current account owner and discard unfinished drafts when switching account configurations.

2026-10-18 - AutoDuty readiness failure details (F584)

- Show the actual AutoDuty readiness failure at startup: missing/unloaded plugin, unreadable loaded instance, incompatible configuration interface, ongoing initialization or an exception. Do not describe a missing/non-boolean initialization member as ordinary loading.
- Retain the existing 20-second wait, cancellation/current-request checks and requirement to prove readiness before preparing or starting the selected path. The inspected AutoDuty source still uses ConfigurationMain.Instance.Initialized; no gameplay reproduction or AutoDuty integration test is claimed.

2026-10-14 - Optional XA Database for ordinary farming (I567)

- Allow ordinary MOGTOME farming without XA Database and show a translated warning at Start. Preserve XA Slave requirements, shared button/command/DAD admission, available native tomestone counts, shop validation and independent Blunderville requirements. Setup readiness no longer treats XA Database as mandatory for ordinary farming.

2026-10-14 - Stop rejected duty registrations (I553)

- Stop ordinary farming when its pending registration is rejected by the game's maximum-duty limit or active penalty. Show the full game-language reason and require manual Start instead of repeating registration. Preserve both in-duty backends, unrelated chat, active duties and Blunderville participation.

2026-10-13 - Owned tomestone totals and farming target (I547/I548)

- Show the two latest spendable currencies from the current Moogle exchange sheets, with their real item icons and carried/recorded-storage breakdowns. Extend native titlebar balances and keep Blunderville MGF confined to its own window. Refresh display quantities on the existing service cadence.
- Add a default-off account target for total current-event tomestones owned, including recorded storage. Check before farming registration and after confirmed return; an enabled target with a zero run limit farms toward that target alone. Preserve active duties, manual Stop and the configured completion command; ordinary farming does not start shopping. Unreadable target quantities stop visibly outside the duty.

2026-10-13 - Recorded run history and daily counter (I545/I546)

- Show all currently loaded recorded runs in Recent Runs, newest first, with 50 rows per page. Keep existing retention, account/debug filtering and captured row details; recorded history remains visible while future detailed recording is off. Label daily Praetorium progress separately from recorded history.
- Apply a missed 07:00 UTC reset after restart using the existing account reset timestamp. Preserve a legacy counter with no timestamp once, then track future reset boundaries. Keep completion/exit guards and manual counter controls.

2026-10-13 - Wait for Blunderville NPC loading (I551)

- Wait within the existing interaction deadline when a required NPC has not loaded yet, instead of stopping on the first missing object-table entry. Preserve return counting, Stop, interaction ownership and purchase checks.

2026-10-11 - Culture-safe external settings and history (I538)

- Read the existing ISO run-history timestamps with invariant culture and preserve their UTC kind when loading SQLite records. Keep existing account history and provider-specific BMR number formats.
- Format fractional healing settings for RSR's current-culture parser while retaining the same thresholds, settings and dispatch order.

2026-10-11 - Titlebar status

- Show current farming/shopping state, observed currency balances and progress in native titlebars, including settings. Add separate saved Appearance switches for status visibility and detailed wording, both enabled by default, and retain full details on hover.
- Keep Blunderville's session run count visible when farming toward an MGF target without a run limit.
- Use the packaged plugin icon in settings and auxiliary titlebars while preserving window identities and existing title actions.

2026-10-11 - Blunderville settled return

- Continue farming after an entered run returns to a settled area with the duty condition cleared. Count each return once even when the spectator/exit dialogs were missed, then check the current wallet and run limits.

2026-10-11 - Shop requirements and storage reminder

- Require loaded XA Database and XA Slave before farming or buying, using the same current loaded-plugin checks in setup, normal startup and both shops. Keep shopping-list editing available in duties and when dependencies are missing.
- Add a friendly storage-recording reminder to both shops, with an account-saved Hide notice control and a small information button to show it again. Include normal and premium saddlebags alongside retainers, armoire and glamour dresser.

2026-10-11 - Appearance shortcuts and configuration tabs

- Move Language, Compact, Transparency and Colour shortcuts to native window titlebars, retaining existing appearance preferences, account saves and Settings controls.
- Allow a wider configuration window so every tab label can fit. Keep tabs directly selectable without left/right arrow navigation and reserve title text space for the native titlebar controls.

2026-10-11 - Select missing Blunderville kits and gear

- Include every equippable reward offered by the MGF trader in Select Missing, including Gentlebean garments and crowns. Preserve the Moogle shop's existing equipment-source restrictions and saved quantities.
- Include framer's kits as collectibles and read their dedicated game unlock state. Registered kits and copies in the included inventory/storage count as owned.

2026-10-11 - Count all owned storage in shop targets

- Include inventory, equipped gear, Armoury Chest, both normal and premium saddlebag sides, retainers, armoire and glamour dresser in both shop counts and purchase deficits. Replace recorded readable-container counts with live counts so copies are not counted twice; retain recorded inaccessible storage.
- Verify gear acquisitions in the Armoury Chest so automatic gear storage no longer stops the list before subsequent purchases. Keep spendable tomestones and purchase capacity based on ordinary bags, with exact live acquisition/currency verification and uncertain-purchase holds preserved.

2026-10-11 - Use recorded storage for missing-item selection

- Treat items without a native or recorded current-character copy as missing in both shops, including unrecorded storage. Keep recorded copies owned regardless of snapshot age; users refresh XADB after opening storage. Preserve target quantities, acquisition/offer restrictions and manual purchase controls.
- Identify the selected item, required currency amount and held amount when a purchase stops for insufficient funds. Include exact item/currency IDs and all balances in the existing shop diagnostic.
- Accept the game's omitted quantity display for a verified single-item exchange. Continue checking the live reward, selected row, each currency and its exact amount before confirmation.

2026-10-10 - Configure shopping lists during duties

- Keep both shop lists editable during duties and farming, including desired quantities, Hide Owned, CLEAR and Select Missing. Buy remains disabled during duties and conflicting automation; an active purchase still protects its own settings.
- An unvisited armoire does not disable Select Missing. Preserve native collectible registration evidence and skip unknown equipment/storage absence.

2026-10-10 - Recheck duty selection after queue interruptions

- Read the current checked regular-duty entry before deciding whether to re-select Praetorium or Decumana. An earlier queue confirmation no longer skips re-selection after Stop/Start or the repair recovery wait clears a checkbox. Preserve the final registration guards and cancellation behavior.

2026-10-10 - Verified current shop gear sources

- Classify the current event's five shop/event garments for Select Missing and exclude its three dungeon coats using verified acquisition records. Preserve native PvP-source detection, larger targets and strict equipment-absence checks. Future gear without verified sources remains skipped; selection does not buy or travel.

2026-10-10 - Fix unregistered collectible selection

- Fix Select Missing adding nothing when the game confirms an unregistered collectible but XADB cannot certify complete storage absence. Both shops now use the native registration result for manual collectible selection; known inventory/storage copies still take precedence. Unavailable native registration and unproven equipment absence remain skipped. Selection does not buy or travel.

2026-10-10 - Manual missing-item selection (I518/I519)

- Add Select Missing to both shop lists. Preserve larger desired quantities and unrelated entries; selection never starts buying or travel. Show skipped unknown ownership, source and eligibility counts.
- Identify PvP equipment from literal Wolf Mark/Trophy Crystal game-sheet offers. Exclude equipment whose acquisition source cannot be verified, covering dungeon drops; keep those rows available for manual selection.
- Share explicit Owned/Missing/Unknown decisions with ADS. Supported XADB responses still establish positive ownership only; no empty or partial response authorizes automatic missing-item selection.

2026-10-10 - Compact defaults (I521)

- Start in Compact mode and hide the main Compact/Transparency controls once per account. Appearance settings can restore those controls and change density; later loads preserve those choices and unknown saved settings.

2026-10-10 - Shop ownership and unlock filters (I520)

- Add independent Hide Owned controls to both shops, defaulting off. Hide confirmed quest, achievement, duty and event restrictions while keeping unknown eligibility visible.
- Preserve hidden purchase quantities and their outstanding costs. Validate eligibility before travel and purchase submission; unavailable eligibility stops visibly without spending.

2026-10-10 - Shop storage ownership (I519)

- Show owned collectible and equipment indicators from native registration/inventory and valid current-character XADB storage data. Keep carried counts and purchasing deficits separate; incomplete storage remains unknown.

2026-10-10 - Main Team Leader position (I516)

- Move the existing Team Leader checkbox directly beneath the main header, preserving its saved account setting and runtime role update.

2026-10-09 - Tight compact list grids (I503/I509)


- Use adjacent compact rows in both shopping grids while retaining desired counts, costs, ownership indicators and CLEAR.

2026-10-09 - Bounded Blunderville registration recovery (I513)

- Retry a submitted Blunderville registration only after the complete current client-language party-area-change rejection is confirmed through the game's LogMessage evaluator. Retain the original 90-second deadline, recheck leadership and limits before submitting, and preserve Stop and accepted-entry guards. Other rejection messages do not trigger retries.

2026-10-09 - Separate XA Slave log-tools shortcut (I512)

- Add Open XA Slave log tools beside the existing manual support exporter when XA Slave is loaded. The new action opens Utility > XA Mods only; preserve the Copy / ZIP button, its handler and cap warning. No automatic cleanup, provider loading or settings changes.

2026-10-09 - AutoDuty notice and main leader shortcut (I511/I514)

- Show successful AutoDuty disabling as a dismissible status notice, with guidance to the manual Enable/Disable controls in /ads mini. Show the Disable action only while AutoDuty remains loaded; preserve the existing startup policy.
- Add Team Leader to Main's party card using the existing account setting and runtime role handler. Blunderville continues to determine leadership from the actual party.

2026-10-09 - Manual support log export (I506)

- Add Copy / ZIP Dalamud log to Advanced settings. Show the 100 MiB cap warning before export, keep other controls usable, and open the ZIP folder after completion. Sharing and cleanup stay manual.

2026-10-08 - Dedicated Window appearance settings (I505)

- Move colour, language, compact mode and transparency controls into their own settings tab or sidebar page. Retain the existing controls, native IDs, saved preferences and actions; keep normal settings visible without an appearance block above them. Versions and client configuration are unchanged. Local build checks and game visual acceptance are recorded separately in the selected task checkpoint.

2026-10-08 - Shopping list CLEAR and Moogle menu fix

- Add CLEAR to the Moogle and Blunderville lists. Reset only desired quantities for the active account, retain every catalog row and ownership indicator, and disable clearing during queued or active automation.
- Handle the Moogle's native icon-choice menu as well as plain choices, select only the exact current exchange, and cancel through the translated Cancel option. A manual Buy can resume a recognized trader menu; unchanged menus time out without repeated selection or interaction.
- Read displayed menu text from the custom script sheet's text column and wait for menu readiness. Validate fixed-quantity confirmations through their native item, reward quantity and currency amounts instead of requiring a quantity editor.

2026-10-08 - GitHub Actions Backpack dependency

- Publish the shared Backpack icon used by shopping-grid headers before MOGTOME builds. Retain the read-only, non-expiring SSH library checkout.

2026-10-08 - Moogle shopping list (development)

- Add Main's SHOP button and `/mog shop` / `/mogtome shop` for a separate account-scoped Moogle shopping list with a configurable Limsa, Ul'dah or Gridania trader.
- Show the current festival-eligible exchange in the accepted single-row item/cart/backpack/price/total/registration grid, retaining every literal currency cost and bag balance. Buy fills deficits in whole exchange bundles; opening and reload remain passive.
- Validate native offers, funds, capacity and exact acquisition/spending before continuing. Close the trader to consolidate partial tomestone stacks, verify one native move at a time, and retain a review hold on uncertainty. Stop/logout/unload cancel owned actions; ordinary farming, Blunderville and Moogle shopping remain exclusive.
- Live purchase and repeat-Buy receipts are recorded in TODO.md. Stack consolidation and other unexercised cases remain pending separately.

2026-10-08 - GitHub Actions shared-library repair

- Build against published AethertekUI main so current shared APIs are available. Retain repository-specific read-only SSH deploy keys, which do not expire, and disabled credential persistence. Publish library APIs before consumer changes.

2026-10-07 - Packaged image branding and operator guidance (I500/I497/I499)

- Use the existing packaged icon in Main and Blunderville Mini branding/titlebars with aspect-ratio fitting and a stable reserved box. Preserve native titlebar controls, saved geometry, motion and complete-window opacity.
- Refresh concise README guidance for appearance, focus fade, titlebar shortcuts and this plugin's existing setup/automation controls.
- Probe the optional Hindi menu caption once per existing font generation at the original locked font sizes. Keep native indexed option identities while disabling unavailable Hindi with an ASCII caption; retain selected-catalog checks and explicit ASCII failure status with Use English saved through the active profile (I499).

2026-10-07 - Blunderville farming and MGF targets (I501, development)

- Show the complete MGF catalog in one scrollable grid, removing Add item. Use Item/cart/backpack/$/$$/? headers with localized tooltips, editable desired counts and a separate registration column. Zero disables that item without hiding its row; preserve saved targets and missing catalog entries. Add the backpack vector icon to AethertekUI and its existing showcase.
- Show collectible ownership beside shop item names and in the picker using ADS loot's action categories and native registration check: green check for registered or carried items, yellow question mark for an outstanding selected purchase, red X for confirmed missing items, and a neutral question mark when truth is unavailable. Keep each item on one row and leave purchase targets unchanged.
- Size the Blunderville header to its actual content and use the normal text/icon height for Open MOGTOME, removing the reserved vertical gap before the status and controls in both densities.
- Hide reload scenario controls until `/blunderville debug` or `/bv debug` is used, and replace the obsolete farming-unavailable heading in all fifteen catalogs.
- Implement separate account-owned Blunderville farming limits, actual solo/party/cross-world leadership, stationary member entry, idle elimination/spectator exit and independent session cycles. Either enabled run/wallet limit finishes; member wallet completion withdraws and leaves the party.
- Add sheet-derived MGF purchase targets with carried-bag counts, live item/quantity/price validation, funds/capacity checks and inventory-plus-currency verification. Stop on uncertainty, retaining targets and a purchase hold across reloads.
- Ignore empty game-sheet receive slots even when their default quantity is one, so valid MGF trader offers appear in the item/count controls. Preserve rejection of multiple real rewards or extra currencies.
- Retain all NPC identities sharing a Blunderville name and interact with the closest loaded matching NPC, so a later resident row cannot hide the Gold Saucer attendant.
- Replace the stacked catalog with a searchable item picker and selected-item rows showing editable desired/current inventory, MGF prices, outstanding quantities and removal without horizontal table scrolling. Preserve saved targets, including offers missing from the current catalog; new targets start at current inventory plus one.
- Replace the stacked selected-item rows with an AethertekUI grid: one row per item, editable wanted count, on-hand count, per-item MGF and remaining MGF cost. Show the total needed below; satisfied targets cost zero. Widen the panel for the grid and retain original count-editor identities, item targets and removal actions.
- Handle the owned Square entry confirmation using current client-sheet text, cancel it on Stop, and report the attendant's unlock denial instead of repeatedly interacting until timeout.
- Log registration, entry and spectator-exit milestones once per transition through the existing diagnostics, alongside confirmed cycles and purchase results.
- Keep registration submission separate from Commence acceptance, so registering a run does not suppress its later entry prompt.
- Cancel an owned Blunderville queue through the current native queue API after validating its duty identity, and wait for withdrawal before completion shopping or party departure.
- Allow an explicit Start inside Blunderville to resume idle elimination/exit in a new session after Stop or reload, while retaining the guards for shopping and unrelated duties.
- Close the owned MGF trader window on early validation, inventory, funds or capacity failures; record a bounded native-offer diagnostic through existing logging when validation fails.
- Select the requested exchange category through its registered native click and validate sorted visible rows against global native item indexes, including their exact quantities and MGF prices.
- Wait for the owned trader addon and agent to finish opening before validating their populated rows; bound the readiness wait and report insufficient MGF through existing diagnostics.
- Record owned purchase-confirmation mismatches through existing diagnostics before cancelling the dialog and retaining the purchase review hold.
- Clean up a verified purchase's remaining identified confirmation once and wait for the trader to become ready before refreshing targets and submitting another purchase.
- Submit validated purchase, cancellation and party-leave confirmations through their registered native buttons, so the native UI closes along with the accepted action.
- Keep the existing purchase review hold and dialog pause if an owned purchase confirmation cannot be closed, including after receipt verification.
- Re-fetch and close only an identified cancelled purchase popup if it outlives its shop; use the same GameGui addon lookup for Blunderville visibility, validation and callbacks.
- Use Lifestream's existing local inn shortcut for ending travel, including inn entry, and confirm the chosen room before completion. Stop aborts the owned route; no repair action is requested.
- Allow the inn entry transition to finish after Lifestream becomes idle, keeping the existing travel timeout and single submission.
- Wait for vnavmesh readiness before the first NPC movement after travel, avoiding a move submitted while the new map is loading.
- Add Buy, optional shopping after farming, seven separate inn ending destinations with stay-put default, shared `/bv` and `/blunderville` actions, and opt-in once-per-load scenarios. Preserve ordinary farming exclusivity, statistics, existing branding/titlebars, compact mode, account storage and release 2.0.0.2. Localize controls/statuses in all fifteen catalogs.
- Recheck reload cancellation after cleanup, so a Stop or selection callback cannot dispatch an already-consumed action.
- Keep saved reload scenarios on the ordinary Start/Buy paths after removing the temporary R: acceptance overrides.
- Build, regression results, development-copy state and outstanding R: runtime acceptance are recorded in TODO.md. No live-pass claim is made from source or build results.

# Changelog

## Unreleased - Button sizing (I491)

- Use font-aware Toolbar sizing for ordinary buttons and reduce icon-button padding and main/Blunderville action heights to full text/icon content. Preserve fonts, native IDs/actions, weighted full-width slots and small/dense controls.
- Current Debug/x64 compilation passes. Final actual-product native checks pass 9714 assertions across 32 focused scenes and 112 pointer activations, with integer exit 0 in all 2 routes. Coverage uses English/Hindi captions, original exercised font roles, both densities, 100/150 percent scale and enlarged text; game/GPU acceptance remains separate.

## Unreleased - CJK atlas construction

- Request a 4096 x 4096 managed atlas and merge one bundled Noto CJK face per font role for the selected language, including Simplified and Traditional Chinese aliases. Preserve existing font sizes, glyph ranges, Windows and symbol fonts, and font lifecycle.

## Unreleased - Combat settings and titlebar shortcuts

- Populate the manual BossMod preset selector from the selected provider's complete native catalog. Retain literal names and saved selections when the catalog is unavailable or empty; replace a deleted active manual selection only with a valid displayed preset. Manual controls remain available during a run and notify the existing settings lifecycle.
- Capture supported preset, BMR saved AI selector and preferred-distance originals before owned changes. Confirm writes through native readback, retain the original across later settings changes, and conditionally restore owned fields on cleanup while preserving external edits and provider replacement. Apply changed manual settings without restarting duty progression or reopening terminal combat cleanup.
- Read the native AI config through its zero-argument generic accessor and permit startup from a legitimately unset BMR AI selector. Restore null through a catalog-checked non-null clear argument and exact readback. Retain same-provider cleanup failures for explicit recovery, confirm writes after dispatch exceptions, and preserve independent selector/runtime/distance changes and captured-owner boundaries.
- After an explicitly attempted start proves the captured provider was replaced, report the departed cleanup incomplete and leave the replacement untouched; the next explicit start captures its own baseline. Current ownership/lifecycle and ADS-readiness tests pass 155/155 with no failures/skips; unchanged mogtome.bat builds Debug/x64 with zero warnings/errors. Installed-provider and game acceptance remain user-controlled.
- Add Config, Stats, Start, Stop and Stop after next success shortcuts to the native main titlebar. Recheck existing start and cancellation guards on each click, retain all body controls, and reserve translated title and icon width before window motion.

## Unreleased - Community invite

- Update the existing Discord community action to https://discord.gg/ac6gjDvR8R.

## Unreleased - Recent runs readability

- Remove only the Player and Job columns from Recent runs, retaining captured history, Party details and the separate statistics tabs. Show local date/time in the selected UI culture with a separate Duration column, and wrap the complete status/reason in a bounded column without truncating it or widening the whole table.
- Current unchanged-launcher Debug/x64 build passes with zero warnings/errors. Focused English/Russian native checks pass 6,166 assertions across sixteen scenes; root independently reran Russian. Checks retain cultured local dates, durations, complete wrapped statuses through finite scrolling, Party details/fallbacks and unchanged history/configuration. Fifteen current 750-key catalogs pass. Managed-host/game acceptance remains separate.

## Unreleased - GitHub Actions dependency alignment

- Pin the existing AethertekUI Actions checkout to published revision `6c193cf06ac67f954c549cafc2033ac0efdd630a`, which includes the Hindi text host and renderer. This fixes missing-text-API compilation after a consumer is published before its library; local workflow validation and hosted build results are separate.

## Unreleased - Hindi interface

- Append Hindi to the existing language choices and translate all 744 authored interface and status messages. Retain saved language ordinals, account storage, native controls, command tokens and game actions.
- Shape Hindi through the consumer-owned Windows text host across windows, fields, tabs, tables, tooltips and titles. Keep existing font roles, files, symbols and CJK merges. Game-owned chat, toast and command-help text uses English when Hindi is selected.
- Retain native Combo option identities by hashing the original integer indices; the managed pointer-ID overload has a different hash on x64.
- Debug/x64 source compilation passes with no warnings or errors against the frozen AethertekUI core and adapter. Hindi catalog and native appearance/save checks pass, including the nine original Combo option IDs. Offline Main/Blunderville, Settings, Statistics and warning checks retain complete text ink, all eight font roles, native actions and save/callback behavior in both densities and 100%/150% scales. The retained auxiliary matrix covers 324 cases plus 80 Main state/detail cases. Managed-host, game, GPU and IME acceptance remain separate.

## Unreleased - Window appearance and transparency

- Add the Window appearance settings section with retained colour, compact and language controls, independent main-window visibility preferences, and a main transparency switch. Save opacity/fade preferences through the existing configuration: 100% normal, automatic 50% after ten unfocused seconds by default; clamp opacity to 10 to 100% and delay to nonnegative values. Apply opacity once after native End and motion restoration for each window tree, including chrome, owned content and images. Build/configuration checks and game acceptance remain separate.


## 2026-10-05 - Rounded window chrome and native minimize (source adoption)

- Adopt per-window rounded chrome and animated native minimize/restore through the native lifecycle, including font status. Retain ActionWarning and WarningText's NoCollapse while rounding their chrome; preserve control identities, layout, saved geometry and actions.
- Compilation, native interaction and game acceptance for this source adoption remain pending verification.

## 2026-10-04 - Retained window sizing

- Keep complete Settings tab captions scrollable and numeric fields readable without changing native identities or editing behavior. Place the translated unsynced explanation beneath its original checkbox.
- Reflow statistics navigation and size job/player cards from their actual content. Keep history columns readable through native horizontal scrolling, including full translated headings and status details.
- Scale warning actions and choose the initial warning-text size through the native window lifecycle, retaining explicit-choice, close, callback and acknowledgement-save behavior.

## 2026-10-04 - Header artwork and typography

- Draw the approved moogle header artwork with native meshes, retaining the original embedded icon and Blunderville navigation control identity.
- Use separate regular serif and compact bold sans-serif brand fonts to follow each approved reference. Preserve the six original text-role identities, faces, heights and glyph merges.
- Keep the translated header subtitle on one line and reserve space below adjacent controls when needed. Paint the clean HELP caption while retaining its original native action and callback.

## 2026-10-03 - Readable text and single-line controls

- Fit full translated action labels and icons on one line, moving whole controls to another row when needed. Keep party names, roles, status labels and duty field labels on one line; stack complete fields when they exceed the row.
- Match managed font atlas line heights to the approved text proportions in both densities, and scope paragraph wrapping to explicit text. Show the current assembly version in the main title while retaining its native window ID.

## 2026-10-03 - Final UI review

- Validate the captured managed-font generation so an atlas rebuild during glyph inspection remains pending for the next frame.
- Route the retained `make.bat` alias through the pinned direct-plugin launcher, preserving build arguments and exit status.


## 2026-10-02 - Build and release repair

- Pin GitHub builds to SDK 10.0.201 and pass the downloaded Dalamud library path. Restore and build plugin projects with matching configuration, platform and runtime; stop on restore failure.
- Keep build tokens read-only and release writes in a separate job. Use packaged manifest versions for untagged releases.
- Local launchers build the plugin directly in the pinned environment and return its exit status.

All notable changes to MOGTOME will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [Unreleased]

### UI adoption
- Adopted the approved regular and compact AethertekUI designs for Main and Blunderville, with real engine status, adaptive action rows, duty and observed-party cards, and retained diagnostic actions. Blunderville farming and purchase automation remain disabled; Settings, Statistics, and warning layouts are retained.
- Added account-owned whole-theme colour selection and shared compact mode through the existing account save path. Appearance selectors are mirrored in Settings, and existing language enum values, native control/window IDs, account data, and version 1.2.0.1 remain intact.
- Extended interface resources to fourteen languages by appending Vietnamese, Brazilian Portuguese, Indonesian, Polish and Turkish after the original nine saved enum values. Include 736 complete phrases and satellite resources per language, retain account-owned save paths and native control IDs, and size the selected language name for its measured text. Typed runtime details remain localizable; raw values and client-language game recognition stay independent. Unsupported game-sheet UI languages retain English game names.
- Added managed Segoe/symbol/host Noto CJK fonts with atlas readiness and required-glyph checks, and included AethertekUI.dll plus all satellite resources in plugin artifacts. The Release build and 230 focused localization tests pass; game visual acceptance remains outstanding, and no live client was used.

### Added
- Added the pink Blunderville Failer preview via `/blunderville`, `/bv`, and main-window navigation, with a moogle button back to MOGTOME. Farming Start/Stop and Configure purchases remain disabled, with unavailable-preview labels in all four languages. No farming, ADS purchases, or saved settings are added; runtime appearance remains unverified.
- Added seven localized ADS NPC repair + inn room destinations: Ul’dah, Gridania, Limsa Lominsa, Ishgard, Crystarium, Old Sharlayan, and Tuliyollal. Existing selections, the default, configuration version/migration, thresholds, and AutoDuty behavior are unchanged. Destination handoffs use ADS.StartRepair and wait for its terminal room-entry result; unsupported or rejected requests fail without substituting a destination.
- Added the saved, per-account **Obstacle maps on** switch in Advanced, defaulting to off, with English, French, German, and Japanese labels and tooltips. Accepted startup sends the selected state to BossMod Reborn on the framework thread after readiness/reload and rotation setup, regardless of combat provider. VBM is unaffected; Stop does not restore the setting.
- Added a per-account return-to-entrance delay in the Duty settings tab, translated into all four interface languages. Defaults to 60 seconds for new and existing profiles, with a one-second minimum, for both ADS and AutoDuty.
- Added English, French, German, and Japanese interface resources and a main-window language selector saved per account profile. Profiles without a selection initialize from the game client language; the interface choice remains independent of game-text recognition and can change during automation.
- Added regression coverage for all 16 client/interface language combinations, profile persistence and switching, resource keys and formatting, localized prompts and queue errors, inn identity, and native combat action selection. Live duty/backend and visual smoke tests remain outstanding. Version remains 0.3.1.0.

### Changed
- Build only the plugin project in GitHub Actions so test and regression projects do not block production artifacts.

- Made the per-account party-size restriction configurable from 1–4 members with a slider beside the existing checkbox, defaulting to 4 and preserving its saved enabled/disabled state. A logged-in solo player counts as one; same-world/synced-mode boundaries and all other queue guards, including forced queues, remain in place. Updated settings, waiting status, and diagnostics, with consistent English, French, German, and Japanese interface resources.
- Replaced the ADS self-repair checkbox with NPC, Self, and NPC repair + inn room choices. New profiles default to inn return; configuration version 2 migrates legacy NPC profiles to inn return once while retaining Self, repair thresholds, disabled repair, AutoDuty, and unrelated settings. Later selections persist across reloads. Inn repair waits for ADS utility completion before retries or duty queues resume.
- Every accepted Start, including DAD starts, disables loaded QSTCompanion through the existing plugin-disable flow and sends `/healbot off` when HealBot (Coppelia) is loaded. Stop leaves both off.
- Replaced English boss/action matching with numeric NPC and action IDs, including GeneralAction 3 for Limit Break. Innkeepers use event-NPC base and spawned-object IDs; inn territories use their intended-use classification.
- Match evaluated Addon and LogMessage text in the client language, refusing unknown or unresolved prompts and vote-abandon confirmation. Preserve immediate raises/sealed-area movement, the configured return delay, queue recovery gates, and party-requirements advice.
- Translate windows, wizard, warnings, statuses, and ordinary chat/toast messages. Resolve displayed game names and item searches in the interface language, preserve English IPC/diagnostics, use stable control/window IDs, and include translation assemblies in the existing artifact-copy flow.

### Fixed
- Send `/bmrai forbidactions off` immediately before enabling BMR AI, including BMR movement alongside RSR, so the selected preset can move into attack range while preserving availability checks, stop guards, passive presets, and dodge clearance.
- Apply DDUCK's 1.5-yalm dodge clearance through Medium cushioning in all six packaged presets and before BMR activation, including BMR movement alongside RSR.
- Bypass the return-to-entrance delay after a confirmed full-party wipe for ADS and AutoDuty, retaining the wipe until the local death ends. Visible Return prompts are accepted on the next normal dialog update; minimized prompts reopen and are checked on the following update. Individual deaths keep the configured delay.
- Accepted manual and DAD starts restore the approved current-job RSR healing settings after startup cleanup and checks, before rotation activation, replacing customized thresholds. IPC failures are logged without blocking Start.
- Correct the one-based Duty Finder selection callback so Praetorium and Decumana selection and deselection target the duty found by ID.
- Select Praetorium and Decumana by duty ID in the current Duty Finder list so reversing its sort order no longer breaks ADS queue selection.
- Removed the outdated pre-1.0 version claim from the warning-window heading in all four interface languages.
- Recover the full selected combat setup after death, raises, and entrance respawns using continuous readiness and the existing retry delay, while preserving confirmed ADS/AutoDuty ownership and run counters.
- Treat timed-out and incomplete duty exits as aborted attempts, keep Mogtome running through party departure and requeue, and count success only after a matching verified completion and confirmed exit. Stop-after-next survives failures; the daily limit and its Quit Command apply only to successful Praetorium clears.
- Cancel queued starts and obsolete startup, repair, queue, and leave callbacks on Stop or session changes. Cleanup continues after individual failures, leave confirmation requires the actual leave-duty prompt, and duty registration rejects additional or mismatched selections.
- Keep uncertain duty identity and logout pending, preserve an in-memory stop reason in status/chat, and label the Praetorium daily limit explicitly.
- Ported FrenRider's continuous duty readiness, live ADS ownership validation, and confirmed-exit handling. ADS and AutoDuty startup now remain pending through loading or combat activation failures and recover without resetting the run or restarting a confirmed backend. Stop, completion, and the experimental opener take precedence over pending startup.
- Fixed AutoDuty path-selection readback throwing an invalid cast for generic dictionaries, preserving selected-path All and other-path None verification.
- Count the configured return delay (60 seconds by default) from detection of an eligible death in an active duty, including time while the prompt is minimized. After the delay, reopen the minimized revive notification and check the restored prompt on the next update before accepting a recognized Return prompt, preserving immediate raises, sealed-area moves, and existing completed-duty leave checks. Combat cleanup failures after duty exit now warn in Echo chat, toast, and log, then continue run recording and requeue handling.
- BST (43) uses the melee role mapping for automatic active and passive BossMod presets. Manual BMR/VBM preset overrides remain in control.
- Restored RSR with automatic passive BossMod support and active role presets for BMR/VBM, preserving manual BMR/VBM preset selection. All six packaged presets are installed after BossMod conflict cleanup, and the selected preset is applied before AI activation in each duty.
- When both BossMod variants are loaded, startup disables VBM and sequentially reloads BMR through native temporary commands, waiting for each completed transition to restore shared IPC. VBM selection changes to BMR and is saved; RSR selection is retained. Cleanup or readiness failure stops startup with a clear reason.
- Combat activation and backend helpers now propagate failures, track enabled components for completion/Stop cleanup, and preserve activation across a later DutyStarted event for the same duty.
- AutoDuty path preparation now requires verified configuration modes, territory/content selection, a valid loaded path index, and a saved job assignment with matching readback. Preparation failure prevents startup from reporting the backend ready; empty runtime path/actions remain valid outside the duty.

### Added
- Added Combat rotation beside the main-window backend setting and above the configuration tabs, sharing the selector and preset controls with the setup wizard. Combat editing is disabled while running, and RSR dependency readiness includes BMR or VBM passive support.
- Added an ADS-only, opt-in experimental Praetorium first-room opener. It maps PLD/WAR/DRK/GNB AoE and invulnerability actions, retries Magitek Terminal `2012811` until local descent, and falls back to ADS within ten seconds on any experimental failure.
- Added a per-account advisory Setup Wizard with ADS as the primary backend, AutoDuty as an alternative, README-aligned required checks, optional settings guidance, completion-version persistence, and a rerun entry point.

### Changed
- Made dependency labels consistent with the ADS-primary workflow: YesAlready is required; Lifestream and TextAdvance are optional.
- Added the Advanced `Experimental first room skip` setting, defaulting to off and inactive outside ADS/Praetorium.

### Fixed
- Refresh all six packaged BossMod presets for BossMod-backed rotations after conflict cleanup at engine startup, including manual-preset selection. Wrath retains its existing combat behavior.
- Excluded unsynced testing/debug runs from summary and detailed statistics unless `Show debug runs` is enabled
- Recomputed JSON summary stats from the same filtered run set used by the stats UI to prevent hidden runs from leaking back in
- Repaired party-size persistence so grouped runs keep their stored party count even after leaving duty
- Rebound duty tracking and run history to the active account configuration after login, fixing duty counters being incremented on a temporary pre-login config.
- Reloaded run history after account selection instead of only during pre-login database migration, so persisted SQLite records hydrate the current session.
- Persisted duty counters and recalculated JSON stats immediately when runs are counted/recorded to reduce data loss if the client exits around duty completion.
- Persisted real per-run death counts from duty polling, split into self, others, and all totals for successful and aborted SQLite run records.

### Changed
- Added SQLite backfill for missing `IsDebugRun` metadata and missing party sizes on existing run records
- Revalidated the BossModReborn dependency repo link against the CombatReborn distribution and kept the existing BMR repo target
- Replaced SkipCutscene and SimpleTweaks setup requirements with XA Slave and run `/xa skipcutscenes on` before manual starts
### Project Setup
- Created project structure and documentation
- Defined comprehensive project gameplan
- Established development workflow
- Created how-to-import guide for users

### Documentation
- PROJECT_GAMEPLAN.md - Complete technical specification
- README.md - User-facing documentation
- how-to-import-plugins.md - Installation and setup guide
- .gitignore - Exclude learning docs and build artifacts

---

## [0.0.0.1] - TBD

### Phase 0: Project Setup
- [ ] Copy SamplePlugin template
- [ ] Rename all references to MOGTOME
- [ ] Update MOGTOME.json metadata
- [ ] Build Debug + Release
- [ ] Test plugin loads in-game

---

## Version History Format

### Added
- New features

### Changed
- Changes to existing functionality

### Deprecated
- Soon-to-be removed features

### Removed
- Removed features

### Fixed
- Bug fixes

### Security
- Security fixes

---

*This changelog will be updated with each phase completion and version release.*
