using UmasBrowser.UI.Enums;

namespace UmasBrowser.UI.Helpers
{
    public static class EnviromentHelper
    {
        public static DatabaseEnvironment ToEnvironment(this string environmentString)
        {
            return environmentString?.ToUpperInvariant() switch
            {
                "LOCAL" => DatabaseEnvironment.Local,
                "DEVELOPMENT" => DatabaseEnvironment.Development,
                "PRODUCTION" => DatabaseEnvironment.Production,
                _ => throw new ArgumentException($"Unknown database environment: {environmentString}")
            };
        }

        public static string ToConfigString(this DatabaseEnvironment environment)
        {
            return environment switch
            {
                DatabaseEnvironment.Local => "Local",
                DatabaseEnvironment.Development => "Development",
                DatabaseEnvironment.Production => "Production",
                _ => throw new ArgumentOutOfRangeException(nameof(environment))
            };
        }
    }
}
