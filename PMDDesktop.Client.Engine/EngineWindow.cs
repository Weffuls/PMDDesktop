using CSDL;
using CSDL.Input;
using CSDL.Video;
using PMDDesktop.Client.Engine.UI;
using PMDDesktop.Client.Engine.UI.Lists;

namespace PMDDesktop.Client.Engine;

public class EngineWindow : IElementParent, IDisposable
{

	internal Renderer Renderer { get; private set; }
	protected Window window;
	public ClientEngine Engine { get; private set; }
	public bool Transparent { get; private init; }
	public UIElement Root { get => rootLock.LockedElement; set => SetNewRoot(value); }
	public Rect Rect => new(window.Position, window.Size);
	private ParentLock rootLock;

	public bool Disposed { get; private set; } = false;

	internal EngineWindow(ClientEngine engine, EngineWindowCreateProperties properties, UIElement? root = null)
	{

		Engine = engine;

		window = new(properties.GetWindowCreateProperties());

		Transparent = properties.Type == EngineWindowCreateProperties.WindowType.Utility;

		Renderer = new(window)
		{
			ScaleMode = ScaleMode.Pixelart,
			Vsync = 0,
			ClearColor = Transparent ? Color.Transparent : Color.DarkGrey
		};

		Root = root ?? new LayerStack();
		if (rootLock is null)
			throw new Exception($"{nameof(rootLock)} was null after EngineWindow creation. This should not happen.");

		WatchCSDLEvents();

	}

	#region CSDL Event Watches

	private void WatchCSDLEvents()
	{

		Events.AddWatch(Event_MouseMoved);
		Events.AddWatch(Event_WindowResized);

	}

	private void UnwatchCSDLEvents()
	{

		Events.RemoveWatch(Event_MouseMoved);
		Events.RemoveWatch(Event_WindowResized);

	}

	#endregion CSDL Event Watches

	#region CSDL Events

	private bool Event_MouseMoved(object? _, ref Event @event)
	{

		if (!IsThisMyEvent(ref @event, EventType.MouseMotion))
			return false;

		return true;

	}

	private bool Event_WindowResized(object? _, ref Event @event)
	{

		if (!IsThisMyEvent(ref @event, EventType.WindowResized))
			return false;

		FPoint newSize = new(@event.Window.Data1, @event.Window.Data2);

		Root.Rect = new(FPoint.Zero, newSize);

		RequestRender();

		return true;

	}

	private bool IsThisMyEvent(ref Event @event, EventType type)
	{

		if (@event.Type != (uint)type)
			return false;

		WindowID? targetWindow = @event.Window.WindowID;

		return targetWindow == window.Id;

	}

	#endregion CSDL Events

	#region Rendering

	internal void Render()
	{

		Renderer.Clear();

		Root.Render();

		Renderer.SetClipRect(null);

#if DEBUG
		RenderDebugInfo();
#endif

		Renderer.Present();

	}

	private void RenderDebugInfo()
	{

		Renderer.ClipRect = new(Point.Zero, window.Size);
		Renderer.DrawColor = Color.Red;

		Stack<UIElement> elementStack = [];
		elementStack.Push(Root);

		while (elementStack.TryPop(out UIElement? element))
		{
			FRect rect = element.GetWindowRelativeRect();

			Renderer.RenderDebugText(rect.Position.X, rect.Position.Y, element.GetType().Name);

			if (element is IElementParent parent)
				foreach (UIElement child in parent.GetChildren())
					elementStack.Push(child);
		}

		Renderer.RenderDebugText(0.0f, window.Size.Y - 7.0f, CSDL.Timer.GetPerformanceCounter().ToString());

	}

	public void RequestRender()
	{

		Engine.RequestRender(this);

	}

	#endregion Rendering

	#region IElementParent

	IEnumerable<UIElement> IElementParent.GetChildren()
	{
		yield return Root;
	}
	EngineWindow? IElementParent.Window => this;
	Rect IElementParent.GetWindowClippingArea()
	{
		return new(Point.Zero, window.Size);
	}
	FRect IElementParent.GetWindowRelativeRect()
	{
		return new(FPoint.Zero, (FPoint)Rect.Size);
	}

	#endregion IElementParent

	#region Root Managment

	private void SetNewRoot(UIElement element)
	{
		if (rootLock != null)
		{
			rootLock.Release();
			element.Parent = null;
		}

		element.Parent = this;
		element.Rect = new(FPoint.Zero, (FPoint)window.Size);
		rootLock = new(this, element);
		rootLock.Lock();
	}

	#endregion Root Managment

	#region Disposal

	public void Dispose()
	{
		if (!Disposed)
		{

			UnwatchCSDLEvents();
			window.DestroyWindowSurface();
			window.Dispose();
			Disposed = true;

			GC.SuppressFinalize(this);

		}
	}

	#endregion Disposal

}
