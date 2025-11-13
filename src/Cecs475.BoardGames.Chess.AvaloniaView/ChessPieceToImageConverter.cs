using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Cecs475.BoardGames.Chess.Model;
using System;
using System.Globalization;

namespace Cecs475.BoardGames.Chess.AvaloniaView
{
    public class ChessPieceToImageConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not ChessPiece piece || piece.PieceType == ChessPieceType.Empty)
                return null;

            string color = piece.Player == 1 ? "white" : "black";
            string name = piece.PieceType.ToString().ToLower();

            var uri = new Uri($"avares://Cecs475.BoardGames.Chess.AvaloniaView/Resources/{color}{name}.png");
            return new Bitmap(AssetLoader.Open(uri));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
