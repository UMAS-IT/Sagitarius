using System.ComponentModel;

namespace UmasBrowser.UI.Enums
{
    public enum DatabaseEnvironment
    {
        [Description("Local development environment")]
        Local = 0,

        [Description("Shared development environment")]
        Development = 1,

        [Description("Production environment")]
        Production = 2
    }
}
