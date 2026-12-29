#if RHINO_LAUNCHER
using Rhino.Testing.Fixtures;

namespace Rhino.Testing.Tests
{
    [RhinoTestFixture]
    [Platform("MacOsX")]
    public class LauncherTests
    {
        [Test]
        public void RhinoHasUI()
        {
            Assert.That(RhinoLauncher.Current, Is.Not.Null);
            Assert.That(RhinoApp.IsRunningHeadless, Is.False);
            Assert.That(RhinoDoc.ActiveDoc, Is.Not.Null);
        }

        [Test]
        public void TestsRunBesideRhino() => Assert.That(RhinoApp.IsOnMainThread, Is.False);

        [Test, InvokeOnUI]
        public void InvokeOnUIRunsOnMainThread() => Assert.That(RhinoApp.IsOnMainThread, Is.True);

        [Test, InvokeOnUI]
        public void InvokeOnUIRunsCommands()
        {
            RhinoDoc doc = RhinoDoc.ActiveDoc;
            int count = doc.Objects.Count;

            Assert.That(RhinoApp.RunScript(doc.RuntimeSerialNumber, "_Point 0,0,0", echo: false), Is.True);
            Assert.That(doc.Objects.Count, Is.EqualTo(count + 1));
        }
    }
}
#endif
