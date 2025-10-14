using RpiHealthApp.Presentation.ViewModels;

namespace RpiHealthApp.Presentation.Pages;

[XamlCompilation(XamlCompilationOptions.Compile)]
public partial class RegularChartPage : ContentPage
{
	public RegularChartPage(HistoryViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

    object SOToRestore { get; set; }


    protected override void OnAppearing()
    {
        base.OnAppearing();

#if ANDROID
            SOToRestore = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity.RequestedOrientation;
            Microsoft.Maui.ApplicationModel.Platform.CurrentActivity.RequestedOrientation = Android.Content.PM.ScreenOrientation.Landscape;
#endif
    }

    private void Redraw()
    {

    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

#if ANDROID
            if (SOToRestore is Android.Content.PM.ScreenOrientation SO) Microsoft.Maui.ApplicationModel.Platform.CurrentActivity.RequestedOrientation = Android.Content.PM.ScreenOrientation.Portrait;
#endif
    }
}