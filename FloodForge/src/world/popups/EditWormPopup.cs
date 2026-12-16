using FloodForge.History;
using FloodForge.Popups;
using Stride.Core.Extensions;

namespace FloodForge.World;

public class EditWormPopup : Popup {
	protected GarbageWormDen relevantDen;
	protected EditCreaturesPopup parentPopup;
	private string hoverText = "";

	public EditWormPopup(GarbageWormDen den, EditCreaturesPopup parentPopup) {
		this.relevantDen = den;
		this.parentPopup = parentPopup;

		this.bounds = new(-0.25f, -0.2f, 0.25f, 0.2f);
	}

	public override void Draw() {
		base.Draw();

		if (this.collapsed)
			return;

		this.hoverText = "";
		string currentWormType = this.relevantDen.type;
		string[] garbageWormTypes = Mods.garbageWormTypes.Contains(currentWormType, StringComparer.InvariantCultureIgnoreCase) ? [.. Mods.garbageWormTypes] : [.. Mods.garbageWormTypes, currentWormType];
		float buttonSize = 0.1f;
		float sidePadding = 0.04f;
		int totalCount = garbageWormTypes.Length;
		int countPerRow = Math.Min(totalCount, Mathf.FloorToInt((this.bounds.Width - (sidePadding * 2f)) / buttonSize));
		int rows = Mathf.CeilToInt(totalCount / (float)countPerRow);
		float initialX = this.bounds.CenterX - buttonSize * ((countPerRow + (countPerRow - 1) * 0.01f) / 2f);
		float initialY = this.bounds.CenterY + buttonSize * ((rows + (rows - 1) * 0.02f) / 2f);
		int index = 0;
		for (int y = 0; y < rows; y++) {
			for (int x = 0; x < countPerRow && index < garbageWormTypes.Length; x++) {
				string wormToDraw = garbageWormTypes[index];
				Texture texture = Mods.GetCreatureTexture(wormToDraw);
				float xPos = initialX + (buttonSize + 0.01f) * x;
				float yPos = initialY + (buttonSize + 0.02f) * y;
				bool isSelected = currentWormType.Equals(wormToDraw, StringComparison.InvariantCultureIgnoreCase);
				UI.ButtonResponse response = UI.TextureButton(new UVRect(xPos, yPos - buttonSize, xPos + buttonSize, yPos), new(texture, isSelected ? Color.White : Themes.TextDisabled));
				if (response.clicked && !isSelected)
					WorldWindow.worldHistory.Apply(new VariableChange<string>(currentWormType, wormToDraw, s => { this.relevantDen.type = s; this.parentPopup.RebuildSettings(); }));
				if (response.hovered)
					this.hoverText = wormToDraw;
				index++;
			}
		}

		if (!this.hoverText.IsNullOrEmpty() && this.isHovered) {
			float width = UI.font.Measure(this.hoverText, 0.04f).x + 0.02f;
			Rect rect = Rect.FromSize(Mouse.X, Mouse.Y, width, 0.06f);
			Immediate.Color(Themes.Popup);
			UI.FillRect(rect);
			Immediate.Color(Themes.Border);
			UI.StrokeRect(rect);
			Immediate.Color(Themes.Text);
			UI.font.Write(this.hoverText, Mouse.X + 0.01f, Mouse.Y + 0.03f, 0.04f, Font.Align.MiddleLeft);
		}
	}
}