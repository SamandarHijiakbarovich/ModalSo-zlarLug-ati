using ModalLugat.Models;

namespace ModalLugat.Services;

/// <summary>So'z tafsilotiga o'tish va "so'nggi ko'rilgan" ro'yxatini boshqaradi.</summary>
public static class NavHelper
{
    public static readonly List<Word> Recent = new();

    public static async Task OpenWord(Word word)
    {
        // So'nggi ko'rilganlar ro'yxatini yangilash (takrorni olib tashlab, boshiga qo'shish)
        Recent.RemoveAll(w => w.W == word.W);
        Recent.Insert(0, word);
        if (Recent.Count > 8) Recent.RemoveRange(8, Recent.Count - 8);

        var nav = new Dictionary<string, object> { ["word"] = word };
        await Shell.Current.GoToAsync("detail", nav);
    }

    /// <summary>Berilgan toifaga tegishli so'zlarni A–Z sahifasida ko'rsatish uchun filtr.</summary>
    public static string? CategoryFilter { get; set; }
}
