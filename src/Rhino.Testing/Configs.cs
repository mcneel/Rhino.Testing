using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using System.Reflection;
using System.Collections.Generic;

namespace Rhino.Testing
{
    /// <summary>
    /// Settings for the tests, read from Rhino.Testing.Configs.xml next to Rhino.Testing.dll.
    /// </summary>
    [Serializable]
    [XmlRoot("Settings")]
    public sealed class Configs
    {
        /// <summary>
        /// Reads your own settings from an xml file.
        /// </summary>
        /// <typeparam name="T">Your settings class</typeparam>
        /// <param name="settingsFile">Path of the xml file</param>
        public static T Deserialize<T>(string settingsFile) => Deserialize<T>(new XmlSerializer(typeof(T)), settingsFile);

        /// <summary>
        /// Reads your own settings from an xml file, using your own serializer.
        /// </summary>
        /// <typeparam name="T">Your settings class</typeparam>
        /// <param name="serializer">Serializer for your settings class</param>
        /// <param name="settingsFile">Path of the xml file</param>
        public static T Deserialize<T>(XmlSerializer serializer, string settingsFile)
        {
            if (serializer is null)
            {
                throw new ArgumentNullException(nameof(serializer));
            }

#pragma warning disable IDE0090 // Use 'new(...)'
            using FileStream fstream = new FileStream(settingsFile, FileMode.Open);
            using XmlReader reader = XmlReader.Create(fstream);
            return (T)serializer.Deserialize(reader);
#pragma warning restore IDE0090 // Use 'new(...)'
        }

        /// <summary>
        /// The settings in use.
        /// </summary>
        public static Configs Current { get; } = new Configs();

        /// <summary>
        /// Where Rhino is: its System folder on Windows, or the Rhino app on macOS. Leave empty to use an installed Rhino.
        /// </summary>
        [XmlElement("RhinoSystemDirectory")]
        public string RhinoSystemDir { get; set; } = string.Empty;

        /// <summary>
        /// Loads Eto. Off by default. Has no effect on macOS.
        /// </summary>
        [XmlElement]
        public bool LoadEto { get; set; } = false;

        /// <summary>
        /// Loads the Rhino render tools (RDK). Off by default. Has no effect on macOS.
        /// </summary>
        [XmlElement]
        public bool LoadRDK { get; set; } = false;

        /// <summary>
        /// Creates an empty document when Rhino loads. On by default. Has no effect on macOS.
        /// </summary>
        [XmlElement]
        public bool CreateRhinoDoc { get; set; } = true;

        /// <summary>
        /// Creates an active view when Rhino loads. On by default. Has no effect on macOS.
        /// </summary>
        [XmlElement]
        public bool CreateRhinoView { get; set; } = true;

        /// <summary>
        /// Loads the older IronPython plugin. Off by default.
        /// </summary>
        [XmlElement]
        public bool LoadLegacyIronPython { get; set; } = false;

        /// <summary>
        /// Loads Grasshopper. Off by default.
        /// </summary>
        [XmlElement]
        public bool LoadGrasshopper { get; set; } = false;

        /// <summary>
        /// Loads Grasshopper 2. Off by default.
        /// </summary>
        [XmlElement]
        public bool LoadGrasshopper2 { get; set; } = false;

        /// <summary>
        /// Creates Rhino's main window, hidden, instead of running without one. Windows only.
        /// </summary>
        [XmlElement]
        public bool WindowedRhino { get; set; } = false;

        /// <summary>
        /// Rhino plugins to load.
        /// </summary>
        [XmlArray("LoadPlugins")]
        [XmlArrayItem("Plugin")]
#pragma warning disable CA1002 // Do not expose generic lists
#pragma warning disable CA2227 // Collection properties should be read only
        public List<PluginConfigs> LoadPlugins { get; set; } = new List<PluginConfigs>();
#pragma warning restore CA2227 // Collection properties should be read only
#pragma warning restore CA1002 // Do not expose generic lists

        /// <summary>
        /// Folder of the settings file.
        /// </summary>
        [XmlIgnore]
        public string SettingsDir { get; } = string.Empty;

        /// <summary>
        /// Full path of the settings file.
        /// </summary>
        [XmlIgnore]
        public string SettingsFile { get; } = string.Empty;

        /// <summary>
        /// Creates settings with the default values.
        /// </summary>
        public Configs()
        {
            SettingsFile = GetConfigsFile();
            SettingsDir = Path.GetDirectoryName(SettingsFile);
        }

        static Configs()
        {
            string cfgFile = GetConfigsFile();

            if (File.Exists(cfgFile))
            {
                Current = Deserialize<Configs>(new XmlSerializer(typeof(Configs)), cfgFile);

                string cfgDir = Path.GetDirectoryName(cfgFile);

                Current.RhinoSystemDir = ResolvePath(cfgDir, Current.RhinoSystemDir);

                foreach (PluginConfigs plugin in Current.LoadPlugins)
                {
                    plugin.Location = Environment.ExpandEnvironmentVariables(plugin.Location);
                }
            }
        }

        static string ResolvePath(string baseDir, string path)
        {
            string expanded = Environment.ExpandEnvironmentVariables(path);
            return string.IsNullOrEmpty(expanded) ? expanded : Path.GetFullPath(Path.Combine(baseDir, expanded));
        }

        static string GetConfigsFile()
        {
            Assembly s_assembly = typeof(Configs).Assembly;
            string s_settingsFileName = $"{s_assembly.GetName().Name}.Configs.xml";
            string settingsDir = Path.GetDirectoryName(s_assembly.Location);
            return Path.Combine(settingsDir, s_settingsFileName);
        }
    }

    /// <summary>
    /// A Rhino plugin to load.
    /// </summary>
    [Serializable]
    [XmlRoot("Plugin")]
    public sealed class PluginConfigs
    {
        /// <summary>
        /// Path of the plugin file (.rhp). Can use environment variables, like <c>%USERPROFILE%\MyPlugin\MyPlugin.rhp</c>.
        /// </summary>
        [XmlAttribute]
        public string Location { get; set; } = string.Empty;
    }
}
