using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.InteropServices;

using NUnit.Framework;

namespace Rhino.Testing
{
    // https://docs.nunit.org/articles/vs-test-adapter/AdapterV4-Release-Notes.html
    // https://github.com/nunit/nunit3-vs-adapter/blob/master/src/NUnitTestAdapter/AdapterSettings.cs#L143
    static class RhinoCore
    {
        static bool s_initd;
        static bool s_inRhino;

        public static void Initialize()
        {
            if (s_initd)
            {
                return;
            }
            var rhinoProcessName = RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "Rhinoceros" : "Rhino";
            s_inRhino = Process.GetCurrentProcess().ProcessName.Equals(rhinoProcessName, StringComparison.OrdinalIgnoreCase);
            if (s_inRhino)
            {
                TestContext.WriteLine("Configuring rhino process");
                PluginLoader.LoadGrasshopperInRhino();
                s_initd = true;
                return;
            }

#if RHINO_LAUNCHER
            if (RhinoLauncher.Current != null)
            {
                TestContext.WriteLine("Waiting for rhino to start");
                InvokeOnUI(LoadPlugins);
                s_initd = true;
                return;
            }
#endif

            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                // written right away, since a crash would lose normal test output
                TestContext.Progress.WriteLine("Loading Rhino without the Rhino.Testing launcher, which can crash on macOS. To use it, target net10.0 and do not set UseRhinoTestingLauncher or EnableNUnitRunner to false.");
            }

            InitializeResolver();

            TestContext.WriteLine("Loading rhino core");
            RhinoCoreLoader.LoadCore(
                createDoc: Configs.Current.CreateRhinoDoc,
                createView: Configs.Current.CreateRhinoView,
                windowed: Configs.Current.WindowedRhino
                );

            LoadPlugins();

            s_initd = true;
        }

        public static void InitializeResolver()
        {
            // Do not require the RhinoSystemDir to be set, as the RhinoInside resolver can find Rhino in the "vanilla" installation locations.
            if (Directory.Exists(Configs.Current.RhinoSystemDir))
                RhinoInside.Resolver.Initialize(Configs.Current.RhinoSystemDir);
            else
                RhinoInside.Resolver.Initialize();

            Configs.Current.RhinoSystemDir = RhinoInside.Resolver.RhinoSystemDirectory;
        }

        /// <summary>
        /// Runs the action on Rhino's UI thread when needed.
        /// </summary>
        public static void InvokeOnUI(Action action)
        {
#if RHINO_LAUNCHER
            if (RhinoLauncher.Current != null)
            {
                RhinoLauncher.Current.InvokeOnUI(action);
                return;
            }
#endif

            action();
        }

        /// <summary>
        /// Runs the function on Rhino's UI thread when needed, and returns its result.
        /// </summary>
        public static T InvokeOnUI<T>(Func<T> func)
        {
            T result = default;
            InvokeOnUI(() => { result = func(); });
            return result;
        }

        public static void TearDown()
        {
#if RHINO_LAUNCHER
            // the launcher closes Rhino
            if (RhinoLauncher.Current != null)
            {
                return;
            }
#endif

            RhinoCoreLoader.DisposeCore();
            s_inRhino = false;
            s_initd = false;
        }

        static void LoadPlugins()
        {
            if (Configs.Current.LoadGrasshopper || Configs.Current.LoadGrasshopper2 || Configs.Current.LoadEto)
            {
                RhinoCoreLoader.LoadEto();
            }

            if (Configs.Current.LoadGrasshopper || Configs.Current.LoadGrasshopper2 || Configs.Current.LoadRDK)
            {
                PluginLoader.LoadRDK();
            }

            if (Configs.Current.LoadLegacyIronPython)
            {
                PluginLoader.LoadLegacyIronPython();
            }

            if (Configs.Current.LoadPlugins.Count != 0)
            {
                PluginLoader.LoadPlugins(Configs.Current.LoadPlugins.Select(p => p.Location));
            }

            if (Configs.Current.LoadGrasshopper)
            {
                PluginLoader.LoadGrasshopper();
            }

            if (Configs.Current.LoadGrasshopper2)
            {
                PluginLoader.LoadGrasshopper2();
            }
        }
    }
}


