using Ifpa.Views;
using Ifpa.Models;
using CommunityToolkit.Maui.Behaviors;
using CommunityToolkit.Maui.Core;
using Serilog;

namespace Ifpa;

public partial class AppShell : Shell
{
    private StatusBarBehavior statusBarBehavior;

    public AppShell()
    {
        InitializeComponent();

        AddAndroidStatusBarBehavior();

        Routing.RegisterRoute("player-search", typeof(PlayerSearchPage));
        Routing.RegisterRoute("player-details", typeof(PlayerDetailPage));
        Routing.RegisterRoute("player-details-no-player-selected", typeof(PlayerDetailNoPlayerSelectedPage));
        Routing.RegisterRoute("player-results", typeof(PlayerResultsPage));
        Routing.RegisterRoute("activity-feed", typeof(ActivityFeedPage));
        Routing.RegisterRoute("pvp", typeof(PlayerVersusPlayerPage));
        Routing.RegisterRoute("pvp-detail", typeof(PlayerVersusPlayerDetailPage));
        Routing.RegisterRoute("tournament-results", typeof(TournamentResultsPage));
        Routing.RegisterRoute("player-champ-series", typeof(PlayerChampionshipSeriesPage));

        Routing.RegisterRoute("champ-series", typeof(ChampionshipSeriesPage));
        Routing.RegisterRoute("champ-series-detail", typeof(ChampionshipSeriesDetailPage));
        Routing.RegisterRoute("champ-series-player", typeof(ChampionshipSeriesPlayerCardPage));

        Routing.RegisterRoute("calendar-detail", typeof(CalendarDetailPage));
        Routing.RegisterRoute("related-tournaments", typeof(RelatedTournamentsPage));

        // more menu
        Routing.RegisterRoute("favorites", typeof(FavoritesPage));
        Routing.RegisterRoute("custom-rankings", typeof(CustomRankingsPage));
        Routing.RegisterRoute("custom-ranking-details", typeof(CustomRankingsDetailPage));
        Routing.RegisterRoute("news", typeof(NewsPage));
        Routing.RegisterRoute("news-detail", typeof(NewsDetailPage));
        Routing.RegisterRoute("rules", typeof(RulesPage));
        Routing.RegisterRoute("stats", typeof(StatsPage));
        Routing.RegisterRoute("directors", typeof(DirectorsPage));
        Routing.RegisterRoute("settings", typeof(SettingsPage));
        Routing.RegisterRoute("about", typeof(AboutPage));
        Routing.RegisterRoute("tournament-search", typeof(TournamentSearchPage));

        // modals
        Routing.RegisterRoute("tournament-info", typeof(TournamentInfoPage));
    }

    // Paints the Android status bar to match the nav bar. Without this, MAUI 11 picks readable icons
    // but leaves the bar in the default Material surface color.
    // Added in code, not XAML: an Android-only <OnPlatform x:TypeArguments="Behavior"> has no
    // value on iOS, and Release (compiled) XAML then tries to create the abstract Behavior
    // type and crashes AppShell at launch.
    private void AddAndroidStatusBarBehavior()
    {
        if (DeviceInfo.Platform != DevicePlatform.Android)
            return;

        statusBarBehavior = new StatusBarBehavior();
        UpdateStatusBarTheme(Application.Current!.RequestedTheme);
        Behaviors.Add(statusBarBehavior);

        // SetAppTheme would only apply the startup theme: a Behavior isn't an Element, so its
        // AppThemeBinding never hears about theme changes.
        Application.Current.RequestedThemeChanged += OnRequestedThemeChanged;
    }

    private void OnRequestedThemeChanged(object sender, AppThemeChangedEventArgs e) => UpdateStatusBarTheme(e.RequestedTheme);

    private void UpdateStatusBarTheme(AppTheme theme)
    {
        var isDark = theme == AppTheme.Dark;
        statusBarBehavior.StatusBarColor = (Color)Application.Current!.Resources[isDark ? "BarBackgroundColorDark" : "BarBackgroundColor"];
        statusBarBehavior.StatusBarStyle = isDark ? StatusBarStyle.LightContent : StatusBarStyle.DarkContent;
    }

    protected override async void OnNavigating(ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);

        ShellNavigatingDeferral token = args.GetDeferral();

        // Prevent user from re-navigating to empty My Stats page
        try
        {
            if (!Settings.HasConfiguredMyStats
                && args.Target.Location.ToString().Contains("my-stats")
                && args.Current.Location.ToString().Contains("player-details-no-player-selected")
            )
            {
                 args.Cancel();
            }

        }
        catch (Exception ex)
        {
            //TODO: dependency inject this?
            Log.Logger.Error(ex, "Error checking if user has configured my stats");
        }

        token?.Complete();

        await Task.CompletedTask;
    }
}
