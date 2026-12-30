using System;

using NUnit.Framework;

using Rhino.Testing.Grasshopper;

namespace Rhino.Testing.Fixtures
{
    [TestFixture]
    public abstract class RhinoTestFixture
    {
        protected static Configs Configs => Configs.Current;

        protected static void TestGrasshopper(string ghFile, out bool result, out GHReport report, GHMessageLevel reportLevel = GHMessageLevel.Remark)
        {
            (result, report) = RhinoCore.InvokeOnUI(() =>
            {
                GH1Runner.TestGrasshopper(ghFile, out bool res, out GHReport rep, reportLevel);
                return (res, rep);
            });
        }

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
