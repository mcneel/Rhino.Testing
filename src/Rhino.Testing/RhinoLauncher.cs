using System;
using System.Threading.Tasks;

namespace Rhino.Testing
{
    /// <summary>
    /// Runs the tests with Rhino, using the launcher from Rhino.Inside.
    /// </summary>
    public sealed class RhinoLauncher
    {
        // batchmode avoids dialogs that would wait for an answer
        static readonly string[] s_rhinoArgs = { "/nosplash", "/batchmode" };

        RhinoLauncher() { }

        /// <summary>
        /// The launcher in use, or null when there is none.
        /// </summary>
        public static RhinoLauncher Current { get; private set; }

        /// <summary>
        /// Runs the tests and returns the exit code. Call it once, from Main.
        /// </summary>
        /// <remarks>
        /// Test projects that use the launcher call this automatically. Set UseRhinoTestingLauncher to false to turn it off.
        /// </remarks>
        /// <param name="args">Command line arguments of the test program</param>
        /// <param name="runTests">Runs the tests and returns the exit code</param>
        public static int Run(string[] args, Func<string[], Task<int>> runTests)
        {
            if (runTests is null)
                throw new ArgumentNullException(nameof(runTests));

            // listing the tests can already need RhinoCommon
            RhinoCore.InitializeResolver();
            Console.WriteLine($"Testing the Rhino at {Configs.Current.RhinoSystemDir}");

            Current = new RhinoLauncher();
            return RhinoInside.Launcher.Run(() => runTests(args), RhinoInside.LaunchWindowStyle.Normal, s_rhinoArgs);
        }

        /// <summary>
        /// Runs the action on Rhino's main thread and waits for it. Starts Rhino when needed.
        /// </summary>
        /// <remarks>
        /// Use the InvokeOnUI attribute for whole tests.
        /// </remarks>
        /// <param name="action">What to run</param>
        public void InvokeOnUI(Action action) => RhinoInside.Launcher.Current.InvokeOnUI(action);
    }
}
