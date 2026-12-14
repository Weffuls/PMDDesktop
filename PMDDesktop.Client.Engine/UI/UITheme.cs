using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI;

public class UITheme()
{

	public static UITheme CreateLightTheme()
	{

		return new()
		{
			Background = Color.Black,
			Border = Color.Black,
			Button = new(0, 0, 255),
			ButtonClicked = new(0, 0, 127),
			ButtonHovered = new(0, 127, 255),
			Text = Color.Black,
		};

	}

	public static UITheme CreateDarkTheme()
	{

		return new()
		{
			Background = Color.Black,
			Border = Color.White,
			Button = new(0, 0, 255),
			ButtonClicked = new(0, 0, 127),
			ButtonHovered = new(0, 127, 255),
			Text = Color.White,
		};

	}

	required public Color Background { get; set; }
	required public Color Border { get; set; }
	required public Color Button { get; set; }
	required public Color ButtonClicked { get; set; }
	required public Color ButtonHovered { get; set; }
	required public Color Text { get; set; }

}