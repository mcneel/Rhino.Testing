using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Rhino.Testing
{
    /// <summary>
    /// Loads Rhino into the test program and runs the tests with it.
    /// </summary>
    public abstract class RhinoLauncher
    {
        // Rhino's own context does not exist yet when the tests start
        sealed class RhinoSynchronizationContext : SynchronizationContext
        {
            readonly RhinoLauncher _launcher;

            public RhinoSynchronizationContext(RhinoLauncher launcher)
            {
                _launcher = launcher;
            }

            public override SynchronizationContext CreateCopy() => this;

            public override void Post(SendOrPostCallback d, object state)
            {
                if (_launcher._rhinoContext is SynchronizationContext rhino)
                    rhino.Post(d, state);
                else
                    base.Post(d, state);
            }

            public override void Send(SendOrPostCallback d, object state)
            {
                if (_launcher._rhinoContext is SynchronizationContext rhino)
                    rhino.Send(d, state);
                else
                    base.Send(d, state);
            }
        }

        // a debug Rhino loads slowly, but one that never gets ready should not hang the tests
        static readonly TimeSpan s_startTimeout = TimeSpan.FromMinutes(5);
        static readonly TimeSpan s_exitTimeout = TimeSpan.FromSeconds(30);

        // batchmode avoids dialogs that would wait for an answer
        static readonly string[] s_rhinoArgs = { "/nosplash", "/batchmode" };

        readonly ManualResetEventSlim _requested = new(false);
        readonly ManualResetEventSlim _started = new(false);
        SynchronizationContext _rhinoContext;
        Exception _startFailure;

        /// <summary>
        /// The launcher in use, or null when there is none.
        /// </summary>
        public static RhinoLauncher Current { get; private set; }

        /// <summary>
        /// Runs the tests and returns the exit code. Call it once, from Main.
        /// </summary>
        /// <param name="args">Command line arguments of the test program</param>
        /// <param name="runTests">Runs the tests and returns the exit code</param>
        public static int Run(string[] args, Func<string[], Task<int>> runTests)
        {
            if (runTests is null)
                throw new ArgumentNullException(nameof(runTests));

            // other systems do not need Rhino on the main thread
            if (!OperatingSystem.IsMacOS())
                return runTests(args).GetAwaiter().GetResult();

            // a program can only load Rhino once
            if (Current != null)
                throw new InvalidOperationException("The tests are already running with Rhino.");

            Current = new MacLauncher();
            return Current.RunWithRhino(args, runTests);
        }

        /// <summary>
        /// Runs the action on Rhino's main thread and waits for it.
        /// </summary>
        public void InvokeOnUI(Action action)
        {
            if (action is null)
                throw new ArgumentNullException(nameof(action));

            EnsureStarted();
            SendToMainThread(action);
        }

        /// <summary>
        /// Loads Rhino if needed, and waits until it is ready to use.
        /// </summary>
        public void EnsureStarted()
        {
            _requested.Set();

            if (!_started.Wait(s_startTimeout))
                MarkFailed(new TimeoutException($"Rhino was not ready within {s_startTimeout}."));

            if (_startFailure != null)
                throw new InvalidOperationException("Rhino could not be loaded for the tests.", _startFailure);
        }

        /// <summary>
        /// Override to set up the test program before Rhino is loaded.
        /// </summary>
        protected abstract void PrepareProcess();

        int RunWithRhino(string[] args, Func<string[], Task<int>> runTests)
        {
            // listing the tests can already need RhinoCommon
            RhinoCore.InitializeResolver();
            Console.WriteLine($"Testing the Rhino at {Configs.Current.RhinoSystemDir}");

            PrepareProcess();

            Task testRun = Task.Run(async () =>
            {
                // NUnit uses the context it finds here for every test
                SynchronizationContext.SetSynchronizationContext(new RhinoSynchronizationContext(this));
                Exit(await RunTests(args, runTests).ConfigureAwait(false));
            });

            // wait until a test needs Rhino, since loading it just to list tests is too slow for IDEs
            int signal = WaitHandle.WaitAny(new[] { _requested.WaitHandle, ((IAsyncResult)testRun).AsyncWaitHandle });
            if (signal == 0)
            {
                try
                {
                    RunRhino();
                    MarkFailed(new InvalidOperationException("Rhino closed before the tests could start."));
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Could not load Rhino: {ex}");
                    MarkFailed(ex);
                }
            }

            // the test thread ends the program
            testRun.GetAwaiter().GetResult();
            return 1;
        }

        // Not inlined, so RhinoCommon is not needed before we know where Rhino is
        [MethodImpl(MethodImplOptions.NoInlining)]
        void RunRhino()
        {
#pragma warning disable CA2000 // Needed until the program ends
            var core = new Rhino.Runtime.InProcess.RhinoCore(s_rhinoArgs, Rhino.Runtime.InProcess.WindowStyle.Normal);
#pragma warning restore CA2000

            void onIdle(object sender, EventArgs e)
            {
                // Rhino can be idle before it has a document
                if (RhinoDoc.ActiveDoc is null)
                    return;

                RhinoApp.Idle -= onIdle;
                _rhinoContext = SynchronizationContext.Current;
                _started.Set();
            }

            RhinoApp.Idle += onIdle;

            core.Run();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static void SendToMainThread(Action action)
        {
            if (!RhinoApp.InvokeRequired)
            {
                action();
                return;
            }

            ExceptionDispatchInfo error = null;
            using var done = new ManualResetEventSlim(false);

            // keeps test output with the test that wrote it
            ExecutionContext context = ExecutionContext.Capture();

            RhinoApp.InvokeOnUiThread(new Action(() =>
            {
                try
                {
                    ExecutionContext.Run(context, _ => action(), null);
                }
                catch (Exception ex)
                {
                    error = ExceptionDispatchInfo.Capture(ex);
                }
                finally
                {
                    done.Set();
                }
            }));

            done.Wait();
#pragma warning disable CA1508 // Set by the action above
            error?.Throw();
#pragma warning restore CA1508
        }

        void MarkFailed(Exception failure)
        {
            if (_started.IsSet)
                return;

            _startFailure = failure;
            _started.Set();
        }

        void Exit(int exitCode)
        {
            if (_started.IsSet && _startFailure is null)
            {
                ExitOnRhinoThread(exitCode);

                // only gets past this when a test left the main thread stuck
                Thread.Sleep(s_exitTimeout);
            }

            ExitNow(exitCode);
        }

        static async Task<int> RunTests(string[] args, Func<string[], Task<int>> runTests)
        {
            try
            {
                return await runTests(args).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                await Console.Error.WriteLineAsync($"Error running tests: {ex}").ConfigureAwait(false);
                return 1;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static void ExitOnRhinoThread(int exitCode)
        {
            RhinoApp.InvokeOnUiThread(new Action(() => ExitNow(exitCode)));
        }

        // A normal exit loses the test result, or makes Rhino complain that it was not closed properly
        static void ExitNow(int exitCode)
        {
            Console.Out.Flush();
            Console.Error.Flush();
            NativeExit(exitCode);
        }

        [DllImport("libc", EntryPoint = "_exit")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
        static extern void NativeExit(int status);
    }
}
