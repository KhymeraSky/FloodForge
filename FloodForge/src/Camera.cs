using FloodForge.Droplet;
using FloodForge.Popups;
using FloodForge.World;

namespace FloodForge;

public static class Camera {
	public static bool HasSwitched { get; private set; } = true;
	private static Vector2 localOrigin;
	public static Vector2 Offset { get; private set; }
	private static Vector2 lastNormalCameraOffset = Vector2.Zero;
	private static bool panning = false;
	private static bool panningBlocked = false;
	private static Vector2 panTarget = Vector2.Zero;
	private static Vector2 panStartOffset = Vector2.Zero;
	private static Vector2 panStartMouse = Vector2.Zero;
	public static float Scale { get; private set; } = 32f;
	private static float scaleTarget = 32f;
	private static Rect Bounds;
	public static Vector2 worldMouse { get; private set; }
	public static Room? highlightRoom { get; private set; }

	public static void Translate(Vector2 translation) {
		panTarget += translation * Scale;
	}

	public static void PrepareSwitchToRelative(Vector2 newOrigin) {
		localOrigin = newOrigin;
		HasSwitched = false;
	}

	public static void SwitchToRelative() {
		if (Settings.DropletKeepRelativePosition) {
			Offset -= localOrigin;
			panTarget -= localOrigin;
			panStartOffset -= localOrigin;
			panStartMouse -= localOrigin;
		}
		else {
			Offset = Vector2.Zero;
			panTarget = Vector2.Zero;
			panStartOffset = Vector2.Zero;
			panStartMouse = Vector2.Zero;
		}
		panning = false;
		HasSwitched = true;
	}

	public static void SwitchToGlobal() {
		if (Settings.DropletKeepRelativePosition) {
			Offset += localOrigin;
			panTarget += localOrigin;
			panStartOffset += localOrigin;
			panStartMouse += localOrigin;
		}
		else {
			Offset = localOrigin;
			panTarget = localOrigin;
			panStartOffset = Vector2.Zero;
			panStartMouse = Vector2.Zero;
		}
		panning = false;
		localOrigin = Vector2.Zero;
	}

	public static bool CullTest(float x0, float y0, float x1, float y1) => x0 < Bounds.x1 && x1 > Bounds.x0 && y0 < Bounds.y1 && y1 > Bounds.y0;

	public static bool CullTest(Rect bounds) => CullTest(bounds.x0, bounds.y0, bounds.x1, bounds.y1);

	public static void InitDraw() {
		Bounds = new Rect(Offset - Main.screenBounds * Scale, Offset + Main.screenBounds * Scale);
		Profiler.Debug.AddProfilerMessage($"camScale: {Scale}; camPos: x={Offset.x},y={Offset.y};");

		Immediate.LoadIdentity();
		Immediate.Ortho(Offset.x, Offset.y, Scale * Main.screenBounds.x, Scale * Main.screenBounds.y);
	}

	public static void UpdateCamera() {
		bool isHoveringPopup = PopupManager.Windows.Any(x => x.InteractBounds().Inside(Mouse.Pos));

		// LATER: Refactor into new UI system with ScrollArea
		float scrollY = -Mouse.Scroll;
		if (isHoveringPopup)
			scrollY = 0f;
		if (scrollY < -10f)
			scrollY = -10f;
		float zoom = MathF.Pow(1.25f, scrollY);
		if (MathF.Abs(zoom - 1f) > 0.1f)
			highlightRoom = null;
		if (float.IsNaN(Offset.x) || float.IsNaN(Offset.y)) {
			Offset = lastNormalCameraOffset;
			panTarget = lastNormalCameraOffset;
			panStartOffset = lastNormalCameraOffset;
			panStartMouse = lastNormalCameraOffset;
		}
		else
			lastNormalCameraOffset = Offset;
		Vector2 previousWorldMouse = Mouse.Pos * Scale + Offset;
		scaleTarget *= zoom;
		if(!Input.ModifiersPressed(Input.Modifier.Alt)) {
			if (Main.mode == Main.Mode.Droplet)
				scaleTarget = Mathf.Clamp(scaleTarget, 2.5f, MathF.Max(DropletWindow.LoadedRoom.width, DropletWindow.LoadedRoom.height));
			else
				scaleTarget = Math.Min(scaleTarget, 500000f);
		}
		Scale += (scaleTarget - Scale) * (1f - MathF.Pow(1f - Settings.CameraZoomSpeed, Program.Delta * 60f));
		worldMouse = Mouse.Pos * Scale + Offset;

		if (highlightRoom == null) {// figure out why this exists
			Offset += previousWorldMouse - worldMouse;
			panTarget += previousWorldMouse - worldMouse;
		}

		if (Mouse.Middle) {
			highlightRoom = null;
			if (!panningBlocked && !panning) {
				if (isHoveringPopup)
					panningBlocked = true;

				if (!panningBlocked) {
					panStartOffset = Offset;
					panStartMouse = Main.GlobalMouse;
					panning = true;
				}
			}

			if (panning && !panningBlocked) {
				panTarget = panStartOffset + Scale * (panStartMouse - Main.GlobalMouse);
			}
		}
		else {
			panning = false;
			panningBlocked = false;
		}

		// add room pan constraints

		Offset += (panTarget - Offset) * (1f - MathF.Pow(1f - Settings.CameraPanSpeed, Program.Delta * 60f));
	}

	public static void FocusCameraOn(Room room) {
		Vector2 focus = room.Position + new Vector2(room.width / 2f, room.height / -2f);
		panTarget = focus;
		scaleTarget = MathF.Max(room.width, room.height * 1.1f) / 2f + 8f;
		highlightRoom = room;
	}

	public static void Reset() {
		Offset = Vector2.Zero;
		lastNormalCameraOffset = Vector2.Zero;
		panning = false;
		panningBlocked = false;
		panTarget = Vector2.Zero;
		panStartOffset = Vector2.Zero;
		panStartMouse = Vector2.Zero;
		Scale = 32f;
		scaleTarget = 32f;
	}
}