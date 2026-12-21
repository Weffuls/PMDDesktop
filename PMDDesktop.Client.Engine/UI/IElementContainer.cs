using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI;

public interface IElementParent
{

	public IEnumerable<UIElement> GetChildren();

	public EngineWindow? Window { get; }

	/// <summary>
	/// <para>Returns an area that children should not draw outside of, relative to the window, but still treat as part of itself.</para>
	/// <para>The object itself may or may not choose to draw outside of this area.</para>
	/// </summary>
	/// <remarks>This also affects things like hovers & clicks.</remarks>
	public Rect GetWindowClippingArea();

	public FRect GetWindowRelativeRect();

}
