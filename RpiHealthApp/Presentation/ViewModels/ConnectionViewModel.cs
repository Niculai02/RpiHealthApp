using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RpiHealthApp.Logic.Managers;
using RpiHealthApp.Presentation.Pages;

namespace RpiHealthApp.Presentation.ViewModels
{
    public partial class ConnectionViewModel : ObservableObject
    {
        private readonly ConnectionService connectionService;

        public ConnectionViewModel(ConnectionService connectionService) 
        {
            this.connectionService = connectionService;
            this.attachToEvents();
        }

        [ObservableProperty]
        private string message = "Welcome to ConnectionPage";

        [ObservableProperty]
        private bool isScanning = false;

        [ObservableProperty]
        private bool foundDevice = false;

        [ObservableProperty]
        private bool isConnecting = false;

        [ObservableProperty]
        private bool deviceConnected = false;

        [RelayCommand]
        private async Task scanForDevice()
        {
            this.IsScanning = true;
            this.connectionService.Scan();
        }

        private async Task connectToDevice()
        {
            this.IsConnecting = true;
            await this.connectionService.Connect();
        }

        [RelayCommand]
        private async void connect()
        {
            this.IsConnecting = true;
            await this.connectionService.Connect();
        }

        [RelayCommand]
        private async Task goToLiveChart()
        {
            await Shell.Current.GoToAsync(nameof(LiveChartPage));
        }

        private void attachToEvents()
        {
            this.connectionService.ScanFinished += ConnectionService_ScanFinished;
            this.connectionService.FoundDevice += ConnectionService_FoundDevice;
            this.connectionService.DeviceConnected += ConnectionService_DeviceConnected;
        }

        private void ConnectionService_DeviceConnected(object? sender, bool e)
        {
            this.DeviceConnected = e;
            this.IsConnecting = false;
        }

        private void ConnectionService_FoundDevice(object? sender, bool e)
        {
            this.FoundDevice = e;
        }

        private void ConnectionService_ScanFinished(object? sender, bool e)
        {
            this.IsScanning = false;
        }
    }
}
