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
	protected Texture renderTexture;
	public ClientEngine Engine { get; private set; }
	public bool Transparent { get; private init; }
	public UIElement Root { get => rootLock.LockedElement; set => SetNewRoot(value); }
	public FRect Rect => new((FPoint)window.Position / Engine.Scale, (FPoint)window.Size / Engine.Scale);
	private ParentLock rootLock;

	public bool Disposed { get; private set; } = false;

	internal EngineWindow(ClientEngine engine, EngineWindowCreateProperties properties, UIElement? root = null)
	{

		Engine = engine;

		window = new(properties.GetWindowCreateProperties());

		Transparent = properties.Type == EngineWindowCreateProperties.WindowType.Utility;

		Renderer = new(window)
		{
			ScaleMode = ScaleMode.Nearest,
			Vsync = 0,
			ClearColor = Transparent ? Color.Transparent : Color.DarkGrey
		};

		CreateRenderTexture(CalculateRenderTextureSize(window.Size));
		if (renderTexture is null)
			throw new Exception($"{nameof(renderTexture)} was null after EngineWindow creation. This should not happen.");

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

		Point newSize = CalculateRenderTextureSize(new(@event.Window.Data1, @event.Window.Data2));

		Root.Rect = new(Point.Zero, newSize);

		CreateRenderTexture(newSize);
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

	/// <summary>
	/// <para>This function sets <see cref="renderTexture"/> to a new texture, and makes sure its big enough for the window.</para>
	/// <para>It does not create a new renderTexture whenever the current texture already matches the size of the required texture, it will discard the old <see cref="renderTexture"/> if needed.</para>
	/// </summary>
	private bool CreateRenderTexture(Point size)
	{

		if (renderTexture != null)
		{

			Point currentSize = GetRenderTextureSize();

			if (currentSize == size)
				return false;

			renderTexture.Dispose();

		}

		renderTexture = Renderer.CreateTexture(PixelFormat.RGBA4444, TextureAccess.Target, size.X, size.Y);

		return true;

	}

	public Point GetRenderTextureSize()
	{
		// There has to be a better way, but .Size returns FPoint for some reason...
		return new((int)renderTexture.Properties.Width.Get(), (int)renderTexture.Properties.Height.Get());
	}

	/// <summary>
	/// <para>Figures out what the best size for <see cref="renderTexture"/> would be and returns it.</para>
	/// </summary>
	private Point CalculateRenderTextureSize(Point windowSize)
	{

		return windowSize / Engine.Scale;

	}

	internal void Render()
	{

		Renderer.SetTarget(renderTexture);

		Renderer.Clear();

		Root.Render();

		Renderer.SetTarget(null);
		Renderer.SetClipRect(null);

		Renderer.Clear();

		FPoint renderSize = (FPoint)GetRenderTextureSize() * Engine.Scale;
		FPoint renderOffset = (FPoint)((window.Size - new Point((int)renderSize.X, (int)renderSize.Y)) / 2);
		Renderer.RenderTexture(renderTexture, new FRect(FPoint.Zero, renderTexture.Size), new FRect(renderOffset, renderSize));

#if DEBUG
		RenderDebugInfo(renderOffset);
#endif

		Renderer.Present();

	}

	private void RenderDebugInfo(FPoint renderOffset)
	{

		Renderer.ClipRect = new(Point.Zero, window.Size);
		Renderer.DrawColor = Color.Red;

		Stack<UIElement> elementStack = [];
		elementStack.Push(Root);

		while (elementStack.TryPop(out UIElement? element))
		{
			Rect rect = element.GetWindowRelativeRect();
			Point truePoint = rect.Position * Engine.Scale;

			Renderer.RenderDebugText(truePoint.X + renderOffset.X, truePoint.Y + renderOffset.Y, element.GetType().Name);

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
		return new(Point.Zero, GetRenderTextureSize());
	}
	Rect IElementParent.GetWindowRelativeRect()
	{
		return new(Point.Zero, GetRenderTextureSize());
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
		element.Rect = new(Point.Zero, GetRenderTextureSize());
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
			renderTexture?.Dispose();
			window.DestroyWindowSurface();
			window.Dispose();
			Disposed = true;

			GC.SuppressFinalize(this);

		}
	}

	#endregion Disposal

}
