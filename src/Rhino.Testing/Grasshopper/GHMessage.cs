using System;

namespace Rhino.Testing.Grasshopper
{
    /// <summary>
    /// How serious a Grasshopper message is.
    /// </summary>
    public enum GHMessageLevel
    {
        /// <summary>
        /// Only information.
        /// </summary>
        Remark,
        /// <summary>
        /// Something may be wrong.
        /// </summary>
        Warning,
        /// <summary>
        /// The component failed.
        /// </summary>
        Error,
    }

    /// <summary>
    /// A message shown on a Grasshopper component.
    /// </summary>
    public sealed class GHMessage
    {
        /// <summary>
        /// Text of the message.
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// How serious the message is.
        /// </summary>
        public GHMessageLevel Level { get; }

        /// <summary>
        /// Creates a message.
        /// </summary>
        /// <param name="message">Text of the message</param>
        /// <param name="level">How serious the message is</param>
        public GHMessage(string message, GHMessageLevel level)
        {
            Message = message;
            Level = level;
        }
    }
}
