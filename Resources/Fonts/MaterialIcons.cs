namespace ModalLugat.Resources.Fonts;

/// <summary>Material Icons glif kodlari (MaterialIcons.ttf). Code-behind'da ishlatish uchun.</summary>
public static class MI
{
    static string G(int code) => ((char)code).ToString();

    public static readonly string Search         = G(0xe8b6);
    public static readonly string Home           = G(0xe88a);
    public static readonly string List           = G(0xe241); // format_list_bulleted
    public static readonly string Favorite       = G(0xe87d);
    public static readonly string FavoriteBorder = G(0xe87e);
    public static readonly string ChevronRight   = G(0xe5cc);
    public static readonly string ArrowBack      = G(0xe5c4);
    public static readonly string VolumeUp       = G(0xe050);
    public static readonly string Shuffle        = G(0xe043);
    public static readonly string Close          = G(0xe5cd);
    public static readonly string Refresh        = G(0xe5d5);
    public static readonly string Check          = G(0xe5ca);
    public static readonly string Star           = G(0xe838);
    public static readonly string School         = G(0xe80c);
    public static readonly string Sun            = G(0xe430); // wb_sunny
    public static readonly string Moon           = G(0xe3a8); // brightness_4
    public static readonly string Book           = G(0xe865); // menu_book
}
