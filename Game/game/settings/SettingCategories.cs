using Engine.Configuration;

namespace Game.Settings;

/// <summary>
/// The categories of the game's settings, each the page the settings whose paths name it stand on, and where each stands
/// in the menus (<see cref="Menus.OptionsMenuMode"/>): the first pages, a tab each, in their order; the pages opened from
/// them; and those whose rows stand as a group on the tab they are opened from. The menus' modern look
/// (<see cref="Menus.ModernSettingsMode"/>) lays them out as <c>Modern</c>: the display's is a tab of its own, so that GRAPHICS
/// has less to scroll, and the sound's and the words' share one, as neither fills a page. What makes the game wait has a
/// tab there; elsewhere its settings stand on GAMEPLAY, and PACE has none. The debug page is shown alone, and is no tab.
/// The lighting's settings show in the room played; the controls', the gamepad's and the touch screen's stand their settings
/// where the controls' do, and GAMEPLAY and TEXT theirs further across (<see cref="OptionsMenuPagesData"/>); the debug page names
/// the room played under its heading. A mod asks for the tab its options stand on by the names GRAPHICS, DISPLAY, CONTROLS and
/// the sound's tab give (graphics, display, controls, sound).
/// </summary>
[ConfigurationCategory("Graphics", Order = 10, ModTab = "graphics")]
[ConfigurationCategory("Lighting", Within = "Graphics", Order = 10, Grouped = true, ShowsInRoom = true)]
[ConfigurationCategory("Hud", Within = "Graphics", Order = 20, Grouped = true)]
[ConfigurationCategory("Display", Within = "Graphics", Order = 40, Grouped = true, ModTab = "display")]
[ConfigurationCategory("Display", Layout = "Modern", Order = 20)]
[ConfigurationCategory("Controls", Order = 30, Values = "controls", ModTab = "controls")]
[ConfigurationCategory("Touch", Within = "Controls", Order = 30, Group = "menu_group_play", Values = "controls")]
[ConfigurationCategory("Gamepad", Within = "Controls", Order = 40, Grouped = true, Values = "controls")]
[ConfigurationCategory("Gameplay", Order = 40, Values = "wide")]
[ConfigurationCategory("Pace", Order = 50)]
[ConfigurationCategory("Audio", Order = 60)]
[ConfigurationCategory("Audio", Layout = "Modern", Within = "AudioText", Order = 10, Grouped = true)]
[ConfigurationCategory("Text", Order = 70, Values = "wide")]
[ConfigurationCategory("Text", Layout = "Modern", Within = "AudioText", Order = 20, Grouped = true)]
[ConfigurationCategory("AudioText", ModTab = "sound")]
[ConfigurationCategory("AudioText", Layout = "Modern", Order = 60)]
[ConfigurationCategory("Debug", Order = 100, NamesRoom = true, ShownAlone = true)]
internal static class SettingCategories;
