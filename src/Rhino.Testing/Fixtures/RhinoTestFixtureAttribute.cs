using System;
using NUnit.Framework;

namespace Rhino.Testing.Fixtures
{
    /// <summary>
    /// Loads Rhino for a test class, before its test data is created.
    /// </summary>
    public sealed class RhinoTestFixtureAttribute : TestFixtureAttribute, IDisposable
    {
        /// <summary>
        /// Loads Rhino if it is not loaded yet.
        /// </summary>
        public RhinoTestFixtureAttribute()
        {
            Init();
        }

        /// <summary>Initialises RhinoCore</summary>
        private static void Init()
        {
            RhinoCore.Initialize();
        }

        /// <summary>
        /// Closes Rhino.
        /// </summary>
        public void Dispose()
        {
            RhinoCore.TearDown();
        }
    }
}
