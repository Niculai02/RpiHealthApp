using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RpiHealthApp.Presentation.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RpiHealthApp.Presentation.ViewModels
{
    public partial class IntroViewModel : ObservableObject
    {

        public IntroViewModel() 
        {
            
        }

        [RelayCommand]
        private async Task goToConnectionPage()
        {
            await Shell.Current.GoToAsync(nameof(ConnectionPage));
        }

        [RelayCommand]
        private async Task goToHistoryPage()
        {
            await Shell.Current.GoToAsync(nameof(HistoryPage));
        }
    }
}
