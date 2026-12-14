using System.Security.Cryptography;
using PMDDesktop.Client.Engine;
using PMDDesktop.Client.Engine.UI;
using PMDDesktop.Client.Engine.UI.Lists;

namespace PMDDesktop.Client;

internal static class Program
{

	private static int Main(string[] args)
	{

		ClientEngine engine = new();

		CreateDemoWindow(engine);
		CreateDemoWindow(engine);

		engine.Run();

		return 0;

	}

	private static void CreateDemoWindow(ClientEngine engine)
	{

		EngineWindowCreateProperties properties = new()
		{
			Type = EngineWindowCreateProperties.WindowType.BasicResizable
		};

		EngineWindow window = engine.CreateWindow(properties);

		if (window.Root is LayerStack stack)
		{

			stack.Add(new ButtonFrame(new Placeholder()));

		}

	}

}
