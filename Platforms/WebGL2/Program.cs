using System.Runtime.Versioning;
using GameProject;
using MonoGame.Runtime.Browser.WebGL2;

[assembly: SupportedOSPlatform("browser")]

// The page can raise a keyboard and the canvas can't, so the join code's field gets mirrored
// onto a real input.
TextEntry.Host = new BrowserTextEntry();

await BrowserGame.RunAsync(new GameRoot());
