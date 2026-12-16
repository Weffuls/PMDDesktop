using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI.Wrappers;

public class ButtonFrame : Frame
{

	public ButtonFrame(UIElement initalElement) : base(initalElement)
	{

		PrimaryActivated += OnActivated;

	}

	private void OnActivated()
	{
		Console.WriteLine($"{this} was activated");
	}

	protected override void RenderSelf(Renderer renderer)
	{

		base.RenderSelf(renderer);

	}

}
