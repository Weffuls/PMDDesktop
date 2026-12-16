using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI.Wrappers;

public class Padder(UIElement initalElement) : Wrapper(initalElement)
{

	private bool isBatchingChanges;

	public int Left
	{
		get;
		set
		{

			if (value < 0)
				throw new InvalidOperationException($"\"{nameof(Left)}\" of {this} cannot be set under 0. It was set to {value}.");

			if (value == field)
				return;

			field = value;

			if (!isBatchingChanges)
				UpdateRects();

		}
	} = 1;
	public int Right
	{
		get;
		set
		{

			if (value < 0)
				throw new InvalidOperationException($"\"{nameof(Right)}\" of {this} cannot be set under 0. It was set to {value}.");

			if (value == field)
				return;

			field = value;

			if (!isBatchingChanges)
				UpdateRects();

		}
	} = 1;
	public int Top
	{
		get;
		set
		{

			if (value < 0)
				throw new InvalidOperationException($"\"{nameof(Top)}\" of {this} cannot be set under 0. It was set to {value}.");

			if (value == field)
				return;

			field = value;

			if (!isBatchingChanges)
				UpdateRects();

		}
	} = 1;
	public int Bottom
	{
		get;
		set
		{

			if (value < 0)
				throw new InvalidOperationException($"\"{nameof(Bottom)}\" of {this} cannot be set under 0. It was set to {value}.");

			if (value == field)
				return;

			field = value;

			if (!isBatchingChanges)
				UpdateRects();

		}
	} = 1;

	public void SetPadding(int allPadding)
	{
		SetPadding(allPadding, allPadding, allPadding, allPadding);
	}

	public void SetPadding(int left, int right, int top, int bottom)
	{
		isBatchingChanges = true;

		Left = left;
		Right = right;
		Top = top;
		Bottom = bottom;

		isBatchingChanges = false;

		UpdateRects();
	}

	private void UpdateRects()
	{
		UpdatePreferredSize();
		UpdateContainedRect();
	}

	protected override Rect CalculateContainedRect()
	{
		return new Rect(new Point(Left, Top), Rect.Size - new Point(Left + Right, Top + Bottom));
	}

	protected override Point CalculatePreferredSize()
	{
		Point contained = ContainedElement.PreferredSize;
		return new(contained.X + Left + Right, contained.Y + Top + Bottom);
	}

}
