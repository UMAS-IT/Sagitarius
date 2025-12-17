using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UmasBrowser.UI.Entities;
using UmasBrowser.UI.Interfaces;

namespace UmasBrowser.UI.ViewModels
{
    public partial class CompanyAppListViewModel : ObservableObject, IDisposable
    {
        #region Observable Properties

        [ObservableProperty] private ObservableCollection<CompanyApp> _companyApps = [];
        [ObservableProperty] private ObservableCollection<CompanyApp> _filteredCompanyApps = [];
        [ObservableProperty] private bool _isLoading = false;
        [ObservableProperty] private string _filterString = string.Empty;
        [ObservableProperty] private int _totalAppsCount;
        [ObservableProperty] private int _filteredAppsCount;
        [ObservableProperty] private string _searchStatusText = string.Empty;

        #endregion

        #region Private Fields

        private readonly IDialogService _dialogService;
        private readonly ICompanyAppService _companyAppService;
        private Timer? _searchTimer;
        private const int SearchDelayMilliseconds = 300;
        private readonly object _searchLock = new();

        #endregion

        #region Constructors

        public CompanyAppListViewModel(IDialogService dialogService, ICompanyAppService companyAppService)
        {
            _dialogService = dialogService;
            _companyAppService = companyAppService;

            _dialogService.SetDataContext(this);
        }

        #endregion

        #region Commands

        [RelayCommand]
        public async Task LoadData()
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                await _dialogService.StartMessage("Loading Applications...", "Please wait");

                CompanyApps = [];
                FilteredCompanyApps = [];

                var apps = await Task.Run(async () =>
                {
                    return await _companyAppService.GetCompanyAppsAsync();
                });

                CompanyApps = apps;
                TotalAppsCount = CompanyApps.Count;

                ApplyFilterAndSort();

                await _dialogService.EndMessage("Applications loaded successfully", "Success");
            }
            catch (Exception ex)
            {
                await _dialogService.ExceptionMessage(ex);
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private void Search()
        {
            lock (_searchLock)
            {
                _searchTimer?.Dispose();
                _searchTimer = new Timer(ExecuteSearch, null, SearchDelayMilliseconds, Timeout.Infinite);
            }
        }

        [RelayCommand]
        private void ResetSearch()
        {
            FilterString = string.Empty;
            ApplyFilterAndSort();
        }

        [RelayCommand]
        private async Task LaunchApp(CompanyApp app)
        {
            if (app == null) return;

            try
            {
                await _dialogService.StartMessage("Launching Application...", "Please wait");

                // Obtener el path más actual de la base de datos
                string? latestPath = await Task.Run(async () =>
                {
                    return await _companyAppService.GetLatestPathAsync(app.Id);
                });
                if (!string.IsNullOrEmpty(latestPath))
                {
                    app.Path = latestPath;
                }

                // Verificar si el archivo existe
                if (!File.Exists(app.Path))
                {
                    await _dialogService.OkMessage(
                        "Application Not Found",
                        $"The application '{app.Name}' could not be found.\n\nPlease contact the system administrator.");
                    return;
                }

                // Iniciar el proceso
                var processStartInfo = new ProcessStartInfo
                {
                    FileName = app.Path,
                    UseShellExecute = true,
                    WorkingDirectory = Path.GetDirectoryName(app.Path)
                };

                Process.Start(processStartInfo);

                await _dialogService.EndMessage($"Application {app.Name} launched successfully", "Success");
            }
            catch (Exception ex)
            {
                await _dialogService.OkMessage(
                    "Error Launching Application",
                    $"Failed to launch '{app.Name}'.\n\nPlease contact the system administrator.");
            }
        }

        #endregion

        #region Private Methods

        private void ExecuteSearch(object? state)
        {
            Application.Current.Dispatcher.Invoke(ApplyFilterAndSort);
        }

        private void ApplyFilterAndSort()
        {
            var searchTerm = FilterString?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                var sorted = SortApps(CompanyApps);
                UpdateFilteredApps(sorted);
                UpdateSearchStatus(string.Empty);
                return;
            }

            var searchResults = PerformSearchWithScoring(searchTerm);
            UpdateFilteredApps(searchResults);
            UpdateSearchStatus(searchTerm);
        }

        private IEnumerable<CompanyApp> PerformSearchWithScoring(string searchTerm)
        {
            var lowerSearchTerm = searchTerm.ToLower();

            if (searchTerm.Contains(' '))
            {
                return PerformTokenSearch(lowerSearchTerm);
            }

            return CompanyApps
                .Select(app => new
                {
                    App = app,
                    Score = CalculateSearchScore(app, lowerSearchTerm)
                })
                .Where(result => result.Score > 0)
                .OrderByDescending(result => result.Score)
                .ThenBy(result => result.App.Name ?? string.Empty)
                .Select(result => result.App);
        }

        private IEnumerable<CompanyApp> PerformTokenSearch(string searchTerm)
        {
            var searchTokens = searchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return CompanyApps
                .Select(app => new
                {
                    App = app,
                    Score = CalculateTokenSearchScore(app, searchTokens)
                })
                .Where(result => result.Score > 0)
                .OrderByDescending(result => result.Score)
                .ThenBy(result => result.App.Name ?? string.Empty)
                .Select(result => result.App);
        }

        private int CalculateSearchScore(CompanyApp app, string searchTerm)
        {
            int score = 0;

            var name = app.Name?.ToLower() ?? string.Empty;
            var path = app.Path?.ToLower() ?? string.Empty;

            // Coincidencia exacta en nombre
            if (name.Equals(searchTerm, StringComparison.Ordinal))
                score += 150;
            else if (name.Contains(searchTerm))
                score += 80;

            // Bonus si el término aparece al inicio del nombre
            if (name.StartsWith(searchTerm))
                score += 40;

            // Puntuación por coincidencias en path
            if (path.Contains(searchTerm))
            {
                score += path.StartsWith(searchTerm) ? 35 : 25;
            }

            return score;
        }

        private int CalculateTokenSearchScore(CompanyApp app, string[] searchTokens)
        {
            var searchableText = $"{app.Name} {app.Path}".ToLower();

            int matchingTokens = searchTokens.Count(token => searchableText.Contains(token));

            if (matchingTokens != searchTokens.Length)
                return 0;

            int score = 50 * matchingTokens;

            foreach (var token in searchTokens)
            {
                if (app.Name?.ToLower().Contains(token) ?? false)
                    score += 40;
                if (app.Path?.ToLower().Contains(token) ?? false)
                    score += 15;
            }

            return score;
        }

        private IEnumerable<CompanyApp> SortApps(IEnumerable<CompanyApp> apps)
        {
            return apps.OrderBy(a => a.Name ?? string.Empty);
        }

        private void UpdateFilteredApps(IEnumerable<CompanyApp> newApps)
        {
            var newList = newApps.ToList();

            if (FilteredCompanyApps.Count == 0)
            {
                FilteredCompanyApps = new ObservableCollection<CompanyApp>(newList);
                FilteredAppsCount = FilteredCompanyApps.Count;
                return;
            }

            var currentIds = FilteredCompanyApps.Select(a => a.Id).ToHashSet();
            var newIds = newList.Select(a => a.Id).ToHashSet();

            for (int i = FilteredCompanyApps.Count - 1; i >= 0; i--)
            {
                if (!newIds.Contains(FilteredCompanyApps[i].Id))
                {
                    FilteredCompanyApps.RemoveAt(i);
                }
            }

            for (int i = 0; i < newList.Count; i++)
            {
                var app = newList[i];

                if (i < FilteredCompanyApps.Count)
                {
                    if (FilteredCompanyApps[i].Id != app.Id)
                    {
                        FilteredCompanyApps[i] = app;
                    }
                }
                else
                {
                    FilteredCompanyApps.Add(app);
                }
            }

            while (FilteredCompanyApps.Count > newList.Count)
            {
                FilteredCompanyApps.RemoveAt(FilteredCompanyApps.Count - 1);
            }

            FilteredAppsCount = FilteredCompanyApps.Count;
        }

        private void UpdateSearchStatus(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                SearchStatusText = $"Showing {FilteredAppsCount} of {TotalAppsCount} applications";
            }
            else
            {
                SearchStatusText = $"Found {FilteredAppsCount} applications matching '{searchTerm}'";
            }
        }

        #endregion

        #region IDisposable Implementation

        public void Dispose()
        {
            lock (_searchLock)
            {
                _searchTimer?.Dispose();
                _searchTimer = null;
            }
        }

        #endregion
    }
}
