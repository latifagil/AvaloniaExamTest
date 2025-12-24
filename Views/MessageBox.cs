using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using System;
using System.Threading.Tasks;

namespace CafeAvalonia.Views
{
    public class MessageBox : Window
    {
        public MessageBox(string title, string message, bool isError = false)
        {
            Title = title;
            Width = 350;
            Height = 180;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = isError ? Brushes.LightCoral : Brushes.LightGreen;
            Foreground = isError ? Brushes.White : Brushes.Black;
            BorderBrush = isError ? Brushes.DarkRed : Brushes.DarkGreen;
            BorderThickness = new Thickness(2);

            var messageTextBlock = new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10),
                FontSize = 16,
                FontWeight = FontWeight.SemiBold
            };

            var okButton = new Button
            {
                Content = "ОК",
                HorizontalAlignment = HorizontalAlignment.Center,
                Width = 80,
                Height = 35,
                Margin = new Thickness(0, 10, 0, 0),
                Background = isError ? Brushes.DarkRed : Brushes.DarkGreen,
                Foreground = Brushes.White,
                CornerRadius = new CornerRadius(5)
            };
            okButton.Click += (s, e) => Close();

            Content = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Vertical,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                Children = { messageTextBlock, okButton }
            };
        }

        public async Task ShowDialog(Window owner)
        {
            await Dispatcher.UIThread.InvokeAsync(() => base.ShowDialog(owner));
        }

        public static async Task Show(Window owner, string title, string message, bool isError = false)
        {
            var msgBox = new MessageBox(title, message, isError);
            await msgBox.ShowDialog(owner);
        }
    }
}