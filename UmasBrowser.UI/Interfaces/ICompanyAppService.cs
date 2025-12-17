using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using UmasBrowser.UI.Entities;

namespace UmasBrowser.UI.Interfaces
{
    public interface ICompanyAppService
    {
        Task<ObservableCollection<CompanyApp>> GetCompanyAppsAsync();
        Task<string?> GetLatestPathAsync(Guid appId);
    }
}
