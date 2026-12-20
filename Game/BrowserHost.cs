#if BROWSER
#nullable enable
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace GameProject {
    /// <summary>
    /// What the game asks of the page it runs in. Every function here is defined by the script
    /// in `index.html`.
    /// </summary>
    [SupportedOSPlatform("browser")]
    public static partial class BrowserHost {
        /// <summary>Device pixels the browser packs into a CSS pixel.</summary>
        [JSImport("globalThis.utttUiScale")]
        public static partial double UiScale();

        /// <summary>How much of the canvas a soft keyboard hasn't covered, in CSS pixels.</summary>
        [JSImport("globalThis.utttVisibleHeight")]
        public static partial double VisibleHeight();

        [JSImport("globalThis.utttTextEntryShow")]
        public static partial void TextEntryShow(double x, double y, double width, double height, string text, int maxLength);

        [JSImport("globalThis.utttTextEntryHide")]
        public static partial void TextEntryHide();

        /// <summary>Whether the field has focus, whether the go key was pressed since the last
        /// read, then the field's value.</summary>
        [JSImport("globalThis.utttTextEntryRead")]
        public static partial string? TextEntryRead();
    }
}
#endif
