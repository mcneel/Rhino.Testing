using System;

using NUnit.Framework;

using Rhino.Testing.Grasshopper;

namespace Rhino.Testing.Fixtures
{
    /// <summary>
    /// Base class for test classes that run Grasshopper files.
    /// </summary>
    [TestFixture]
    public abstract class RhinoTestFixture
    {
        /// <summary>
        /// The settings in use.
        /// </summary>
        protected static Configs Configs => Configs.Current;

        /// <summary>
        /// Runs a Grasshopper file and checks its results.
        /// </summary>
        /// <param name="ghFile">Path of the Grasshopper file</param>
        /// <param name="result">True when the Context Bake, Context Print or Assert True components have output, and none of it is false</param>
        /// <param name="report">Messages shown on the components</param>
        /// <param name="reportLevel">Lowest message level to report. Reports every message by default</param>
        protected static void TestGrasshopper(string ghFile, out bool result, out GHReport report, GHMessageLevel reportLevel = GHMessageLevel.Remark)
        {
            (result, report) = RhinoCore.InvokeOnUI(() =>
            {
                GH1Runner.TestGrasshopper(ghFile, out bool res, out GHReport rep, reportLevel);
                return (res, rep);
            });
        }

        /// <summary>
        /// Runs a Grasshopper file without checking its results.
        /// </summary>
        /// <param name="ghFile">Path of the Grasshopper file</param>
        /// <param name="report">Messages shown on the components</param>
        /// <param name="reportLevel">Lowest message level to report. Reports every message by default</param>
        protected static void RunGrasshopper(string ghFile, out GHReport report, GHMessageLevel reportLevel = GHMessageLevel.Remark)
        {
            report = RhinoCore.InvokeOnUI(() =>
            {
                GH1Runner.RunGrasshopper(ghFile, out GHReport rep, reportLevel);
                return rep;
            });
        }
    }
}
