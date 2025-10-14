using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore.Defaults;
using LiveChartsCore.Kernel.Events;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView.Drawing;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;

namespace RpiHealthApp.Presentation.ViewModels
{
    public partial class RegularChartViewModel : ObservableObject
    {

        [ObservableProperty]
        private bool isDown = false;

        [ObservableProperty]
        private ISeries[] series = new ISeries[] { };

        [ObservableProperty]
        private Axis[] scrollableAxes = new Axis[] { };

        [ObservableProperty]
        private ISeries[] scrollbarSeries = new ISeries[] { };

        [ObservableProperty]
        private Axis[] invisibleX = new Axis[] { };

        [ObservableProperty]
        private Axis[] invisibleY = new Axis[] { };

        [ObservableProperty]
        private LiveChartsCore.Measure.Margin margin = new LiveChartsCore.Measure.Margin();

        [ObservableProperty]
        private RectangularSection[] thumbs = new RectangularSection[] { };

        private List<int> adcValues = new List<int>();

        public RegularChartViewModel(List<int> values)
        {
            this.InitializeChart(new List<int>() { 1, 2, 3, 45,3, 2, 1 });
            ContentPage cp = (ContentPage)AppShell.Current.CurrentPage;
        }

        [RelayCommand]
        public void ChartUpdated(ChartCommandArgs args)
        {
            var cartesianChart = (ICartesianChartView<SkiaSharpDrawingContext>)args.Chart;
            var x = cartesianChart.XAxes.First();
            var thumb = Thumbs[0];
            thumb.Xi = x.MinLimit;
            thumb.Xj = x.MaxLimit;
        }

        [RelayCommand]
        public void PointerDown(PointerCommandArgs args)
        {
            isDown = true;
        }

        [RelayCommand]
        public void PointerMove(PointerCommandArgs args)
        {
            if (!isDown) return;

            var chart = (ICartesianChartView<SkiaSharpDrawingContext>)args.Chart;
            var positionInData = chart.ScalePixelsToData(args.PointerPosition);

            var thumb = Thumbs[0];
            var currentRange = thumb.Xj - thumb.Xi;

            thumb.Xi = positionInData.X - currentRange / 2;
            thumb.Xj = positionInData.X + currentRange / 2;

            ScrollableAxes[0].MinLimit = thumb.Xi;
            ScrollableAxes[0].MaxLimit = thumb.Xj;
        }

        [RelayCommand]
        public void PointerUp(PointerCommandArgs args)
        {
            isDown = false;
        }

        private void InitializeChart(List<int> adcValues)
        {
            ObservableCollection<ObservablePoint> observableAdcValues = new ObservableCollection<ObservablePoint>();

            for (int i = 0; i < adcValues.Count; i++)
            {
                observableAdcValues.Add(new ObservablePoint(i, adcValues[i]));
            }

            Series = new ISeries[]
                {
                    new LineSeries<ObservablePoint>
                    {
                        Values = observableAdcValues,
                        GeometryStroke = null,
                        GeometryFill = null,
                        DataPadding = new(0, 1)
                    }
                };

            ScrollbarSeries = new ISeries[]
                {
                    new LineSeries<ObservablePoint>
                    {
                        Values = observableAdcValues,
                        GeometryStroke = null,
                        GeometryFill = null,
                        DataPadding = new(0, 1),
                        Fill = new SolidColorPaint(SKColors.Transparent),
                        Stroke = new SolidColorPaint(new SKColor(167, 32, 44, 1))

                    }
                };

            ScrollableAxes = new[] { new Axis() };

            Thumbs = new[]
                {
                    new RectangularSection
                        {
                            Fill = new SolidColorPaint(new SKColor(167, 32, 44, 1))
                        }
                };

            InvisibleX = new[] { new Axis { IsVisible = false } };
            InvisibleY = new[] { new Axis { IsVisible = false } };

            var auto = LiveChartsCore.Measure.Margin.Auto;
            Margin = new(100, auto, 50, auto);
        }


    }
}
