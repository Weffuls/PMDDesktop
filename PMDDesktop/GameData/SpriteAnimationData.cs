using System.Collections.Immutable;

namespace PMDDesktop.GameData;

public record SpriteAnimationData
{

	public required int FrameWidth { get; init; }
	public required int FrameHeight { get; init; }
	public required ImmutableArray<SpriteFrameData> FrameData { get; init; }

}