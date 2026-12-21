using CSDL;
using PMDDesktop.Client.Engine.UI;

namespace PMDDesktop.Client.Engine;

public sealed class ClientEngine
{

	public enum EngineState { Updating, Rendering, Destroying, Exiting }
	public EngineState State = EngineState.Updating;
	public float PixelArtScale { get; set; } = 3;
	private Queue<EngineWindow> renderQueue = [];

	static ClientEngine()
	{

		// ily wayland but not having a set position means we gotta use x11
		if (OperatingSystem.IsLinux())
			Hints.VideoDriver.Set("x11");

		Hints.RenderDriver.Set("opengl");

	}

	public ClientEngine()
	{

	}

	public EngineWindow CreateWindow(EngineWindowCreateProperties properties, UIElement? rootElement = null)
	{

		EngineWindow newWindow = new(this, properties, rootElement);

		return newWindow;

	}

	public void Run()
	{

		while (true)
		{

			State = EngineState.Updating;
			Events.Wait(out Event _);
			Events.PollAll();


			State = EngineState.Rendering;
			while (renderQueue.TryDequeue(out EngineWindow? renderWindow))
				if (!renderWindow.Disposed)
					renderWindow.Render();

		}

	}

	internal void RequestRender(EngineWindow window)
	{

		if (State != EngineState.Updating)
			throw new InvalidOperationException($"{window} requested a render while {nameof(State)} was {nameof(EngineState.Updating)}! This could result in an infinite loop, so it is forbidden!");

		if (!renderQueue.Contains(window))
			renderQueue.Enqueue(window);

	}

}
