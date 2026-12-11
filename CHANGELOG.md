# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),

## [0.9.9] 2026-28-10
* NEW BIG BREAKING CHANGE! - Expect refactoring! 
* Merged SaveManager2, SaveDataManager now uses V2 BIG overhaul, still looks 'similar' big change is GameDataManager is generated from base stuff as well as things labeled `[GenerateDataStorageAttribute]` Codegen lives in another project but is managed by installing it as a DLL so should just work out of the box if you add any struct with `[GenerateDataStorageAttribute]` as a header for the struct.
* New Set/Get function names are `Set_[type]` so `Set_float` or `Set_Vector2` custom structs will be generated as `Set_MyCustomStruct`
* Added easings/curves code from Godot into Unity format, added the Vector3Extensions needed for Curves
* Fixes for modals to use `CanvasModal` class for managing the CanvasGroup animating

## [0.9.8] 2026-28-10
* Started on SaveManager2 It's still under construction. Needs testing tools and samples still.

## [0.9.7] 2026-27-10
* BIGGEST BREAKING CHANGE OF ALL TIME! Options is now using the new Code Generator for DataStorage this will eventually be comiung to SaveData as well but for now it's just options this is a MASSIVE breaking change, the names of all the options proxy functions are changed. There's going to be a whole wiki page for this soon so check for CodeGen section in the wiki. 
* Added DebugEx. Proxies Debug.Log/LogWarning/LogError as well as adding color using DebugEx.Blue. Use it. You'll know why else quickly.

## [0.9.6] 2026-21-10
* BREAKING CHANGE: PlayMusicRequestMessage now uses a Tuple this basically just means you need to wrap parameters with () but the up-side is the parameters are now named
* BREAKING CHANGE: Added pitch to the MessagedSoundPool The message now is using a tuple!
* Building WebGLBinding Tools as well as 
* Added new UI Class SlicedFilledSprite 
* Added SpriteCover tool which makes a sprite "cover" some area defined ensuring that rect has no gaps
* Added SpriteCoverFromScreenResolution, used for matching the sprite cover to the screen size, useful for VNs
* Added desktop vs webgl ratios for HFlex/VFlex UI tools for reformating the size on web
* Removing some usings that weren't supposed to be there
* Fix to saves to actually store the scene to load correctly. Can be overridden with a new option in cases where you don't want to override it. 
* Made a NewGame helper function that's part of the TransitionObject.
* Added stuff to the DoubleExtensions
* Sounds from MessagedSoundPool now aren't named "NewGameObject" Though all pools still share sound sources(So 3D soudns can play on things labeled 2D sounds, it works as expected it's just naming)
* Sound player now uses a queue instead of a List so it ensures that it doesn't keep using the same players
* Started planning a system for handling cases where you want to randomize the song instead of looping(Not done but the code is in there so mentioning it)

## [0.9.5] 2026-18-10
- Change to UIRouter to add toggling, useful for buttons that open things like inventory
- Chane to SnowUI that allows the various groups fit to the expected child size
- Fix EnumExtension issue
- Added VectorTo and DirectionTo functions for Vector2 and Vector3
- added pitch to MessagedSoundPlayer

## [0.9.4] 2026-06-10
- Cleaning up "Option" classes and renamed to "Selectable"
- Moved some things around "Wrappers" became "Structures"
- Removed unfinished ObjectPoolers
- Update to add more things to ArrayExtensions, and EnumerableExtensions
- Update to StackList to allow for Push/Pop/Peek Bottom as well as making Peek(count) and PeekBottom(count) to get more than one from top and bottom
- Added QueueList similar to StackList, it uses a List under the hood, but includes helper functions that allow you to use a List like a Queue, like Enqueue and Dequeue
- Cleanup and simplification of Graphics and Resolution selector
- Adjust of SaveScreenshotHelper to add a "default" that is used if a screenshot fails

## [0.9.3] 2026-28-08
- Fix to ProjectViewUtils to fix build issues
- Fix to AudioVolumeManager to automatically pull the Volume from the options to set the volume on start.

## [0.9.2] 2026-28-08
- Fix to LoadGameGridButton to allow the button to be clickable even if it doesn't have a custom image. 
- Added ProjectViewUtils, this is a bit hacky for and it's in Extensions for now because of jank with builds and the Snowdrama.Core.asmdef depending on Snowdrama.Core.Editor.asmdef 
- Changed WindowSettingsManager to now use the ProjectViewUtils to go to the resources folder when you try and make the json file. Eventually will add this to the others but doing this for now
- Changes to SceneController to change all the DebugLogWarning and DebugLogError to only be DebugLog and only error when an actual error occurs.

## [0.9.1] 2026-26-08
- Change to `TranslationSystem` to add the Create Asset Menu for the `SupportedLanguages.jsonc`, now you can create it by using the `Snowdrama -> Required -> Create SupportedLanguages JSON` button in the top menu 
- Moved `Options` into the Snowdrama namespace. Any code using options will need a using Snowdrama; added or a qualifier like `Snowdrama.Options` when using it in custom code.
- Changed the `WindowSettingsManager` to use a field for Resolutions, the resolution list is cached first time it's accessed. It should be accessed with the public Resolutions and not _resolutions even within the `WindowSettingsManager`
- Changed `WindowSettingsManager` to not save or load to the option in editor, it will only use the options tool in builds. In editor it will always run the resolution code
- `WindowSettingsManager` now has a settings json file, needed to be created from `Snowdrama -> Required -> Create WindowSettingsManager Settings JSON`
- Tags now have a function for asking the Tags class if it has a tag
- `MessagedSoundPool` now used OnEnable/OnDisable to get its messages, it also throws an error if there's no sound players.


## [0.9.0] 2026-25-08
- Updates to Loot table, it's now been tested to make sure the algorithms work as expected. 
- EXPERIMENTAL: Added Int/Double/Float Option class a wrapper to help with things like toggling a list or things that need temporary state like sliders. This name may change as I may go with like "IntSelection" or something
- EXPERIMENTAL: Added a Graphics Options tools for setting the graphics quality in the options menu.
- Added Int/Float/String/Bool dictionaries to GameData, allowing nested dictionaries for those types. 
- Continued work on Translation stuff: STILL NOT WORKING but pushed with this update. No compiler errors so safe to update it just won't work. Just ensure to create Resources/Translation/SupportedLanguage.jsonc with 1 language
- Added a simple script for creating tabbed menus
- Added dedicated LoadSave/LoadAutoSave functions in SaveManager that wrap the existing LoadSave function for ease of use. 

## [0.8.9] 2026-22-08
- Change to scene controller to add additional debug logs. 
- Fix to pause menu controller not setting the state of the background canvas group on start. 
- Added Enum extensions for helpful serialization tools.
- Change to cursor manager to add visible state settings for gamepad and touch mode. 
- Change to control scheme manager to add default control scheme. 
- Started experimental translation tools. 
- Changes to PauseMenuController and UIRoute to toggle the group on and off when the group alpha is low enough
- Change to Control scheme manager to show the current scheme as a debug in the editor

## [0.8.8] 2026-09-08
- Added new messages TransitionRequestedMessage and TransitionCompleteMessage to the transition driver/scene controller. Requires using: Messages.GetHub("TransitionDriver")

## [0.8.7] 2026-06-08
- Made changes to WindowSettingsManager to try and make the usage easier and make more sense of how it comes to the chosen resolution

## [0.8.6] 2026-01-08
- Added Vector2/3/2Int/3Int extensions that add a "DirectionTo" function because I can never remember the subtraction order to get a direction vector.

## [0.8.5] 2026-29-07
- Fix to pause menu controller to check to ensure to hide the background and unpause when items are closed via a button and not the pause or cancel hotkey

## [0.8.4] 2026-28-07
- Added a single CanvasGroup reference to the PauseMenuController so the whole menu can use 1 CanvasGroup to show a background for all 
menus in the pause menu instead of each route needing it's own, fixes undesired behavior with crossfading background in each route
- Fixes to allow SnowUI to be marked to note the layout is dirty and update the layout in LateUpdate
- Make load button not interactable if it has no save data

## [0.8.3] 2026-18-07
- Added cursor manager to help with figuring out if the cursor should be shown or not
- Updated PauseMenuController to trigger CursorManager to also show the cursor on pause

## [0.8.2] 2026-17-07
- Added a button in menu to create default save manager options file
- Fixed the default save json having null color and color array data
- Fixed capitalization in some other small things with SceneController/GameDataManager
- Fix to null reference error in save grid when setting button name

## [0.8.1] 2026-01-07
- Added the ability to manually auto save to a specific slot vs automatically picking a slot
- Added tooltip system 
- Fix to the tooltip offset code. 
- Add textbox sizing to the tooltip
- Fix to SaveManager triggering the SaveGameLoadedMessage on load
- Change to save buttons to Show if it's an auto save or not.
- Fix to the save/load grid to handle auto save stuff.
- change to SnowUI to use an interface, so I can use SnowUI with the game grid for more layout options for the Save/Load "grid"

## [0.8.0] 2026-30-06
- Added UI Router to the Save/Load buttons so they can call close on things like a Pause Screen when you load the game. 
- Fixed Save/Load buttons with no screenshot showing no icon

## [0.7.9] 2026-26-06
- Added additional gap options to the vertical/horizontal flex tools
- Moved the Save & Load prefabs to a "sample" so they can be imported into a project

## [0.7.8] 2026-23-06
- Added toggling of UI elements based on the fade state of the canvas group for UI Routes
- Finished the save grid stuff
- Merged the save modal into one modal
- Load button can now prompt a Confirmation before loading
- Fix to Modal to fix screenshots not working on new saves

## [0.7.7] - 2026-06-23
- Added the Save and Load Grid prefabs and scripts
- Added the SaveScreenshotHelper to handle saving the screenshot with the saves
- Added some Experimental pixel gap options to the UI Vertical/Horizontal/Grid tools

## [0.7.6] - 2026-06-22
- Added the confirmation modal to the transition and game exit object so you can toggle on a "Are you Sure" message before any transition
- Added some new save tools for saving images to go along with a save in the save system
- Updated save modals to use CanvasGroup instead of instantly toggling on and off
- Cleaned up the scroll view buttons separated out delete functionality to not duplicate it.

## [0.7.5] - 2026-06-22
- Slight change to the window resolution finder to be based on area and not raw width/height Should make finding best resolution better for weird aspects
- Added a tooltip manager and tools for "Tooltip UI" - Check GameFeatures/Tooltips
- Added tooltip sample, marked a few samples as Experimental because I don't think they're working well right now

## [0.7.4] - 2026-05-25
- Fixed an issue where when loading the pause menu controller it would pause the game if the previous scene had open routes in the target router object
- Fixed an issue where removing routes sometimes wouldn't update the route count in the router. 

## [0.7.3] - 2026-05-25
- Changed the WindowSettingsManager to default to the highest resolution based on the AREA of the screen not the width and height individually

## [0.7.2] - 2026-05-25
- Changed WindowSettingsManager to default to the highest resolution in the resolution list vs comparing to screen size

## [0.7.1] - 2026-05-22
- Removed SerializableObjectDrawer in favor of the `[Expandable]` attribute
- Moved LootTable/StackList/TableList to the "Collections" folder
- Updated CellularAutomata to use the [Expandable] attribute

## [0.7.0] - 2026-05-16
- Updated Modal to use CanvasGroup instead of "SetActive" so the modal now fades in and out.

## [0.6.9] - 2026-05-06
- Added consts to Options for common music volume and bus names like Music/Sound/Voice/Footstep
- Changed AudioVolumeManager to use the consts instead of the string keys on create.
- Added 'Ambience' to both as it wasn't there before, it's also now in the Sample mixer.

## [0.6.8] - 2026-05-05
- Added MainMenuController a script for using a router for doing options on start menu, prevents closing the root menu
- Added Generic menu controller, similar to pause menu but does not request pausing. 

## [0.6.7] - 2026-05-04
- Updated ControlSchemeManager to add input references for KBM/Gamepad/Touch inputs
- Finishing and overhauling the WindowSettingsManager
- Added WindowResolution and WindowFullscreen options tools.
- Added UI Horizontal/Vertical Flex tool for non-uniform sized layouts
- Fix to PauseMenuManager to fix cancel button also pausing
- Fix to PauseMenuManager to fix enabling buttons correctly lol
- Fix to NewGame not actually setting the loaded save to the GameDataManager.
- NewGame now has an option to auto load the scene listed in the DefaultSave.jsonc once it loads it

## [0.6.6] - 2026-04-28
- BIG overhaul to save game!
    - Removed need for wrapper scenes entirely
    - Save/GameData Managers are now globally bootstrapped fixing issues with launch from editor problems
    - SaveManager still loads save 0 if it exists on start even when launching from Editor
- Changed the SceneController Default SceneLayoutJSON to match with the removal of need for Save/GameData Manager
- Fixed a bunch of issues with the save/load modals.

## [0.6.5] - 2026-04-28
- Added Color and Color[] to the GameData/GameDataManager

## [0.6.4] - 2026-04-28
- Make the SaveGameManager.NewGame function static so it can be called from other scripts
- Added SaveManager.LoadSaveScene to trigger SceneController.GoToScene on the scene that was listed in the save data
- SaveManager no longer automatically sets the current scene when saving, to allow another scene to save before loading the next scene

## [0.6.3] - 2026-04-27
- Fix to the SceneController again to fix issues with weird loading behavior when loading a scene more than once. 

## [0.6.2] - 2026-04-26
- Exposed static IsPaused bool in the PauseManager
- Added format to the loading screen text so you can append the tooltip text to a format like "Loading: \[Replace\]"
- Made the main content of the UIRoute into a list, so you can open multiple things when a UI opens(like a background texture)

## [0.6.1] - 2026-04-25
- Added SmoothStep and MoveTowards variants for Color
- Fix to scene controller to work correctly when the target scene is a sub-string of scene like going from "GameLevel1" to "Game" would break

## [0.6.0] - 2026-04-22
- Added new collection StackList, a Stack that uses a List internally so you can do things like Remove and RemoveAt
- Changes to router to use StackList and now when unregistering a route we remove remove it from the Route Stack to ensure it can't be opened if say it closes, destroys and then can't be navigated back to.

## [0.5.9] - 2026-04-21
- Moved SplashScreen and SplashScreenImage to GameFeatures Folder
- Reworked SplashScreen and SplashScreenImage slightly, removed silly editor tooling simplified code
- Moved ControlSchemeManager to Input Folder
- Moved PauseManager and PauseMenuController to Pause Folder
- Fixed PauseMenuController to stop request unpausing and close all pause menu routes when disabling
- Added RandomSprite to SimpleTools/2DHelpers
- Moved HideInWebGL to SimpleTools Folder
- Moved SelectFirstSelectable to UI Folder

## [0.5.8] - 2026-04-20
- Added LayerMask helper ToLayerInt

## [0.5.7] - 2026-04-18
- Removed old dialog system

## [0.5.6] - 2026-04-18
- Added Physics tools for calculating gravity/jump force
- Added warning to music manager if there's no music

## [0.5.5] - 2026-04-09
- Change to List Extensions to use RandomAndNoise which uses System.Random instead of UnityEngine.Random to allow things like Shuffle/MutateSelf to work outside of things like Start/Awake

## [0.5.4] - 2026-04-08
- UIRoute now remembers the last selection until closed
- UIRouter now uses private properties and exposes a getter for the current stack
- UIRouter now has a counter of how many routes are open and a getter for it, this is better instead of calling count on the stack every time.

## [0.5.3] - 2026-04-07
- Fix to Transition driver to call OnTransitionStart/Complete used by some sample transitions like the Text one
- Add WindowResolutionManager to set window stuff
- Added random option to LoadingScreenTextObject.
- Changed Scene controller to use unscaledDeltaTime in case the game is paused

## [0.5.2] - 2026-04-07
- Added/Fixed Vector3/Int Extension stuff
- Added MoveUp/Down functions to ListExtensions

## [0.5.1] - 2026-03-04
- Added QuaternionExtensions RandomRotation
- Added Vector3Extension RandomDirection
- Added Line Gizmo Simple Tool
- Added Arrow Gizmo Simple Tool
- Added DistributeInGrid3D Simple Tool
- Added Vector3Extension RandomDirection

## [0.5.0] - 2026-03-01
### Changed
- Added ability to get single save info
- Made it so it doesn't error if mainContent of a UI Route isn't set
- Fix for dumb infinite recursive mistake in DebugLog thing in Scene Controller
- Fixed some save modal stuff
- Fix to Spring 3D to use Z and not Y
- Added Exit Game option to UI Router as a shortcut
- Overhaul to Options system

## [0.4.9] - 2026-03-01
### Changed
- Changed GameData to allow serializing and deserializing Structs.

## [0.4.8] - 2026-02-28
### Changed
- Updated loot table to add more features

## [0.4.7] - 2026-02-25
### Changed
- Fix to not SerializeField a field in Timer

## [0.4.6] - 2026-02-24
### Changed
- Added some function documentation for Extensions, and other tools.

## [0.4.5] - 2025-12-26
### Changed
- Fixed new games not actually loading the default save into the loadedSaveSlot

## [0.4.4] - 2025-12-26
### Changed
- Added "Snowdrama" menu at the top
- Added a "JSONC importer" so .jsonc files show up as text assets.
- Added helper to Snowdrama menu to open things like Data Path and Console Log
- Added 'Required' menu for creating required things like the Default Save and SceneLayoutJson
- Save tools now require a DefaultSave.jsonc to be present, this lets you have a default set of data for new games. Calling SaveManager.NewGame() will create new data from the default data and set that that as the currently loaded save.

## [0.4.3] - 2025-12-07
### Changed
- Fixed some unused usings causing builds to not work

## [0.4.2] - 2025-12-07
### Changed
- Main fix: Can no longer start a transition until the transition is finished
- Lots of changes, I was forgetting to do this for a while but we're going to start...

## [0.2.0] - 2024-04-01
### Changed
- Combined all the packages back into this package after being split off in 2020-2024
### Added
- Transitions
- Springs
- Timers and Iterators
- Signals
- Options and Settings
- Generic LootTable implementation
- UI Components and UI Router tools
- GameData object and save/load system
- Other Things... 

## [0.1.7] - 2019-11-15
### Added
- Added the RequiredInterfaceAttribute class and editor


## [0.1.6] - 2019-11-15
### Added
- Added in all the tools, previously not logged changes so this is the "first" release
