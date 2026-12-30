using System;
using System.Collections.Generic;

using NUnit.Framework;

namespace Rhino.Testing.Fixtures
{
    /// <summary>
    /// Loads Rhino before your tests and closes it after them. Derive one class from it in your test project.
    /// </summary>
    [SetUpFixture]
    public abstract class RhinoSetupFixture
    {
        /// <summary>
        /// Loads Grasshopper plugins (.gha).
        /// </summary>
        /// <param name="ghaPaths">Paths of the plugin files</param>
        protected static void LoadGHA(IEnumerable<string> ghaPaths)
        {
            if (ghaPaths is null)
                throw new ArgumentNullException(nameof(ghaPaths));

            RhinoCore.InvokeOnUI(() => Rhino.Testing.Grasshopper.GH1Loader.LoadGHA(ghaPaths));
        }

        /// <summary>
        /// The settings in use.
        /// </summary>
        protected static Configs Configs => Configs.Current;

        /// <summary>
        /// Loads Rhino. Override to add your own setup, and call the base method first.
        /// </summary>
        [OneTimeSetUp]
        public virtual void OneTimeSetup()
        {
            RhinoCore.Initialize();
        }

        /// <summary>
        /// Closes Rhino. Override to add your own cleanup, and call the base method too.
        /// </summary>
        [OneTimeTearDown]
        public virtual void OneTimeTearDown()
        {
            RhinoCore.TearDown();
        }
    }
}


