using Shiny.BluetoothLE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace RpiHealthApp.Logic.Managers
{
    public class ConnectionService
    {
        private RpiDevice rpiDevice;
        private readonly IBleManager bleManager;
        private IDisposable scanSub;

        public event EventHandler<bool> ScanFinished;
        public event EventHandler<bool> FoundDevice;
        public event EventHandler<bool> DeviceConnected;

        public ConnectionService(IBleManager bleManager, RpiDevice rpiDevice) 
        {
            this.bleManager = bleManager;
            this.rpiDevice = rpiDevice;
            this.attachToEvents();
        }

        public async void Scan()
        {
            if (this.bleManager == null)
            {
                Console.WriteLine("BleManager is null");
                return;
            }

            if (bleManager.IsScanning)
            {
                this.StopScan();
            }
            else
            {
                this.scanSub = this.bleManager
                    .Scan()
                    .Buffer(TimeSpan.FromSeconds(5))
                    .Where(x => x?.Any() ?? false)
                    .Subscribe(async results =>
                    {
                        StopScan();
                        int i = 0;

                        var validResult = results.Where(x => x.Peripheral.Uuid == this.rpiDevice.GetDeviceUUID()).LastOrDefault();

                        if (validResult != null)
                        {
                            Console.WriteLine("Found rpi device");
                            this.rpiDevice.SetPeripheralDevice(validResult.Peripheral);
                            this.FoundDevice.Invoke(this, true);
                        }
                        else
                        {
                            this.FoundDevice.Invoke(this, false);
                        }
                    });
            }
        }

        public async Task Connect()
        {
            if (this.rpiDevice == null)
            {
                Console.WriteLine("No device found!");
                return;
            }

            if (!this.rpiDevice.IsConnected())
            {
                await this.rpiDevice.Connect();
            }
        }

        public async void OnScanResult(IList<ScanResult> results)
        {
            StopScan();
            int i = 0;

            var validResult = results.Where(x => x.Peripheral.Uuid == this.rpiDevice.GetDeviceUUID()).LastOrDefault();

            if (validResult != null)
            {
                Console.WriteLine("Found rpi device");
                this.rpiDevice.SetPeripheralDevice(validResult.Peripheral);
                this.FoundDevice.Invoke(this, true);
            }
            else
            {
                this.FoundDevice.Invoke(this, false);
            }
        }

        private void attachToEvents()
        {
            this.rpiDevice.DeviceConnected += RpiDevice_DeviceConnected;
        }

        private void RpiDevice_DeviceConnected(object? sender, bool e)
        {
            this.DeviceConnected.Invoke(this, e);
        }

        private void StopScan()
        {
            this.ScanFinished.Invoke(this, true);
            this.scanSub?.Dispose();
            this.scanSub = null;

        }
    }

    
}
