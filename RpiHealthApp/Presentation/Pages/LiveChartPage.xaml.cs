using RpiHealthApp.Presentation.ViewModels;
namespace RpiHealthApp.Presentation.Pages;

public partial class LiveChartPage : ContentPage
{
	public LiveChartPage(LiveChartViewModel vm)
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

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

#if ANDROID
            if (SOToRestore is Android.Content.PM.ScreenOrientation SO) Microsoft.Maui.ApplicationModel.Platform.CurrentActivity.RequestedOrientation = Android.Content.PM.ScreenOrientation.Portrait;
#endif
    }
}