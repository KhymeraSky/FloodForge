using static FloodForge.UI;
using static FloodForge.Settings;

namespace FloodForge.Popups;

public class FloodforgeConfigPopup : Popup {
	protected float scroll;
	protected float targetScroll;
	protected float maxScroll;
	protected bool isDropdownOpened;
	protected Setting? openedDropdown;

	public FloodforgeConfigPopup() {
		this.popupTitle = "Floodforge Settings - assets/settings.cfg";
		this.bounds = Rect.FromSize(new(-0.6f, -0.5f), new(1.2f, 1f));
	}

	public override void Open() {
		Main.Scroll += this.Scroll;
	}

	// REVIEW - the cursor overrides behave weirdly for some reason
	public override void Draw() {
		base.Draw();

		if (this.collapsed)
			return;

		Program.gl.Enable(EnableCap.ScissorTest);
		UI.ScissorRect(this.bounds.x0, this.bounds.y0 + 0.01f, this.bounds.x1, this.bounds.y1 - 0.05f);

		this.scroll += (this.targetScroll - this.scroll) * (1f - MathF.Pow(1f - Settings.PopupScrollSpeed, Program.Delta * 60f));

		float y = -0.06f + this.scroll;
		float nameWidth = Math.Min(0.6f, this.bounds.Width * 0.65f);

		Rect settingRect = new(this.bounds.x0 + nameWidth + 0.03f, this.bounds.y1 + y, this.bounds.x1 - 0.07f, this.bounds.y1 + y - 0.05f);
		Rect squareRect;
		UVRect resetButtonRect;
		void GotoNextSetting() {
			y -= 0.07f;
			settingRect = new(this.bounds.x0 + nameWidth + 0.03f, this.bounds.y1 + y, this.bounds.x1 - 0.07f, this.bounds.y1 + y - 0.05f);
			squareRect = new(settingRect.x0, settingRect.y0, settingRect.x0 + 0.05f, settingRect.y1);
			resetButtonRect = new UVRect(this.bounds.x1 - 0.06f, settingRect.y0, this.bounds.x1 - 0.01f, settingRect.y1).AtlasUV("RotateLeft");
			Immediate.Color(Color.White);
		}

		Immediate.Color(Themes.TextWarn);
		font.Write("NOTE: Settings can't currently be saved.", this.bounds.x0 + 0.01f, settingRect.y1, 0.03f, Font.Align.TopLeft);
		Immediate.Color(Themes.Text);

		if (UI.TextButton("set all to default", new(this.bounds.x1 - (UI.font.Measure("set all to default", 0.03f).x + 0.03f), settingRect.y0, this.bounds.x1 - 0.01f, settingRect.y1), new(align: Font.Align.MiddleCenter) { disabled = Settings.settings.Values.All(p => p.IsDefault) })) {
			foreach (Setting setting in Settings.settings.Values)
				setting.SetToDefault();
		}

		Rect dropdownButtonRect = new();

		foreach (KeyValuePair<string, Setting> settingsKeyPair in Settings.settings) {
			GotoNextSetting();
			Setting thisSetting = settingsKeyPair.Value;
			Immediate.Color(this.isDropdownOpened == false || this.openedDropdown == thisSetting ? Themes.Text : Themes.TextDisabled);
			font.Write(thisSetting.id, this.bounds.x0 + 0.01f, settingRect.y1, 0.03f, Font.Align.TopLeft);
			if (thisSetting is Setting<float, SliderFloatEditable> floatSlider)
				UI.Slider(settingRect, floatSlider.editable, ref floatSlider.value, new() { disabled = this.isDropdownOpened });
			else if (thisSetting is Setting<float, TextInputEditable> floatTextField) {
				if (UI.TextInput(settingRect, floatTextField.editable, new() { disabled = this.isDropdownOpened }).submitted)
					floatTextField.Set(floatTextField.editable.value);
			}
			else if (thisSetting is Setting<string, TextInputEditable> textField) {
				if (UI.TextInput(settingRect, textField.editable, new() { disabled = this.isDropdownOpened }).submitted)
					textField.Set(textField.editable.value);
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
			bool resetDisabled = this.isDropdownOpened || thisSetting.IsDefault;
			if (UI.TextureButton(resetButtonRect, new() { disabled = resetDisabled, textureColor = resetDisabled ? Themes.TextDisabled : Themes.Text })) {
				thisSetting.SetToDefault();
			}
		}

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
					this.openedDropdown.Set(setTo);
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

		GotoNextSetting();
		this.maxScroll = -(y - this.scroll) - this.bounds.y1;
	}

	protected void Scroll(float x, float y) {
		if (!this.isHovered || this.collapsed) return;

		this.targetScroll -= y * 0.1f;
		this.ClampScroll();
	}

	protected void ClampScroll() {
		float trueMaxScroll = this.maxScroll + this.bounds.y0;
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

	public override void Close() {
		Main.Scroll -= this.Scroll;

		base.Close();
	}
}