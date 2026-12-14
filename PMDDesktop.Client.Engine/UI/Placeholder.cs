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

		Rect rect = GetWindowRelativeRect();

		FPoint topLeft = (FPoint)rect.Position;
		FPoint topRight = (FPoint)(rect.Position + new Point(rect.W - 1, 0));
		FPoint bottomRight = (FPoint)(rect.Position + rect.Size - Point.One);
		FPoint bottomLeft = (FPoint)(rect.Position + new Point(0, rect.H - 1));

		renderer.RenderLine(new(topLeft, bottomRight));
		renderer.RenderLine(new(topRight, bottomLeft));

	}

}
