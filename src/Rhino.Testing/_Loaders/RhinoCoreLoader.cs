using System;
using System.IO;

using NUnit.Framework;

namespace Rhino.Testing
{
    static class RhinoCoreLoader
    {
        const string VIEWPORT_TITLE = "RhinoTestingViewport";

        static readonly object s_coreLock = new();
        static IDisposable s_core;
        static IDisposable s_doc;

        public static void LoadCore(bool createDoc, bool createView)
        {
#if NET7_0_OR_GREATER
            string[] args = new string[] { "/netcore " };
#else
            string[] args = new string[] { "/netfx " };
#endif

            lock (s_coreLock)
            {
                s_core = new Rhino.Runtime.InProcess.RhinoCore(args);

                if (createDoc)
                {
                    // RH-101755: keep a reference to the document from the start.
                    // RhinoCommon only holds weak references to headless documents,
                    // so garbage collection closes a document without other references.
                    Rhino.RhinoDoc doc = Rhino.RhinoDoc.CreateHeadless(string.Empty);
                    s_doc = doc;

                    // set this doc as active doc
                    // this specifically helps with rhinoscriptsyntax calls
                    // that use scriptcontext.doc
                    Rhino.RhinoDoc.ActiveDoc = doc;

                    if (createView)
                    {
                        Display.RhinoView view =
                            doc.Views.Add(
                                    VIEWPORT_TITLE,
                                    Display.DefinedViewportProjection.Top,
                                    new System.Drawing.Rectangle(0, 0, 100, 100),
                                    floating: false
                                );

                        // set this view as active view
                        // this specifically helps with rhinoscriptsyntax calls
                        // that use scriptcontext.doc.Views.ActiveView.ActiveViewport
                        doc.Views.ActiveView = view;
                    }
                }
            }
        }

        public static void LoadEto()
        {
            TestContext.WriteLine("Loading eto platform");

            Eto.Platform.AllowReinitialize = true;
            Eto.Platform.Initialize(Eto.Platforms.Wpf);
        }

        public static void DisposeCore()
        {
            lock (s_coreLock)
            {
                (s_doc as Rhino.RhinoDoc)?.Dispose();
                (s_core as Rhino.Runtime.InProcess.RhinoCore)?.Dispose();

                s_core = default;
                s_doc = default;
            }
        }
    }
}
