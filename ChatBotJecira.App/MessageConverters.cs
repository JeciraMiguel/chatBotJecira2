using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using ChatBotJecira.Core.Models;

namespace ChatBotJecira.App
{
    /// <summary>Bot messages align left, user messages align right.</summary>
    public class SenderToAlignmentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
            => (value is Sender s && s == Sender.User)
                ? HorizontalAlignment.Right
                : HorizontalAlignment.Left;

        public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Bubble background colour per sender (cyber theme).</summary>
    public class SenderToBackgroundConverter : IValueConverter
    {
        private static readonly Brush Bot =
            new SolidColorBrush(Color.FromRgb(0x2A, 0x18, 0x22));   // dark mauve
        private static readonly Brush UserBrush =
            new SolidColorBrush(Color.FromRgb(0xFF, 0x4F, 0xA3));   // hot pink accent

        public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
            => (value is Sender s && s == Sender.User) ? UserBrush : Bot;

        public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Text colour per sender.</summary>
    public class SenderToForegroundConverter : IValueConverter
    {
        private static readonly Brush Bot =
            new SolidColorBrush(Color.FromRgb(0xFF, 0xD6, 0xEC));   // soft pink
        private static readonly Brush UserBrush = Brushes.White;

        public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
            => (value is Sender s && s == Sender.User) ? UserBrush : Bot;

        public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
