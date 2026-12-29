using Rhino.Testing.Fixtures;

namespace Rhino.Testing.Tests
{
    [Apartment(ApartmentState.STA)]
    public class EventTest : RhinoTestFixture
    {
        [Test]
        public void TestMainWindow()
        {
            Assert.That(RhinoApp.MainWindowHandle(), Is.Not.EqualTo(IntPtr.Zero));
        }

        [Test]
        public void TestNewDocument()
        {
            bool fired = false;
            void onNewDocument(object? sender, DocumentEventArgs e) => fired = true;

            RhinoDoc.NewDocument += onNewDocument;
            try
            {
                using RhinoDoc doc = RhinoDoc.Create(null);

                Assert.That(doc, Is.Not.Null);
                Assert.That(fired, Is.True);
            }
            finally
            {
                RhinoDoc.NewDocument -= onNewDocument;
            }
        }
    }
}
