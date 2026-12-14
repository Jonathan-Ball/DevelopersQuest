using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;

namespace DevelopersQuest.Core.Extensions
{
    /// <summary>
    /// Reads [Description("...")] attributes from enum values.
    /// Lives in Core so both the console and the desktop front-end can use it.
    /// </summary>
    public static class EnumExtensions
    {
        // Reflection is slow-ish and the UI asks every frame, so each answer is looked up once and remembered.
        // ConcurrentDictionary: safe even if two threads ask at the same time (e.g. later, during async loading).
        private static readonly ConcurrentDictionary<Enum, string> Cache = new();

        /// <summary>The value's [Description], or its plain name if it has none.</summary>
        public static string GetDescription(this Enum value) => Cache.GetOrAdd(value, ReadDescription);

        private static string ReadDescription(Enum value)
        {
            FieldInfo? field = value.GetType().GetField(value.ToString());
            DescriptionAttribute? attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }
    }
}
