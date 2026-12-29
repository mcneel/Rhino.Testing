using System;

using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using NUnit.Framework.Internal.Commands;

namespace Rhino.Testing.Fixtures
{
    /// <summary>
    /// Runs a test on Rhino's main thread. Add to test methods that run commands or use the UI.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class InvokeOnUIAttribute : Attribute, IWrapSetUpTearDown
    {
        sealed class InvokeOnUICommand : DelegatingTestCommand
        {
            public InvokeOnUICommand(TestCommand innerCommand) : base(innerCommand) { }

            public override TestResult Execute(TestExecutionContext context)
            {
                RhinoCore.InvokeOnUI(() =>
                {
                    context.EstablishExecutionEnvironment();
                    context.CurrentResult = innerCommand.Execute(context);
                });

                return context.CurrentResult;
            }
        }

        /// <summary>
        /// Called by NUnit. No need to call it yourself.
        /// </summary>
        public TestCommand Wrap(TestCommand command) => new InvokeOnUICommand(command);
    }
}
