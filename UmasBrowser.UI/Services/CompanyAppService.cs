using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using UmasBrowser.UI.DataBase;
using UmasBrowser.UI.Entities;
using UmasBrowser.UI.Enums;
using UmasBrowser.UI.Helpers;
using UmasBrowser.UI.Interfaces;

namespace UmasBrowser.UI.Services
{
    public class CompanyAppService(UmasBrowserDbContext context) : ICompanyAppService
    {
        public async Task<ObservableCollection<CompanyApp>> GetCompanyAppsAsync()
        {
            context.ChangeTracker.Clear();

            var apps = await context.CompanyApps.ToListAsync();
            foreach (var app in apps)
            {
                // Clean the IconName by removing extension if present
                string baseName = Path.GetFileNameWithoutExtension(app.IconName ?? string.Empty);
                if (string.IsNullOrEmpty(baseName))
                {
                    app.IconExtension = SupportedImageExtensions.Svg; // default
                    continue;
                }

                // Check for existing files using the extension map
                bool found = false;
                foreach (var kvp in Constants.ExtensionMap)
                {
                    string fullPath = $"{Constants.ProgramLogosPath}{baseName}{kvp.Key}";
                    if (File.Exists(fullPath))
                    {
                        app.IconExtension = kvp.Value;
                        app.IconPath = fullPath;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    app.IconExtension = SupportedImageExtensions.Svg; // default
                    app.IconPath = Constants.DefaultIconPath;
                }
            }
            return new ObservableCollection<CompanyApp>(apps);
        }

        public async Task<string?> GetLatestPathAsync(Guid appId)
        {
            context.ChangeTracker.Clear();
            var app = await context.CompanyApps.FindAsync(appId);
            return app?.Path;
        }
    }
}
