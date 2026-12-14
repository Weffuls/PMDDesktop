using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI;

public abstract class UIElement
{

	#region Events

	public event Action? HoverStart;
	public event Action? HoverEnd;

	public event Action<int>? ClickStart;
	public event Action<int>? ClickEnd;
	public event Action<int>? ClickCompleted;

	public event Action? FocusStart;
	public event Action? FocusEnd;

	public event Action? PrimaryActivated;
	public event Action? ContextActivated;

	public event Action<char>? WriteChar;

	public event Action<IElementParent?>? ParentChanged;
	public event Action? Resized;
	public event Action? PreferredSizeChanged;

	#endregion

	#region States

	public bool IsHovered { get; private set; }
	public bool IsClicked { get; private set; }
	public bool IsFocused { get; private set; }

	#endregion

	#region Options

	public bool CanGetFocused { get; protected set; }

	#endregion

	public IElementParent? Parent
	{
		get;
		internal set
		{
			if (field == value)
				return;

			if (value is null == field is null)
				throw new InvalidOperationException($"You cannot directly change the parent of {this} without unparenting first. Please set {field} to {null} before setting {value}.");

			field = value;

			ParentChanged?.Invoke(value);
		}
	}

	public EngineWindow? Window { get => Parent?.Window; }

	protected UIElement()
	{
		Resized += OnResize;
	}

	#region Rect & Sizing

	public Rect Rect
	{
		get;
		internal set
		{
			if (field == value)
				return;
			field = value;
			Resized?.Invoke();
		}
	}

	private void OnResize()
	{
		if (Window is not null)
			RequestRender();
	}

	public Point PreferredSize
	{
		get;
		protected set
		{
			if (field == value)
				return;
			field = value;
			PreferredSizeChanged?.Invoke();
		}
	}

	public Rect GetWindowRelativeRect()
	{

		if (Parent is null)
			throw new NullReferenceException($"Cannot {nameof(GetWindowClippingArea)} when {this}'s {nameof(Window)} is null!");

		return Rect + new Rect(Parent.GetWindowRelativeRect().Position, Point.Zero);

	}

	public Rect GetWindowClippingArea()
	{

		if (Parent is null)
			throw new NullReferenceException($"Cannot {nameof(GetWindowClippingArea)} when {this}'s {nameof(Window)} is null!");

		return Parent.GetWindowClippingArea();

	}

	#endregion Rect & Sizing

	#region Rendering

	internal void Render()
	{

		if (Window is null)
			throw new NullReferenceException($"Cannot render when {this}'s {nameof(Window)} is null!");
		Renderer renderer = Window.Renderer;

		Rect windowRect = GetWindowRelativeRect();
		Rect clippingRect = GetWindowClippingArea();

		// Pre-render setup
		bool canDraw = Rect.GetRectIntersection(windowRect, clippingRect, out Rect finalClippingArea);

		if (!canDraw)
			return;

		renderer.ClipRect = finalClippingArea;

		RenderSelf(renderer);

		// Post-render fixups
		// Debugging purposes. Should be removed later.
		renderer.DrawColor = Color.White;
		//renderer.RenderDebugText(windowRect.X, windowRect.Y, GetType().Name);

	}

	protected abstract void RenderSelf(Renderer renderer);

	#endregion Rendering

	public void RequestRender()
	{

		if (Window is EngineWindow window)
			window.RequestRender();
		else
			throw new NullReferenceException($"Can't {nameof(RequestRender)} for {this} because {nameof(Window)} is null!");

	}

}
