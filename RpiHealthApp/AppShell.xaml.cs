using RpiHealthApp.Presentation.Pages;

namespace RpiHealthApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ConnectionPage), typeof(ConnectionPage));
            Routing.RegisterRoute(nameof(LiveChartPage), typeof(LiveChartPage));
            Routing.RegisterRoute(nameof(HistoryPage), typeof(HistoryPage));
            Routing.RegisterRoute(nameof(RegularChartPage), typeof(RegularChartPage));
            
        }
    }
}
