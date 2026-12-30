# Rhino.Testing

NUnit dotnet unit testing for Rhino3D

## Setting Up Your Project

### Package References

Add these package references to your project (.csproj). These references ensure your tests are discoverable by the test runner:

```xml
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.9.0" />
    <PackageReference Include="NUnit3TestAdapter" Version="4.6.0" />
    <PackageReference Include="NUnit" Version="3.14.0" />
    <PackageReference Include="Rhino.Testing" Version="8.0.*-beta" />
  </ItemGroup>
```

### Rhino.Testing Configuration

Rhino.Testing will use `Rhino.Testing.Configs.xml` file to read `RhinoSystemDirectory` and setup necessary assembly resolvers for the target Rhino.

```xml
<?xml version="1.0" encoding="utf-8"?>
<Settings>
  <RhinoSystemDirectory>C:\Program Files\Rhino 9\System</RhinoSystemDirectory>
</Settings>
```

On **macOS**, `RhinoSystemDirectory` is a Rhino `.app` bundle, not a `System` folder:

```xml
<?xml version="1.0" encoding="utf-8"?>
<Settings>
  <RhinoSystemDirectory>/Applications/Rhino 9.app</RhinoSystemDirectory>
</Settings>
```

Target `net10.0` for the macOS build of your test project (Rhino 9 runs on .NET 10), and note that `DYLD_LIBRARY_PATH` does not need to be set. Leaving `RhinoSystemDirectory` empty lets Rhino.Inside auto-discover an installed Rhino.

A relative `RhinoSystemDirectory` starts at the config file. On Windows, always use the `System` folder, also for .NET Core. Rhino.Testing finds the files in `System\netcore` itself.

Paths in this file can use environment variables:

```xml
<RhinoSystemDirectory>%ProgramFiles%\Rhino 9\System</RhinoSystemDirectory>
```

When initializing Rhino, an empty headless document is created. You can disable this behaviour:

```xml
<CreateRhinoDoc>false</CreateRhinoDoc>
```

The default document will be assigned an active view as well. You can disable this behaviour:

```xml
<CreateRhinoView>false</CreateRhinoView>
```

Specify Eto or RDK to be loaded (if `LoadGrasshopper` is specified, Eto and RDK will be automatically loaded):

```xml
<LoadEto>true</LoadEto>

<LoadRDK>true</LoadRDK>
```

If you want Rhino.Testing to load Eto you must not include Eto in your build directory or both assemblies will try to load, and it will fail.
Below the Eto.Forms nuget is set to not copy to the build direcotry
``` xml
<PackageReference Include="Eto.Forms" Version="2.8.3" Private="False" PrivateAssets="all" />
```

Specify Legacy IronPython to be loaded:

```xml
<LoadLegacyIronPython>true</LoadLegacyIronPython>
```

Specify list of plugins to be loaded (These plugins are always loaded before Grasshopper)

```xml
  <LoadPlugins>
    <!-- Legacy IronPython -->
    <Plugin Location="Plug-ins\IronPython\RhinoDLR_Python.rhp" />

    <Plugin Location="MyPlugins\MyRhinoPlugin.rhp" />
  </LoadPlugins>
```

On Windows, Rhino runs without any windows by default. If your tests need its main window, for example to test Rhino events, use a hidden one:

```xml
<WindowedRhino>true</WindowedRhino>
```

This setting is for Windows only. On [macOS](#running-on-macos), the launcher always shows Rhino's window and ignores `WindowedRhino`. The launcher does nothing on Windows.

`WindowedRhino` needs a [setup fixture](#using-setup-fixture) that runs on an STA thread. Do not use `RhinoTestFixtureAttribute` with it:

```csharp
    [SetUpFixture, Apartment(ApartmentState.STA)]
    public sealed class SetupFixture : Rhino.Testing.Fixtures.RhinoSetupFixture
    {
    }
```

If your tests also run on macOS, use `Apartment` only in your Windows builds, because NUnit skips those tests on macOS.

Specify Grasshopper to be loaded:

```xml
<LoadGrasshopper>true</LoadGrasshopper>
```

Specify Grasshopper 2 to be loaded:

```xml
<LoadGrasshopper2>true</LoadGrasshopper2>
```

Make sure this file is copied onto the build folder (where `Rhino.Testing.dll` exists):

```xml
  <ItemGroup>
    <None Update="Rhino.Testing.Configs.xml" CopyToOutputDirectory="always" />
  </ItemGroup>
```

`Rhino.Testing.Configs.xml` can also contains any other configuration you want for your project. You can deserialize the xml file into your own settings:

```csharp
[Serializable]
[XmlRoot("Settings")]
public sealed class MyTestSettings
{
    [XmlElement]
    public string MySetting { get; set; }
}

// use the default settings file (or your own xml file)
string settingsFile = Rhino.Testing.Configs.Current.SettingsFile;

// create an xml serializer for your settings type
XmlSerializer serializer = new XmlSerializer(typeof(MyTestSettings));

// deserialize your settings
var settings = Rhino.Testing.Configs.Deserialize<MyTestSettings>(serializer, settingsFile);

```

### Running on macOS

On macOS, Rhino has to be loaded on the main thread of the test program. This needs Rhino 9, a `net10.0` target, and `NUnit3TestAdapter` 6.0.1 or later.

Rhino.Testing sets this up for you with its own launcher, which runs Rhino with its window visible. To use your own startup code instead, set `UseRhinoTestingLauncher` to `false` in your project (.csproj).

Add a `global.json` to the root of your repository. It applies to every test project there, on Windows too:

```json
{
  "test": { "runner": "Microsoft.Testing.Platform" }
}
```

Then run your tests with the .NET 10 SDK or later:

```
dotnet test --solution MyTests.sln --framework net10.0
```

Differences from Windows:

- Tests use the document that Rhino opens, so `CreateRhinoDoc` and `CreateRhinoView` are ignored.
- Tests do not run on Rhino's main thread. Add `[InvokeOnUI]` to test methods that run commands, solve Grasshopper definitions or touch the UI, or macOS can end the whole run. Do not use it on async tests.
- Listing tests also opens Rhino when a test class has `[RhinoTestFixture]`.
- Do not use `[Apartment(ApartmentState.STA)]`. macOS does not support it, so NUnit skips those tests.

### Test Setup Fixture

There are two ways to ensure Rhino is loaded and ready before your tests are executed:

- Applying `Rhino.Testing.Fixtures.RhinoTestFixtureAttribute` to each test class
- Adding one setup class to your test project that derives from `Rhino.Testing.Fixtures.RhinoSetupFixture`. Your test classes do not derive from it

Using `RhinoTestFixtureAttribute` is usually better since it allows using RhinoCommon data types during test discovery. For example, without using the attribute, the test below fails during discovery since test-host does not have access to RhinoCommon. Using the `RhinoTestFixtureAttribute` however makes sure that Rhino is loaded during test discovery in the host:

```csharp
    [RhinoTestFixture]      // remove this attribute and test fails to load
    public class Point3dTest
    {
        [Test]
        [TestCaseSource(nameof(PointList))]
        public void Test(Point3d point)
        {
            Assert.That(point.X, Is.GreaterThan(0));
            Assert.That(point.Y, Is.GreaterThan(0));
            Assert.That(point.Z, Is.GreaterThan(0));
        }

        public static IEnumerable PointList()
        {
            yield return new TestCaseData(new Point3d(1, 2, 3));
            yield return new TestCaseData(new Point3d(4, 5, 6));
            yield return new TestCaseData(new Point3d(7, 8, 9));
        }
    }
```

Is also means you do not have to add an implementation of `RhinoSetupFixture` in your tests to initialize Rhino.

#### Using Setup Attribute

Add `RhinoTestFixtureAttribute` to any class to ensure Rhino is initialized for your test:

```csharp
    [RhinoTestFixture]
    public sealed class PrimitivesFixture
    {
        [Test]
        public void YourRhinoTest()
        {
            // you rhino test
        }
    }
```

Note that your test case does not need to be derived from any specific base class. However deriving from `Rhino.Testing.Fixtures.RhinoTestFixture` gives you access to extra functionality discussed below.

#### Using Setup Fixture

Implement the `Rhino.Testing.Fixtures.RhinoSetupFixture` abstract class in your test library to setup and teardown your testing fixture. This ensures Rhino is setup before testing starts and torn down after tests are done:

```csharp
    [SetUpFixture]
    public sealed class SetupFixture : Rhino.Testing.Fixtures.RhinoSetupFixture
    {
        public override void OneTimeSetup()
        {
            base.OneTimeSetup();

            // your custom setup
        }

        public override void OneTimeTearDown()
        {
            base.OneTimeTearDown();

            // you custom teardown
        }
    }
```

#### Mixing Setup Fixture and Attribute

It is okay to mix using `RhinoSetupFixture` and `RhinoTestFixtureAttribute` in your test projects:

- Ensure `RhinoTestFixtureAttribute` is added to all test fixtures that use RhinoCommon data types to ensure they are correctly processed during test discovery
- Derive from `RhinoSetupFixture` to add custom initialization logic that is necessary before tests are actually executed (this is after the test discovery step). For example you can make sure a few needed Rhino or Grasshopper plugins are loaded before testing starts. Loading of these plugins is most probably not necessary during test discovery.

#### Loading GHAs for Testing

If your tests required a Grasshopper definition to be loaded, you can use `RhinoSetupFixture.LoadGHA(IEnumerable<string> ghaPaths)` method:

```csharp
    [SetUpFixture]
    public sealed class SetupFixture : Rhino.Testing.Fixtures.RhinoSetupFixture
    {
        public override void OneTimeSetup()
        {
            base.OneTimeSetup();

            LoadGHA(new string[] {
              @"/path/to/gh1plugins/FirstTestPlugin.gha",
              @"/path/to/gh1plugins/SecondTestPlugin.gha",
            });
        }
    }
```

These GH plugins will be loaded during startup.

#### Referencing Your Plugin Project

Reference your Grasshopper or Rhino plugin project only at compile time, because the plugin has to be loaded with `LoadGHA()` or `<LoadPlugins>`:

```xml
<ItemGroup>
  <ProjectReference Include="..\MyPlugin\MyPlugin.csproj">
    <Private>false</Private>
    <ExcludeAssets>runtime</ExcludeAssets>
  </ProjectReference>
</ItemGroup>
```

Other projects that depend on RhinoCommon can be referenced normally:

```xml
<ProjectReference Include="..\Rhino.GIS.Common\Rhino.GIS.Common.csproj" />
```

### Test Fixtures

Implement the `Rhino.Testing.Fixtures.RhinoTestFixture` abstract class in your test library, add methods for each of your test and make sure to add the `[Test]` attribute to these methods:

```csharp
    [TestFixture]
    public sealed class PrimitivesFixture : Rhino.Testing.Fixtures.RhinoTestFixture
    {
        [Test]
        public void YourRhinoTest()
        {
            // you rhino test
        }
    }
```

### Testing Grasshopper Files

You can run Grasshopper definitions as tests. If definition contains a *Context Bake* component that is named `result`, the data structure in that definition is checked for *GH_Boolean* values and the result is returned.

Notice the *Context Bake* component at the right side of this definition:

![](docs/test_grasshopper_circle.png)

This is how the fixture would run the definition:

```csharp
    [TestFixture]
    public sealed class PrimitivesFixture : Rhino.Testing.Fixtures.RhinoTestFixture
    {
        [Test]
        public void TestCircle()
        {
            const string ghFilePath = @"Files\circle.gh";

            RhinoTestFixture.TestGrasshopper(ghFilePath, out bool result, out GHReport report);
            
            // check if result is true
            Assert.IsTrue(result);

            // and report has no errors
            Assert.IsFalse(report.HasErrors);
        }
    }
```

The `GHReport` data structure contains any component messages after definition is solved. Every message is reported by default. Pass `GHMessageLevel reportLevel` to report only that level and above:

```csharp
    [TestFixture]
    public sealed class PrimitivesFixture : Rhino.Testing.Fixtures.RhinoTestFixture
    {
        [Test]
        public void TestCircle()
        {
            const string ghFilePath = @"Files\circle.gh";

            RhinoTestFixture.TestGrasshopper(ghFilePath,
                                             out bool result,
                                             out GHReport report,
                                             GHMessageLevel.Warning);
        }
    }
```


You can also use the simpler `RhinoTestFixture.RunGrasshopper` method that does not expect a *Context Bake* component named `result`. This way you can implement your own testing logic. The function still returns a `GHReport report`.

```csharp
    [TestFixture]
    public sealed class PrimitivesFixture : Rhino.Testing.Fixtures.RhinoTestFixture
    {
        [Test]
        public void TestCircle()
        {
            const string ghFilePath = @"Files\circle.gh";

            RhinoTestFixture.RunGrasshopper(ghFilePath,
                                            out GHReport report,
                                            GHMessageLevel.Warning);
        }
    }
```
