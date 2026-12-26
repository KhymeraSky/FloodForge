using System.Globalization;
using static FloodForge.UI;

namespace FloodForge;

public static class Settings {
	/// <summary>
	/// The config number that the current version of FloodForge expects. To avoid FloodForge upgrading the settings.cfg file on a fresh build, update the repository's settings.cfg 'configVersion' value.
	/// </summary>
	private const int programConfigVersion = 3;
	private const string settingsPath = "assets/settings.cfg";

	public static Dictionary<string, Setting> settings = [];

	public static Dictionary<string, Setting[]> categories = [];

	public static Setting<float, SliderFloatEditable> CameraPanSpeed = new("CameraPanSpeed", 0.4f, new(0, 1));
	public static Setting<float, SliderFloatEditable> CameraZoomSpeed = new("CameraZoomSpeed", 0.4f, new(0, 1));
	public static Setting<float, SliderFloatEditable> PopupScrollSpeed = new("PopupScrollSpeed", 0.4f, new(0, 1));
	public static EnumSetting<E_ConnectionType> ConnectionType = new("ConnectionType", E_ConnectionType.Bezier);
	public static EnumSetting<E_ConnectionPoint> ConnectionPoint = new("ConnectionPoint", E_ConnectionPoint.Entrance);
	public static Setting<bool, Editable> OriginalControls = new("OriginalControls", false, new());
	public static Setting<float, TextInputEditable> WorldIconScale = (Setting<float, TextInputEditable>)new Setting<float, TextInputEditable>("WorldIconScale", -1f, new(TextInputEditable.Type.SignedFloat, (-1f).ToString())).Override("camera", -1, true, true, StringComparison.InvariantCultureIgnoreCase);
	public static Setting<string, TextInputEditable> DefaultFilePath = new("DefaultFilePath", "", new(TextInputEditable.Type.Text, ""));
	public static Setting<bool, Editable> KeepFilesystemPath = new("KeepFilesystemPath", true, new());
	public static Setting<bool, Editable> WarnMissingImages = new("WarnMissingImages", false, new());
	public static Setting<bool, Editable> HideTutorial = new("HideTutorial", false, new());
	public static Setting<bool, Editable> HideTutorialOnLoadWorld = new("HideTutorialOnLoadWorld", false, new());
	public static Setting<bool, Editable> UpdateRegionFiles = new("UpdateRegionFiles", true, new());
	public static Setting<bool, Editable> UpdateRoomImagesOnExport = new("UpdateRoomImagesOnExport", false, new());
	public static Setting<bool, Editable> MergeSimilarConditionsOnExport = new("MergeSimilarConditionsOnExport", true, new());
	public static Setting<Color, Editable> NoSubregionColor = new("NoSubregionColor", Color.White, new());
	public static Setting<float, SliderFloatEditable> RoomTintStrength = new("RoomTintStrength", 0.5f, new(0, 1));
	public static Setting<bool, Editable> DropdownOnHover = new("DropdownOnHover", false, new());
	public static EnumSetting<E_DisabledButtonsMode> DisabledButtonsMode = new("DisabledButtonsMode", E_DisabledButtonsMode.Grey);
	public static EnumSetting<E_ForceExportCasing> ForceExportCasing = new("ForceExportCasing", E_ForceExportCasing.MatchAcronym); // REVIEW - this setting now goes unused. Should it still affect exporting?
	public static EnumSetting<E_DropletGridVisibility> DropletGridVisibility = new("DropletGridVisibility", E_DropletGridVisibility.Air);
	public static Setting<bool, Editable> DropletKeepRelativePosition = new("DropletKeepRelativePosition", true, new());
	public static Setting<float, SliderFloatEditable> ConnectionOpacity = new("ConnectionOpacity", 1f, new(0, 1));
	public static SubregionColorsSetting SubregionColors = new SubregionColorsSetting("SubregionColors", [ Color.Red, Color.Green, Color.Blue, Color.Yellow, Color.Cyan, Color.Magenta, Color.Parse("ff7f00"), Color.Parse("7f7f7f"), Color.Parse("7f00ff"), Color.Parse("ff7fff") ]);
	public static Setting<bool, Editable> DisableAprilFoolsUpdates = new("DisableAprilFoolsUpdates", false, new());
	public static Setting<bool, Editable> DiscordRichPresence = new("DiscordRichPresence", true, new());
	public static Setting<bool, Editable> RoundedUI = new("RoundedUI", false, new());
	public static Setting<bool, Editable> DisableUpdater = new("DisableUpdater", false, new());
	public static Setting<string, TextInputEditable> RainedPath = new("RainedPath", "", new(TextInputEditable.Type.Text, ""));
	public static Setting<bool, Editable> ExportPsdFiles = new("ExportPsdFiles", false, new());
	public static Setting<bool, Editable> DropletAutoShortcutEntrance = new("DropletAutoShortcutEntrance", true, new());

	public static Setting<bool, Editable> DEBUGVisibleOutputPadding = new("DebugVisibleOutputPadding", false, new());
	public static Setting<bool, Editable> DEBUGVisiblePopupVisuals = new("DebugVisiblePopupVisuals", false, new());
	public static Setting<bool, Editable> DEBUGVisibleConnectionBounds = new("DebugVisibleConnectionBounds", false, new());
	public static Setting<bool, Editable> DEBUGVisibleShortcutEntranceData = new("DebugVisibleShortcutEntranceData", false, new());
	public static Setting<bool, Editable> DEBUGRoomWireframe = new("DebugRoomWireframe", false, new());
	public static Setting<bool, Editable> DEBUGLogInvalidSlopes = new("DebugLogInvalidSlopes", false, new());
	public static Setting<bool, Editable> DEBUGVerboseExportLog = new("DebugVerboseExportLog", false, new());


	private static int loadedConfigVersion = -1; // -1 by default: is set if a cfgVersion key is present in the loaded settings.cfg file

	public static void Initialize() {
		categories = new(){
			{"Controls",[
				CameraPanSpeed,
				CameraZoomSpeed,
				PopupScrollSpeed,
				OriginalControls
			]},
			{"UI",[
				DropdownOnHover,
				DisabledButtonsMode,
				RoundedUI
			]},
			{"World",[
				ConnectionType,
				ConnectionPoint,
				WorldIconScale,
				HideTutorial,
				HideTutorialOnLoadWorld,
				NoSubregionColor,
				RoomTintStrength,
				ConnectionOpacity,
				SubregionColors
			]},
			{"Droplet",[
				DropletAutoShortcutEntrance,
				DropletGridVisibility,
				DropletKeepRelativePosition
			]},
			{"Paths",[
				DefaultFilePath,
				KeepFilesystemPath,
				RainedPath
			]},
			{"Export",[
				UpdateRegionFiles,
				UpdateRoomImagesOnExport,
				MergeSimilarConditionsOnExport,
				ForceExportCasing,
				ExportPsdFiles
			]},
			{"Misc",[
				WarnMissingImages,
				DisableAprilFoolsUpdates,
				DiscordRichPresence,
				DisableUpdater
			]},
			{"DEBUG",[
				DEBUGVisibleOutputPadding,
				DEBUGVisiblePopupVisuals,
				DEBUGVisibleConnectionBounds,
				DEBUGVisibleShortcutEntranceData,
				DEBUGRoomWireframe,
				DEBUGLogInvalidSlopes,
				DEBUGVerboseExportLog
			]}
		};
		foreach (Setting item in settings.Values) {
			bool found = false;
			foreach (Setting[] category in categories.Values) {
				foreach (Setting setting in category) {
					if (setting == item) {
						found = true;
						break;
					}
				}
				if (found)
					break;
			}
			if (!found) {
				categories.TryAdd("Uncategorised", []);
				categories["Uncategorised"] = [.. categories["Uncategorised"].Append(item)];
			}
		}

		string[] lines = File.ReadAllLines(settingsPath);

		foreach (string l in lines) {
			string line = l.Trim();
			if (line == "" || line.StartsWith('#')) continue;

			string key = line[..line.IndexOf('=')].Trim();
			string value = line[(line.IndexOf('=') + 1)..].Trim();

			if (key.Equals("cfgVersion", StringComparison.InvariantCultureIgnoreCase)) {
				if (int.TryParse(value, out int version)) {
					loadedConfigVersion = version;
					Logger.Note($"cfgVersion: {loadedConfigVersion}");
				}
				else {
					Logger.Warn($"failed to parse cfgVersion value \"{value}\" to int");
				}
				continue;
			}
		}

		bool triedToUpdate = false;
		if (loadedConfigVersion < programConfigVersion) {
			Logger.Info($"Outdated config version detected! ({loadedConfigVersion} -> {programConfigVersion})");
			UpgradeConfigFile([.. lines], loadedConfigVersion, programConfigVersion); // TODO - ask user before doing this
			triedToUpdate = true;
		}
		if (loadedConfigVersion > programConfigVersion) {
			Logger.Warn($"Config version is newer than expected! ({loadedConfigVersion} -> {programConfigVersion})");
		}

		LoadConfigFile(triedToUpdate);
	}

	private static void UpgradeConfigFile(List<string> settingsFile, int upgradeFromVersion, int upgradeToVersion) {
		bool success = true;
		string message = ""; // used to report any issues encountered during any upgrade step.

		//THIS IS WHERE CHECKS WOULD GO; make sure they are in order of cfgVersion (so version 2's changes are applied before version 4's changes)
		//example of a check: if cfgVersion 3 changes the name of the setting "DoFunnyThings" to "DoSillyThings", the check might look like:
		//	if (upgradeFromVersion < 3) {
		//		int DoFunnyThingsIndex = settingsFile.FindIndex(s => s.StartsWith("DoFunnyThings="));
		//		settingsFile[DoFunnyThingsIndex] = $"DoSillyThings={settingsFile[DoFunnyThingsIndex].Split('=')[^1]}";
		//	}
		//Granted, this system may change. For example, it's harder to update the description that accompanies a setting in the case where the patcher wasn't used to update.

		if (upgradeFromVersion < 1)
			UpgradeSetting(ref settingsFile, "UpdateWorldFiles", "UpdateRegionFiles", 2, [
				"# If true, exporting will modify the existing files that exist the region's folder (`world_xx.txt`, `map_xx.txt/png`, etc.)",
				"# If false, exported regions are stored in `FloodForge/worlds` and need to be manually copied into their respective directories"
			]);

		if (upgradeFromVersion < 2)
			UpgradeSetting(ref settingsFile, "UpdateRoomImagesOnRender", "UpdateRoomImagesOnExport", 2, [
				"# If true, exporting the map will cause any rendered or mass-rendered rooms to overwrite their existing images.",
				"# If false, rendered rooms are immediately stored in `FloodForge/renderOutput` and need to be manually copied into their relevant directory"
			]);
		if (upgradeFromVersion < 3) {
			for (int i = 0; i < settingsFile.Count; i++)
				settingsFile[i] = settingsFile[i].Replace("match acronym", "matchacronym", StringComparison.InvariantCultureIgnoreCase);
		}

		if (success) {
			try {
				Logger.Info("Incrementing cfgVersion");
				int versionIndex = settingsFile.FindIndex(s => s.StartsWith("cfgVersion="));
				if (versionIndex != -1)
					settingsFile[versionIndex] = $"cfgVersion={upgradeToVersion}";
				else {
					settingsFile.Add($"");
					settingsFile.Add($"# This config file's version. Do not modify!");
					settingsFile.Add($"cfgVersion={upgradeToVersion}");
				}
				File.WriteAllText(settingsPath, string.Join('\n', [.. settingsFile]));
			}
			catch (Exception e) {
				message = e.ToString();
				success = false;
			}
		}

		if (success) {
			Logger.Info("Modifications successful.");
		}
		else {
			Logger.Error($"Modifications failed: {message}");
		}
	}

	private static void UpgradeSetting(ref List<string> settingsFile, string oldName, string newName, int oldCommentsCount, string[] comments) {
		int settingIndex = settingsFile.FindIndex(s => s.StartsWith(oldName));
		if (settingIndex != -1) {
			string value = settingsFile[settingIndex].Split('=')[^1];
			settingsFile[settingIndex] = $"{newName}={value}";
			int commentsFound = 0;
			for (int i = settingIndex - 1; i >= 0; i--) {
				if (settingsFile[i].StartsWith("# "))
					commentsFound++;
				else
					break;
			}
			if (commentsFound == oldCommentsCount) {
				for (; commentsFound > 0; commentsFound--)
					settingsFile.RemoveAt(settingIndex - oldCommentsCount + commentsFound - 1);
				int commentIndex = 0;
				for (int i = settingIndex - oldCommentsCount; i < settingIndex - oldCommentsCount + comments.Length; i++) {
					settingsFile.Insert(i, comments[commentIndex]);
					commentIndex++;
				}
			}
		}
	}

	public static void LoadConfigFile(bool logCFGVersion) {
		foreach (Setting setting in settings.Values)
			setting.SetToDefault();

		string[] lines = File.ReadAllLines(settingsPath);

		foreach (string l in lines) {
			string line = l.Trim();
			if (line == "" || line.StartsWith('#')) continue;

			string key = line[..line.IndexOf('=')].Trim();
			string value = line[(line.IndexOf('=') + 1)..].Trim();
			if (key == "Theme") {
				Themes.LoadFromSetting(value);
				continue;
			}
			
			if (key.Equals("cfgVersion", StringComparison.InvariantCultureIgnoreCase)) {
				if (logCFGVersion) {
					if (int.TryParse(value, out int version)) {
						loadedConfigVersion = version;
						Logger.Note($"cfgVersion: {loadedConfigVersion}");
					}
					else
						Logger.Warn($"failed to parse cfgVersion value \"{value}\" to int");
				}
				continue;
			}

			if (settings.TryGetValue(key, out Setting? setting))
				setting.Set(value, true);
			else
				Logger.Warn($"No setting '{key}'");
		}
	}

	public static void SaveConfigFile() {
		string[] file = File.ReadAllLines(settingsPath);
		for (int i = 0; i < file.Length; i++) {
			string line = file[i];
			if (line == "" || line.StartsWith('#'))
				continue;
			string key = line.Split('=')[0];
			foreach (KeyValuePair<string, Setting> settingKV in settings) {
				if (settingKV.Key == key)
					file[i] = $"{key}={settingKV.Value.Export()}";
			}
		}
		File.WriteAllText(settingsPath, string.Join('\n', file));
	}

	public enum E_DisabledButtonsMode {
		None,
		Grey,
		Hide
	}

	public enum E_ConnectionType {
		Bezier,
		Linear
	}

	public enum E_ConnectionPoint {
		Entrance,
		Exit
	}

	public enum E_ForceExportCasing {
		None,
		Lower,
		Upper,
		MatchAcronym
	}

	public enum E_DropletGridVisibility {
		None,
		All,
		Air
	}

	public abstract class Setting {
		public virtual bool IsEnum => false;
		public virtual Type? GetEnumType => null;
		public readonly string id;
		public abstract void Set(string value, bool fromFileRead);
		public abstract string Get();
		public abstract string Export();
		public abstract bool IsDefault { get; }
		public abstract bool IsModified { get; }
		public abstract void SetToDefault();
		public abstract void SetToFileValue();

		public Setting(string id) {
			this.id = id;
			Settings.settings.Add(this.id, this);
		}
	}

	public abstract class AbstractSetting<T, E> : Setting where E : Editable {
		protected readonly List<(string, T, bool, bool, StringComparison)> overrides = [];
		public override bool IsDefault => this.DefaultValue?.Equals(this.value) ?? this.value == null;
		public readonly T DefaultValue;
		public override bool IsModified => !(this.FileValue?.Equals(this.value) ?? this.value == null);
		public T FileValue;
		public T value;
		public E editable;

		public static implicit operator T(AbstractSetting<T, E> setting) {
			return setting.value;
		}

		public override string ToString() {
			return this.value?.ToString() ?? "";
		}

		public virtual T Parse(string stringValue) {
			throw new NotImplementedException("Class has no override parse method!");
		}

		public override void Set(string stringValue, bool fromFileRead) {
			foreach ((string input, T overrideValue, bool appliesOnParse, _, StringComparison comparison) in this.overrides) {
				if (appliesOnParse && stringValue.Equals(input, comparison)) {
					this.value = overrideValue;
					return;
				}
			}

			this.value = this.Parse(stringValue);
			(this.editable as TextInputEditable)?.value = stringValue;
			if (fromFileRead)
				this.FileValue = this.value;
		}

		public override string Get() {
			return this.value!.ToString()!;
		}

		public override void SetToDefault() {
			this.Set(this.DefaultValue!.ToString()!, false);
		}

		public override void SetToFileValue() {
			this.Set(this.FileValue!.ToString()!, false);
		}

		public AbstractSetting<T, E> Override(string text, T overrideValue, bool appliesOnParse, bool appliesOnExport, StringComparison comparison) {
			this.overrides.Add((text, overrideValue, appliesOnParse, appliesOnExport, comparison));
			return this;
		}

		public AbstractSetting(string id, T value, E editable) : base(id) {
			this.FileValue = this.DefaultValue = this.value = value;
			this.editable = editable;
		}
	}

	public class Setting<T, E>(string id, T value, E editable) : AbstractSetting<T, E>(id, value, editable) where T : IParsable<T> where E : Editable {
		public override T Parse(string stringValue) => T.Parse(stringValue, CultureInfo.InvariantCulture);
		public override string Export() {
			foreach ((string input, T overrideValue, _, bool appliesOnExport, _) in this.overrides) {
				if (appliesOnExport && this.value.Equals(overrideValue))
					return input;
			}
			if (this.value is float floatValue)
				return floatValue.ToString("0.0######");
			return this.Get().ToLowerInvariant();
		}
	}

	public class EnumSetting<T>(string id, T value) : AbstractSetting<T, EnumEditable>(id, value, new()) where T : struct, Enum {
		public override bool IsEnum => true;
		public override Type GetEnumType => typeof(T);
		public override T Parse(string stringValue) => Enum.Parse<T>(stringValue, true);
		public override string Export() {
			return Enum.GetName(this.value)!.ToLowerInvariant();
		}
	}

	public class SubregionColorsSetting : Setting {
		public override bool IsDefault => this.DefaultColors.SequenceEqual(this.Value);
		public readonly Color[] DefaultColors;
		public override bool IsModified => !this.FileColors.SequenceEqual(this.Value);
		public Color[] FileColors;
		public Color[] Value { get; private set; }

		public SubregionColorsSetting(string id, Color[] colors) : base(id) {
			this.Value = colors;
			this.DefaultColors = [.. colors];
			this.FileColors = [.. colors];
		}

		public override string Get() {
			return "";
		}

		public override void Set(string value, bool fromFileRead) {
			string[] values = value.Split(',');
			this.Value = [.. values.Select(value => Color.Parse(value.Trim(), null))];
			if (fromFileRead)
				this.FileColors = [.. this.Value];
		}

		public override string Export() {
			string[] items = new string[this.Value.Length];
			for (int i = 0; i < items.Length; i++)
				items[i] = this.Value[i].ToString();
			return string.Join(", ", items);
		}

		public override void SetToDefault() {
			this.Value = [.. this.DefaultColors];
		}

		public override void SetToFileValue() {
			this.Value = [.. this.FileColors];
		}

		public void ReplaceList(Color[] colors) => this.Value = colors;
	}
}