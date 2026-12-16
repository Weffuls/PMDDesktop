using System.Security.Cryptography;
using PMDDesktop.Client.Engine;
using PMDDesktop.Client.Engine.UI;
using PMDDesktop.Client.Engine.UI.Lists;
using PMDDesktop.Client.Engine.UI.Wrappers;

namespace PMDDesktop.Client;

internal static class Program
{

	private static int Main(string[] args)
	{

		ClientEngine engine = new();

		CreateDemoWindow(engine, true);
		CreateDemoWindow(engine, false);

		engine.Run();

		return 0;

	}

	private static void CreateDemoWindow(ClientEngine engine, bool Horizontal)
	{

		EngineWindowCreateProperties properties = new()
		{
			Type = EngineWindowCreateProperties.WindowType.BasicResizable
		};

		SequentialList list = [
			CreateExampleAligner(Aligner.HorizontalAlignment.Left, Aligner.VerticalAlignment.Top),
			CreateExampleAligner(Aligner.HorizontalAlignment.Center, Aligner.VerticalAlignment.Center),
			CreateExampleAligner(Aligner.HorizontalAlignment.Right, Aligner.VerticalAlignment.Bottom),
			CreateExampleAligner(Aligner.HorizontalAlignment.Stretch, Aligner.VerticalAlignment.Stretch),
		];

		list.Horizontal = Horizontal;

		engine.CreateWindow(properties, list);

	}

	private static Aligner CreateExampleAligner(Aligner.HorizontalAlignment horizontal, Aligner.VerticalAlignment vertical)
	{
		Placeholder placeholder = new();
		Padder innerPadder = new(placeholder);
		Frame frame = new(innerPadder);
		Padder outerPadder = new(frame);
		return new(outerPadder, horizontal, vertical);
	}

}
