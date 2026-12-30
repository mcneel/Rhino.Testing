using System;
using System.Linq;
using System.Collections.Generic;

namespace Rhino.Testing.Grasshopper
{
    /// <summary>
    /// Messages from the components of a Grasshopper file, after it has run.
    /// </summary>
    public sealed class GHReport
    {
        readonly GHReportEntry[] _entries;

        /// <summary>
        /// The components that have messages.
        /// </summary>
        public IEnumerable<GHReportEntry> Entries => _entries.AsEnumerable();

        /// <summary>
        /// True when any component has an error.
        /// </summary>
        public bool HasErrors => _entries.Any(e => e.HasErrors);

        /// <summary>
        /// Creates a report.
        /// </summary>
        /// <param name="entries">The components that have messages</param>
        public GHReport(IEnumerable<GHReportEntry> entries)
        {
            _entries = entries.ToArray();
        }
    }
}
