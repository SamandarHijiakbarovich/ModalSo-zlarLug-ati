using System.Globalization;

namespace ModalLugat.Converters;

/// <summary>Sevimli bo'lsa to'ldirilgan yurak (favorite), aks holda kontur (favorite_border) glifi.</summary>
public class FavGlyphConverter : IValueConverter
{
    static readonly string Filled = ((char)0xe87d).ToString();
    static readonly string Border = ((char)0xe87e).ToString();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => (value is bool b && b) ? Filled : Border;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Sevimli bo'lsa pushti (#E0457B), aks holda kulrang qaytaradi.</summary>
public class FavColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => (value is bool b && b) ? Color.FromArgb("#E0457B") : Color.FromArgb("#93A0B7");

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>true -> false, false -> true.</summary>
public class InvertBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;
}

/// <summary>Bo'sh bo'lmagan matn -> true (ko'rsatish uchun).</summary>
public class StringNotEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is string s && !string.IsNullOrWhiteSpace(s);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
