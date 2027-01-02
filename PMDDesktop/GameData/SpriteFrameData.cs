using System.Collections.Immutable;

namespace PMDDesktop.GameData;

public record SpriteFrameData
{

	public static readonly int FRAMES_PER_SECOND = 60; // TODO: This is a guess; confirm this somehow.

	public static readonly float FRAME_LENGTH = 1.0f / FRAMES_PER_SECOND;

	/// <summary>
	/// <para>Duration to show this one sprite frame, measured in frames.</para>
	/// <para>Use FRAMES_IN_SECOND and FRAME_LENGTH to determine how long this sprite should be showed for.</para>
	/// </summary>
	public required int Duration { get; init; }
	public required DataID Tag { get; init; }
	public required byte OffsetHeadX;
	public required byte OffsetHeadY;
	public required byte OffsetBodyX;
	public required byte OffsetBodyY;
	public required byte OffsetLeftHandX;
	public required byte OffsetLeftHandY;
	public required byte OffsetRightHandX;
	public required byte OffsetRightHandY;

	public float GetDurationTime()
	{
		return FRAME_LENGTH * Duration;
	}

}
