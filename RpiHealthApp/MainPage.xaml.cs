using RpiHealthApp.Presentation.ViewModels;

namespace RpiHealthApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage(IntroViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }

}
