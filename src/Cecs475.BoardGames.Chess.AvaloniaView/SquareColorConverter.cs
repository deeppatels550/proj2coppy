using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cecs475.BoardGames.Chess.AvaloniaView
{
    public class SquareColorConverter : IMultiValueConverter
    {
        public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            int row = (int)values[0]!;
            int col = (int)values[1]!;
            bool isSelected = (bool)values[2]!;
            bool isHovered = (bool)values[3]!;

            if (isHovered)
                return Brushes.LightGreen;

            if (isSelected)
                return Brushes.Red;

            bool isDark = (row + col) % 2 == 1;
            return isDark ? Brushes.SaddleBrown : Brushes.BurlyWood;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
