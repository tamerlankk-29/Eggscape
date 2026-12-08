# Decisions log - Eggscape

## Week 10 - Three enemy types (branch feature/enemy-ai)

2026-11-10  Asked Claude (chat) for three enemy FSMs on a new NavMesh arena at the end of Level 2: horse Patroller, llama Shooter, pig Charger. Player3D damages anything tagged "Enemy" on contact (an attack with no wind-up), so the new enemies are Untagged and hurt only after their own wind-up. Sight is one shared EnemySight: distance -> angle -> Raycast with a Walls-only mask.
2026-11-10  Bug: the llama was throwing tomatoes. The Spit prefab was a copy of Tomato and kept the tomato model - replaced its mesh with a green sphere (SpitGreen) and checked that ShooterAI uses Spit, not Tomato.
2026-11-10  Bug: death explosions stayed in the scene forever. EnemyHealth spawned the Explosion prefab but never removed it - added Destroy(fx, 2f) (effectLifeTime field).
2026-11-10  Claude's animation steps assumed Pig.fbx has Walk and Run clips; it only has Idle and Jump. Made Walk and Run states from the Jump clip (speed 0.6 / 1.5) in a new PigEnemyAnim. New *EnemyAnim controllers, so the old horse's HorseAnim is not touched.
2026-11-10  Playtest: the egg starts right in front of the arena so testers meet the enemies at once. Aidana 8 tries, Temirlan 4 tries. ChargerAI: Wind Up 0.7 → 0.8, ShooterAI: Cooldown 1.5 → 2.0, PatrollerAI: Chase Speed 4.5 → 3.5 Now Aidana 4 tries.ы

## Week 11 - Data and saves (branch feature/data-saves)

2026-11-17  Asked Claude (chat) to move balance into data assets and add a JSON save. Every balance number now lives in ScriptableObjects: Player_Stats, Horse/Llama/Pig_Stats, Cow_Stats and 7 HazardStats. Current HP stays on each enemy; the asset keeps only maxHp, otherwise one hit would damage every pig.
2026-11-17  Levels: platforms stay in the three scenes, everything that sets difficulty is in Level_01..03 (goal, time limit, hazard rain, enemy spawns, points). One LevelLoader script reads any of them. Horse waypoints became Vector3 points in Level_02, because an asset cannot reference objects in a scene.
2026-11-17  Save: JsonUtility (not BinaryFormatter) with try/catch, a version field and defaults; written to save.tmp first, then swapped in. Saved after a level, when settings close and in OnApplicationPause. Settings moved from PlayerPrefs into save.json.
2026-11-17  Bug: ArgumentException "The Object you want to instantiate is null" in Spawner. The Hazard Prefabs list in Level_02 had 3 empty slots. Filled it with Bomb, Rock, Heart. Claude's Spawner did not check for empty slots, so one empty field in a data asset crashed the rain.
2026-11-17  Claude wrote the 35 script files into the project; I created the 16 assets, wired prefabs and scenes, built the level select and reset panels.
## Week 12 - Sound Pass
2026-11-24  Asked Claude for the week 12 audio code (MusicManager, SoundManager, VolumeSettings, pitch helper). It found that horse_windup (0.08 s) and llama_aim (0.03 s) were too short to hear before the attack; I remade them in jfxr at 0.3-0.5 s.
2026-11-24  Win, lose and death sounds were cut off because the scene reloads at once. They now play from the Audio object that is never destroyed, and death waits 0.7 s before the restart.
2026-11-24  Kept save version 1 when adding musicVolume and sfxVolume: a new version would make Repair wipe all progress. Old save files just get the defaults.
2026-11-24  Music at full volume covered the enemy wind-ups. Default mix is now Music -8 dB, SFX -3 dB (0.4 and 0.7 on the sliders).
2026-11-24  Deleted 'Subwoofer Lullaby' (C418, Minecraft) from Assets: unused and no free license. Every sound in README now has a source and license.
## Week 13 - Juice Pass
2026-12-01  Asked Claude for the juice scripts. CameraFollow sets the camera every frame, so a shake that moves the camera would be erased. CameraShake now only computes an offset and CameraFollow adds it after LookAt.
2026-12-01  The animals and the egg are FBX models with several embedded materials, so a texture Lerp flash would mean rebuilding every material. Hit flash swaps all sharedMaterials to one HitFlash Shader Graph material for 0.08 s: no new Material per hit.
2026-12-01  The lecture's hit stop sets timeScale back to 1 even if the player pressed pause during the freeze. Added a PauseMenu.Paused check.
2026-12-01  Win confetti was never visible because the next scene loaded at once. LevelLoader now waits 1 s (realtime) before loading.
2026-12-01  Landing dust was hard to see on the light green grass. FX_Dust: darker brown colour, alpha 0.6 → 0.85, size 0.15-0.35 → 0.3-0.6, 14-18 particles; dust now starts at a 2.5 m/s fall instead of 4.
2026-12-01  Phone test on a borrowed Samsung Galaxy Note 8 (development build, Profiler over USB): almost every frame under 16 ms (60 FPS) with all effects on. The slowest frame was 58 ms: the main thread waited for the GPU (Gfx.WaitForPresent) once, the first time an effect appeared (shader compiled on Vulkan). It does not repeat, so I cut nothing.

## Week 14 - Release sprint, part 1 (branch feature/release-sprint)
2026-12-06  Asked Claude for the AdMob code (Google Mobile Ads 11.7.0, added as a local .tgz package). The ads code is in its own asmdef with a version define (GMA), so the project still compiles if the plugin is missing. Only Google test ad unit IDs and the test app ID are used; the UMP consent check runs before the first ad request.
2026-12-06  Rewarded: out of hearts -> "+1 life (ad)" or "Restart". The life is given only inside the reward callback of Show(); closing the ad early just restarts the level. The offer appears once per attempt and only if an ad is already loaded.
2026-12-06  Interstitial only between levels (after the confetti, before the next scene) with a 180 s cooldown shared by all full-screen ads; banner only in the main menu and on the Win screen, never over the game controls.
2026-12-06  Bug: Juice.cs did not compile - ObjectPool<T> exists in both UnityEngine.Pool and UnityEngine.Rendering. Fixed with an alias ParticlePool = UnityEngine.Pool.ObjectPool<ParticleSystem>.
2026-12-06  Bug: the centre tomato of the cow boss fell to the ground. The cow's capsule collider (~9.4 m long) reaches further than the 2 m spawn point, so the tomato spawned inside the cow and physics pushed it down. Tomatoes now ignore collisions with the cow (Physics.IgnoreCollision).

## Week 15 - Release sprint, part 2
2026-12-08  Localization: a small TSV table (37 keys, en/ru/kk) instead of the Localization package; the language is saved in save.json, Kazakh is the default. An editor tool attaches LocalizedText to every known text in the scenes. Roboto SDF already had all Kazakh letters, I only removed the em dash and other symbols the font does not have.
2026-12-08  Kazakh and Russian texts did not fit the buttons. Added a second tool, Fit Texts, that turns on TMP Auto Size (max = the old size) on every button label and translated text; shortened "Қалай ойнау керек" to "Қалай ойнау".
2026-12-08  Release build: package com.kazhmukan.eggscape, version 1.0.0 (code 2), IL2CPP, ARM64, signed AAB + APK. The keystore lives in C:/Users/tamer/keys outside the project; *.keystore and *.jks are in .gitignore. Also switched the UI EventSystems to InputSystemUIInputModule to drop the old Input Manager warning.
2026-12-08  Object pools for bullets and all particles, with a POOL ON/OFF switch to measure in one build. I had no Android phone this week, so I profiled in the editor: pool off - every shot calls Instantiate (0.11 ms, 56 B GC) and later Destroy; pool on - shooting frames have no Instantiate, the same bullets are reused. The remaining Instantiate calls come from the hazard rain, which is not pooled.
2026-12-08  Store page draft (Docs/store): screenshots taken in the editor at 1920x1080 with an F12 tool that hides the FPS counter; the test banner is cropped out of the menu shots. The store description was checked against the game (no double jump or dash; the cow has two phases, not three attacks).