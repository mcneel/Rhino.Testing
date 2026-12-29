namespace Rhino.Testing.Tests
{
    public class ConfigsTest
    {
        [Test]
        public void TestVariableInSystemDirectory()
        {
            Assert.That(Configs.Current.RhinoSystemDir, Does.Not.Contain("%"));
            Assert.That(Directory.Exists(Configs.Current.RhinoSystemDir), Is.True);
        }
    }
}
