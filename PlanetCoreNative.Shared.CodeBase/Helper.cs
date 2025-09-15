using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace PlanetCoreNative.Shared.CodeBase
{
    public static class Helper
    {
        public static string GetAssemblyDirectory()
        {
            string codeBase = Assembly.GetExecutingAssembly().CodeBase;
            UriBuilder uri = new UriBuilder(codeBase);
            string path = Uri.UnescapeDataString(uri.Path);
            return Path.GetDirectoryName(path);
        }
        public static string GetResolvedTokenIconURL(string? iconURL)
        {
            var allowedExtensions = new List<string>()
            {
                "jpg", "png", "gif"
            };
            string modifiedIconUrl;
            if (iconURL != null && allowedExtensions.Any(i => iconURL.ToLower().EndsWith(i)))
                modifiedIconUrl = iconURL;
            else
                modifiedIconUrl = "~/images/FungibleResource.svg";
            return modifiedIconUrl;
        }
    }
}
