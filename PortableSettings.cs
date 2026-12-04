using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EditClipboardContents
{
    internal sealed class PortableSettings
    {
        private static readonly string SettingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EditClipboardContents.settings.xml");
        private static PortableSettings? _default;

        public bool RememberWindowPlacement { get; set; } = true;
        public Point WindowLocation { get; set; } = Point.Empty;
        public Size WindowSize { get; set; } = Size.Empty;
        public FormWindowState WindowState { get; set; } = FormWindowState.Normal;

        public static PortableSettings Default => _default ??= Load();

        public static PortableSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    XDocument doc = XDocument.Load(SettingsPath);
                    XElement? root = doc.Root;
                    if (root != null)
                    {
                        return new PortableSettings
                        {
                            RememberWindowPlacement = (bool?)root.Element("RememberWindowPlacement") ?? true,
                            WindowLocation = new Point(
                                (int?)root.Element("WindowLocationX") ?? 0,
                                (int?)root.Element("WindowLocationY") ?? 0),
                            WindowSize = new Size(
                                (int?)root.Element("WindowWidth") ?? 0,
                                (int?)root.Element("WindowHeight") ?? 0),
                            WindowState = Enum.TryParse((string?)root.Element("WindowState"), out FormWindowState windowState)
                                ? windowState
                                : FormWindowState.Normal,
                        };
                    }
                }
            }
            catch
            {
            }

            return new PortableSettings();
        }

        public void Save()
        {
            try
            {
                XDocument doc = new XDocument(new XElement("Settings",
                    new XElement("RememberWindowPlacement", RememberWindowPlacement),
                    new XElement("WindowLocationX", WindowLocation.X),
                    new XElement("WindowLocationY", WindowLocation.Y),
                    new XElement("WindowWidth", WindowSize.Width),
                    new XElement("WindowHeight", WindowSize.Height),
                    new XElement("WindowState", WindowState.ToString())
                ));
                doc.Save(SettingsPath);
            }
            catch
            {
            }
        }
    }
}
