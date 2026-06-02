using ModalLugat.Data;
using ModalLugat.Models;

namespace ModalLugat.Services;

/// <summary>Sevimli so'zlarni qurilma xotirasida (Preferences) saqlaydi — offline.</summary>
public static class FavoritesService
{
    const string Key = "ml_favs";
    static HashSet<string> _favs = new();

    /// <summary>Ilova ishga tushganda chaqiriladi: xotiradan o'qiydi va so'zlarga belgilaydi.</summary>
    public static void Load()
    {
        var raw = Preferences.Get(Key, "");
        _favs = string.IsNullOrEmpty(raw)
            ? new HashSet<string>()
            : new HashSet<string>(raw.Split('|', StringSplitOptions.RemoveEmptyEntries));

        foreach (var w in WordData.Words)
            w.IsFavorite = _favs.Contains(w.W);
    }

    public static bool IsFav(string word) => _favs.Contains(word);

    /// <summary>Sevimlilikni yoqib-o'chiradi va xotiraga saqlaydi.</summary>
    public static void Toggle(Word word)
    {
        if (_favs.Contains(word.W))
        {
            _favs.Remove(word.W);
            word.IsFavorite = false;
        }
        else
        {
            _favs.Add(word.W);
            word.IsFavorite = true;
        }
        Save();
    }

    public static IEnumerable<Word> All() => WordData.Words.Where(w => _favs.Contains(w.W));

    static void Save() => Preferences.Set(Key, string.Join("|", _favs));
}
