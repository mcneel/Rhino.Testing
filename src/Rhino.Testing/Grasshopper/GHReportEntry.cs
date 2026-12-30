using System;
using System.Linq;
using System.Collections.Generic;

namespace Rhino.Testing.Grasshopper
{
    /// <summary>
    /// One component and its messages.
    /// </summary>
    public sealed class GHReportEntry
    {
        readonly GHMessage[] _messages;
        readonly object _source;

        /// <summary>
        /// Id of the kind of component. The same for every copy of it.
        /// </summary>
        public Guid TypeId { get; }

        /// <summary>
        /// Id of this one component in the file.
        /// </summary>
        public Guid InstanceId { get; }

        /// <summary>
        /// Messages shown on the component.
        /// </summary>
        public IEnumerable<GHMessage> Messages => _messages.AsEnumerable();

        /// <summary>
        /// True when the component has an error.
        /// </summary>
        public bool HasErrors => _messages.Any(m => m.Level == GHMessageLevel.Error);

        /// <summary>
        /// True when the component has a warning.
        /// </summary>
        public bool HasWarnings => _messages.Any(m => m.Level == GHMessageLevel.Warning);

        /// <summary>
        /// True when the component has a remark.
        /// </summary>
        public bool HasRemarks => _messages.Any(m => m.Level == GHMessageLevel.Remark);

        /// <summary>
        /// Creates an entry.
        /// </summary>
        /// <param name="source">The Grasshopper component</param>
        /// <param name="typeId">Id of the kind of component</param>
        /// <param name="instanceId">Id of this one component</param>
        /// <param name="messages">Messages shown on the component</param>
        public GHReportEntry(object source, Guid typeId, Guid instanceId, IEnumerable<GHMessage> messages)
        {
            _source = source;
            _messages = messages.ToArray();

            TypeId = typeId;
            InstanceId = instanceId;
        }

        /// <summary>
        /// Gets the Grasshopper component itself, to check it further.
        /// </summary>
        /// <typeparam name="T">Type of the component, such as IGH_Component</typeparam>
        public T GetSourceAs<T>() => (T)_source;
    }
}
