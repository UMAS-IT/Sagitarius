using System.Collections.Generic;
using UmasBrowser.UI.Enums;

namespace UmasBrowser.UI.Helpers
{
    public static class Constants
    {
        public const string ProgramLogosPath = @"\\192.168.1.248\umas\IT\ProgramLogos\";

        public static readonly Dictionary<string, SupportedImageExtensions> ExtensionMap = new()
        {
            { ".svg", SupportedImageExtensions.Svg },
            { ".png", SupportedImageExtensions.Png },
            { ".jpeg", SupportedImageExtensions.Jpeg }
        };
    
        public const string DefaultIconPath = $"{ProgramLogosPath}default.svg";
    }
}