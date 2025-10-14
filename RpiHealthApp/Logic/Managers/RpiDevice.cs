using RpiHealthApp.Logic.Helpers;
using Shiny.BluetoothLE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RpiHealthApp.Logic.Managers
{
    public class RpiDevice
    {
        private static string deviceUUID = "00000000-0000-0000-0000-b827eb6bfabb";
        private static string serviceUUID = "0000180d-0000-1000-8000-00805f9b34fb";
        private static string ecgCharacteristicUUID = "645740cd-7ee9-4f04-8dcd-ec55496b42c8";

        private IPeripheral? rpi;
        private IDisposable? disposableSubscription;
        DatabaseService databaseService;

        private bool firstPacket;
        private int dataIndex;
        private System.Timers.Timer timer;
        private List<int> receivedValues = new List<int>();
        private List<int> receivedHrValues = new List<int>();
        private List<int> receivedSpO2Values = new List<int>();

        public event EventHandler<bool> DeviceConnected;
        public event EventHandler<List<int>> NewData;
        public RpiDevice(DatabaseService databaseService) 
        {
            this.databaseService = databaseService;
            this.firstPacket = true;
            this.dataIndex = 0;
        }

        public bool IsConnected()
        {
            if (this.rpi != null)
            {
                return this.rpi.IsConnected();
            }

            return false;
        }

        public string GetDeviceUUID()
        {
            return deviceUUID;
        }

        public void SetPeripheralDevice(IPeripheral peripheral)
        {
            this.rpi = peripheral;
        }

        public async Task Connect()
        {
            if (this.rpi == null)
            {
                Console.WriteLine("No device found");
                return;
            }

            if(!this.rpi.IsConnected()) 
            {
                try
                {
                    await this.rpi.WithConnectIf(new ConnectionConfig
                    {
                        AutoConnect = false,
                    }).Finally(async () =>
                    {
                        if(this.rpi.IsConnected())
                        {
                            var bytes = await this.rpi.TryRequestMtuAsync(100);
                            this.DeviceConnected.Invoke(new object(), true);
                        }
                        else
                        {
                            this.DeviceConnected.Invoke(new object(), false);
                        }

                    });
                }
                catch (Exception ex)
                {

                    Console.WriteLine($"Failed to connect {ex}");
                }
            }
        }

        public void FindCharacteristicAndSubscribe()
        {
            if(this.rpi == null)
            {
                Console.WriteLine("Device not found");
                return;
            }

            if (!this.rpi.IsConnected())
            {
                Console.WriteLine("Device not connected");
                return;
            }

            var deviceCharacteristics = this.rpi.GetCharacteristicsAsync(serviceUUID);
            deviceCharacteristics.Wait();

            var characteristic = deviceCharacteristics.Result.Where(x => x.Uuid == ecgCharacteristicUUID).LastOrDefault();

            if (characteristic != null && characteristic.CanNotify())
            {
                this.disposableSubscription = this.rpi.NotifyCharacteristic(characteristic).Subscribe(dataProcessor);
            }
        }

        public async void Unsubscribe()
        {
            this.disposableSubscription?.Dispose();
            this.disposableSubscription = null;

            int averageHr = (int)Queryable.Average(this.receivedHrValues.AsQueryable());
            int averageSpO2 = (int)Queryable.Average(this.receivedSpO2Values.AsQueryable());

            for(int i = 0; i<this.receivedValues.Count; i++)
            {
                if (this.receivedValues[i] > 1023)
                {
                    this.receivedValues[i] = 1023;
                }
            }

            await this.databaseService.InsertRecord(Serializer.SerializeList(this.receivedValues), averageHr, averageSpO2);
            this.receivedValues = new List<int> { 0 };
            this.receivedHrValues = new List<int>();
            this.receivedSpO2Values = new List<int>();
        }

        private void dataProcessor(BleCharacteristicResult result)
        {
            var adcValues = new List<int>();
            Console.WriteLine($"BPM: {result.Data[0]}, SpO2: {result.Data[1]}");

            if(result.Data[0] != 0)
            {
                this.receivedHrValues.Add(result.Data[0]);
            }

            if (result.Data[1] != 0)
            {
                this.receivedSpO2Values.Add(result.Data[1]);
            }

            adcValues.Add(result.Data[0]);
            adcValues.Add(result.Data[1]);

            for (int i = 2; i <= 80; i += 2)
            {
                int value = (result.Data[i] & 0xFF) | ((result.Data[i + 1] & 0xFF) << 8);
                adcValues.Add(value);
                this.receivedValues.Add(value);
            }

            this.NewData.Invoke(this, adcValues);
        }

        private void Timer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            this.NewData.Invoke(this, this.receivedValues.Skip(this.dataIndex).Take(10).ToList());
            this.dataIndex += 10;
        }
    }
}
