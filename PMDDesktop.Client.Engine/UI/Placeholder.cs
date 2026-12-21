using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI;

/// <summary>
/// Basic "placeholder" element. Always requests a set size, and displays info about the actual size.
/// </summary>
public class Placeholder : UIElement
{

	public Placeholder(int x = 40, int y = 40)
	{

		PreferredSize = new(x, y);

	}

	public Placeholder(Point size)
	{

		PreferredSize = size;

	}

	protected override void RenderSelf(Renderer renderer)
	{

		renderer.DrawColor = Color.Yellow;

		FRect rect = GetWindowRelativeRect();

		FPoint topLeft = rect.Position;
		FPoint topRight = rect.Position + new FPoint(rect.W - 1.0f, 0.0f);
		FPoint bottomRight = rect.Position + rect.Size - FPoint.One;
		FPoint bottomLeft = rect.Position + new FPoint(0.0f, rect.H - 1.0f);

		renderer.RenderLine(new(topLeft, bottomRight));
		renderer.RenderLine(new(topRight, bottomLeft));

	}

}
