using static FloodForge.UI;
using static FloodForge.Settings;

namespace FloodForge.Popups;

public class FloodforgeConfigPopup : Popup {
	protected float scroll;
	protected float targetScroll;
	protected float maxScroll;
	protected float tabScroll;
	protected float targetTabScroll;
	protected float maxTabScroll;
	protected bool isDropdownOpened;
	protected Setting? openedDropdown;
	protected string currentTab; 

	public FloodforgeConfigPopup() {
		this.popupTitle = "Floodforge Settings - assets/settings.cfg";
		this.bounds = Rect.FromSize(new(-0.6f, -0.5f), new(1.2f, 1f));
		this.currentTab = Settings.categories.Keys.First();
	}

	public override void Open() {
		Main.Scroll += this.Scroll;
	}

	// REVIEW - the cursor overrides behave weirdly for some reason
	public override void Draw() {
		base.Draw();

		if (this.collapsed)
			return;

		this.scroll += (this.targetScroll - this.scroll) * (1f - MathF.Pow(1f - Settings.PopupScrollSpeed, Program.Delta * 60f));
		this.tabScroll += (this.targetTabScroll - this.tabScroll) * (1f - MathF.Pow(1f - Settings.PopupScrollSpeed, Program.Delta * 60f));

		float buttonx1 = this.bounds.x1 - 0.01f;
		float buttonx0 = buttonx1 - UI.font.Measure("set all to default", 0.03f).x - 0.02f;
		if (UI.TextButton("set all to default", new(buttonx0, this.bounds.y1 - 0.11f, buttonx1, this.bounds.y1 - 0.06f), new() { disabled = Settings.settings.Values.All(p => p.IsDefault) })) {
			foreach (Setting setting in Settings.settings.Values)
				setting.SetToDefault();
		}
		buttonx1 = buttonx0 - 0.01f;
		buttonx0 = buttonx1 - UI.font.Measure("reload from file", 0.03f).x - 0.02f;
		bool anythingModified = Settings.settings.Values.Any(p => p.IsModified);
		if (UI.TextButton("reload from file", new(buttonx0, this.bounds.y1 - 0.11f, buttonx1, this.bounds.y1 - 0.06f), new() { disabled = !anythingModified }))
			Settings.LoadConfigFile(false);
		buttonx1 = buttonx0 - 0.01f;
		buttonx0 = buttonx1 - UI.font.Measure("save to file", 0.03f).x - 0.02f;
		if (UI.TextButton("save to file", new(buttonx0, this.bounds.y1 - 0.11f, buttonx1, this.bounds.y1 - 0.06f), new() { disabled = !anythingModified })) {
			Settings.SaveConfigFile();
			Settings.LoadConfigFile(false);
		}

		Program.gl.Enable(EnableCap.ScissorTest);
		UI.ScissorRect(this.bounds.x0 + 0.009f, this.bounds.y1 - 0.2f, this.bounds.x1 - 0.0075f, this.bounds.y1 - 0.1f);
		float tabX0 = this.bounds.x0 + 0.01f - this.tabScroll;
		foreach (string tab in Settings.categories.Keys) {
			float tabButtonWidth = UI.font.Measure(tab, 0.03f).x + 0.02f;
			if (UI.TextButton(tab, new(tabX0, this.bounds.y1 - 0.17f, tabX0 + tabButtonWidth, this.bounds.y1 - 0.12f), new(tab == this.currentTab ? Themes.Text : Themes.TextDisabled) { disabled = this.isDropdownOpened })) {
				if (this.currentTab != tab)
					this.targetScroll = 0f;
				this.currentTab = tab;
			}
			tabX0 += tabButtonWidth + 0.01f;
		}
		this.maxTabScroll = tabX0 + this.tabScroll - this.bounds.x1;
		Program.gl.Disable(EnableCap.ScissorTest);

		Immediate.Color(Themes.Border);
		UI.Line(this.bounds.x0 + 0.01f, this.bounds.y1 - 0.18f, this.bounds.x1 - 0.01f, this.bounds.y1 - 0.18f);

		Program.gl.Enable(EnableCap.ScissorTest);
		UI.ScissorRect(this.bounds.x0, this.bounds.y0 + 0.01f, this.bounds.x1, this.bounds.y1 - 0.18f);

		float y = -0.19f + this.scroll;
		float nameWidth = Math.Min(0.6f, this.bounds.Width * 0.65f);

		Rect settingRect = new(this.bounds.x0 + nameWidth + 0.03f, this.bounds.y1 + y, this.bounds.x1 - 0.07f, this.bounds.y1 + y - 0.05f);
		Rect squareRect = new(settingRect.x0, settingRect.y0, settingRect.x0 + 0.05f, settingRect.y1);
		UVRect resetButtonRect = new UVRect(this.bounds.x1 - 0.06f, settingRect.y0, this.bounds.x1 - 0.01f, settingRect.y1).AtlasUV("RotateLeft");
		void GotoNextSetting() {
			y -= 0.07f;
			settingRect = new(this.bounds.x0 + nameWidth + 0.03f, this.bounds.y1 + y, this.bounds.x1 - 0.07f, this.bounds.y1 + y - 0.05f);
			squareRect = new(settingRect.x0, settingRect.y0, settingRect.x0 + 0.05f, settingRect.y1);
			resetButtonRect = new UVRect(this.bounds.x1 - 0.06f, settingRect.y0, this.bounds.x1 - 0.01f, settingRect.y1).AtlasUV("RotateLeft");
			Immediate.Color(Color.White);
		}

		Rect dropdownButtonRect = new();

		bool bg = true;
		foreach (Setting thisSetting in Settings.categories[this.currentTab]) {
			bg = !bg;
			if (bg) {
				Immediate.Color(Color.Lerp(Themes.Popup, Themes.PopupHeader, 0.5f));
				UI.FillRect(this.bounds.x0 + 0.01f, settingRect.y0 - 0.01f, this.bounds.x1 - 0.01f, settingRect.y1 + 0.01f);
			}
			bool hoveringSetting = this.isDropdownOpened == false && new Rect(this.bounds.x0 + 0.01f, settingRect.y0, this.bounds.x1 - 0.01f, settingRect.y1).Inside(Mouse.Pos);
			bool openedDropdownIsNotThis = this.openedDropdown != thisSetting && this.isDropdownOpened;
			Immediate.Color(hoveringSetting ? Themes.TextHighlight : openedDropdownIsNotThis ? Themes.TextDisabled : Themes.Text );
			font.Write(thisSetting.id, this.bounds.x0 + 0.01f, settingRect.CenterY, 0.03f, Font.Align.MiddleLeft);
			if (thisSetting is Setting<float, SliderFloatEditable> floatSlider) {
				Immediate.Color(Themes.Text);
				UI.font.Write(floatSlider.value.ToString("0.0#"), settingRect.x0, settingRect.CenterY, 0.03f, Font.Align.MiddleLeft);
				UI.Slider(settingRect with { x0 = settingRect.x0 + 0.1f }, floatSlider.editable, ref floatSlider.value, new() { disabled = this.isDropdownOpened });
			}
			else if (thisSetting is Setting<float, TextInputEditable> floatTextField) {
				if (UI.TextInput(settingRect, floatTextField.editable, new() { disabled = this.isDropdownOpened }).submitted)
					floatTextField.Set(floatTextField.editable.value, false);
			}
			else if (thisSetting is Setting<string, TextInputEditable> textField) {
				if (UI.TextInput(settingRect, textField.editable, new() { disabled = this.isDropdownOpened }).submitted)
					textField.Set(textField.editable.value, false);
			}
			else if (thisSetting is Setting<bool, Editable> boolToggle)
				UI.CheckBox(squareRect, ref boolToggle.value, new() { disabled = this.isDropdownOpened, textureColor = this.isDropdownOpened ? Themes.TextDisabled : Themes.Text });
			else if (thisSetting is Setting<Color, Editable> colorField) {
				if (UI.Button(settingRect))
					PopupManager.Add(new ColorEditPopup(colorField, c => colorField.value = c));
				Immediate.Color(colorField);
				UI.FillRect(new Rect(settingRect.x0 + 0.01f, settingRect.y0 + 0.01f, settingRect.x1 - 0.01f, settingRect.y1 - 0.01f));
			}
			else if (thisSetting is SubregionColorsSetting subregionColorsSetting) {
				if (UI.TextButton("Click to edit", settingRect, new() { disabled = this.isDropdownOpened && this.openedDropdown != thisSetting })) {
					this.isDropdownOpened = !this.isDropdownOpened;
					this.openedDropdown = this.isDropdownOpened ? thisSetting : null;
				}
				if (this.openedDropdown == thisSetting)
					dropdownButtonRect = settingRect;
			}
			else if (thisSetting.IsEnum) {
				if (UI.TextButton(thisSetting.Get(), settingRect, new(align: Font.Align.MiddleLeft) { disabled = this.isDropdownOpened && this.openedDropdown != thisSetting })) {
					this.isDropdownOpened = !this.isDropdownOpened;
					this.openedDropdown = this.isDropdownOpened ? thisSetting : null;
				}
				if (this.openedDropdown == thisSetting)
					dropdownButtonRect = settingRect;
			}
			else
				font.Write($"cannot edit from popup", settingRect.x0, settingRect.y1, 0.03f, Font.Align.TopLeft);
			bool resetDisabled = this.isDropdownOpened || !thisSetting.IsModified;
			if (UI.TextureButton(resetButtonRect, new() { disabled = resetDisabled, textureColor = resetDisabled ? Themes.TextDisabled : Themes.Text }))
				thisSetting.SetToFileValue();
			GotoNextSetting();
		}

		this.maxScroll = -(y - this.scroll) - this.bounds.y1;

		Program.gl.Disable(EnableCap.ScissorTest);

		if (this.openedDropdown != null) {
			SubregionColorsSetting? subregionColorsSetting = this.openedDropdown as SubregionColorsSetting;
			string[]? names = this.openedDropdown.IsEnum ? this.openedDropdown.GetEnumType!.GetEnumNames() : null;
			int count = names?.Length ?? subregionColorsSetting!.Value.Length + 1;
			float boxHeight = 0.06f * count + 0.01f;
			Rect dropdownRect = new(dropdownButtonRect.x0, dropdownButtonRect.y0 - boxHeight - 0.01f, dropdownButtonRect.x1, dropdownButtonRect.y0 - 0.01f);
			Immediate.Color(Themes.PopupHeader);
			UI.ButtonFillRect(dropdownRect);
			Immediate.Color(Themes.Border);
			UI.ButtonStrokeRect(dropdownRect);
			float x0 = dropdownButtonRect.x0 + 0.01f;
			float x1 = dropdownButtonRect.x1 - 0.01f;
			float yValue = dropdownButtonRect.y0 - 0.01f;
			if (names != null) {
				string setTo = "";
				foreach (string name in names) {
					if (UI.TextButton(name, new(x0, yValue - 0.06f, x1, yValue - 0.01f), new() { textColor = this.openedDropdown.Get().Equals(name) ? Themes.Text : Themes.TextDisabled }))
						setTo = name;
					yValue -= 0.06f;
				}
				if (setTo != "") {
					this.openedDropdown.Set(setTo, false);
					this.isDropdownOpened = false;
					this.openedDropdown = null;
				}
			}
			else if (subregionColorsSetting != null) {
				bool removedItem = false;
				for (int i = 0; i < count - 1; i++) {
					int index = i;
					Rect buttonRect = new(x0, yValue - 0.06f, x1 - 0.06f, yValue - 0.01f);
					if (UI.Button(buttonRect))
						PopupManager.Add(new ColorEditPopup(subregionColorsSetting.Value[index], c => { if (index < subregionColorsSetting.Value.Length) subregionColorsSetting.Value[index] = c; }));
					if (UI.TextureButton(new UVRect(x1 - 0.05f, yValue - 0.06f, x1, yValue - 0.01f).AtlasUV("Cross")) && !removedItem) {
						List<Color> newList = [];
						for (int j = 0; j < count - 1; j++) {
							if (j != index)
								newList.Add(subregionColorsSetting.Value[j]);
						}
						subregionColorsSetting.ReplaceList([.. newList]);
						i--;
						count--;
						removedItem = true;
					}
					else {
						Immediate.Color(subregionColorsSetting.Value[index]);
						UI.FillRect(new Rect(buttonRect.x0 + 0.01f, buttonRect.y0 + 0.01f, buttonRect.x1 - 0.01f, buttonRect.y1 - 0.01f));
						yValue -= 0.06f;
					}
				}
				if (UI.TextButton("Add", new(x0, yValue - 0.06f, x1, yValue - 0.01f)) && !removedItem)
					subregionColorsSetting.ReplaceList([.. subregionColorsSetting.Value, subregionColorsSetting.DefaultColors[(count - 1) % subregionColorsSetting.DefaultColors.Length]]);
			}
		}
	}

	protected void Scroll(float x, float y) {
		if (!this.isHovered || this.collapsed) return;

		if (Mouse.Pos.y < this.bounds.y1 - 0.19f) {
			this.targetScroll -= y * 0.1f;
			this.ClampScroll();
		}
		else if (Mouse.Pos.y < this.bounds.y1 - 0.12f) {
			this.targetTabScroll -= y * 0.1f;
			this.ClampTabScroll();
		}
	}

	protected void ClampScroll() {
		float trueMaxScroll = this.maxScroll + this.bounds.y0;
		if (trueMaxScroll < 0) {
			this.targetScroll = 0f;
			return;
		}
		if (this.targetScroll >= trueMaxScroll) {
			this.targetScroll = trueMaxScroll;
			if (this.scroll >= trueMaxScroll - 0.03f) {
				this.scroll = trueMaxScroll + 0.03f;
			}
		}

		if (this.targetScroll < 0) {
			this.targetScroll = 0;
			if (this.scroll < 0.03f) {
				this.scroll = -0.03f;
			}
		}
	}

	protected void ClampTabScroll() {
		if (this.maxTabScroll < 0) {
			this.targetTabScroll = 0f;
			return;
		}
		if (this.targetTabScroll >= this.maxTabScroll) {
			this.targetTabScroll = this.maxTabScroll;
			if (this.tabScroll >= this.maxTabScroll - 0.03f) {
				this.tabScroll = this.maxTabScroll + 0.03f;
			}
		}

		if (this.targetTabScroll < 0) {
			this.targetTabScroll = 0;
			if (this.tabScroll < 0.03f) {
				this.tabScroll = -0.03f;
			}
		}
	}

	public override void Accept() {} // prevent pressing Enter from closing the popup.

	public override void Close() {
		Main.Scroll -= this.Scroll;

		base.Close();
	}
}