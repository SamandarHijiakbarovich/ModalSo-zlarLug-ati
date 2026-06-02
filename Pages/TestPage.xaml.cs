using Microsoft.Maui.Controls.Shapes;
using ModalLugat.Data;
using ModalLugat.Models;

namespace ModalLugat.Pages;

public partial class TestPage : ContentPage
{
    const int N = 6;
    record Question(Word Word, List<string> Options, string Answer);

    List<Question> _quiz = new();
    int _idx;
    int _score;
    bool _answered;

    public TestPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_quiz.Count == 0) StartQuiz();
    }

    void StartQuiz()
    {
        var picks = WordData.Words.OrderBy(_ => Random.Shared.Next()).Take(N).ToList();
        _quiz = picks.Select(word =>
        {
            var distractors = WordData.Words.Where(w => w.W != word.W && w.Def != word.Def)
                .OrderBy(_ => Random.Shared.Next()).Take(3).Select(w => w.Def);
            var options = distractors.Append(word.Def).Distinct().OrderBy(_ => Random.Shared.Next()).ToList();
            return new Question(word, options, word.Def);
        }).ToList();

        _idx = 0;
        _score = 0;
        QuizPanel.IsVisible = true;
        ResultPanel.IsVisible = false;
        ShowQuestion();
    }

    void ShowQuestion()
    {
        _answered = false;
        var q = _quiz[_idx];
        var cat = q.Word.Category;

        Progress.Progress = (double)_idx / _quiz.Count;
        MetaLeft.Text = $"{_idx + 1} / {_quiz.Count}-savol";
        MetaRight.Text = $"To'g'ri: {_score}";

        QuestionLabel.Text = $"“{q.Word.W}” so'zi nimani bildiradi?";
        BigWord.Text = q.Word.W;
        BigWord.TextColor = cat.Fill;
        QCatPill.BackgroundColor = cat.TintFill;
        QCatLabel.TextColor = cat.Fill;
        QCatLabel.Text = cat.Label;

        NextBtn.IsVisible = false;
        OptionsStack.Children.Clear();
        foreach (var opt in q.Options)
            OptionsStack.Children.Add(BuildOption(opt));
    }

    Border BuildOption(string text)
    {
        var lbl = new Label { Text = text, FontFamily = "Onest", FontSize = 15.5, FontAttributes = FontAttributes.None, VerticalOptions = LayoutOptions.Center };
        lbl.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#0F1B33"), Color.FromArgb("#ECF1FB"));

        var mark = new Border
        {
            WidthRequest = 26, HeightRequest = 26, StrokeThickness = 2,
            StrokeShape = new RoundRectangle { CornerRadius = 999 },
            BackgroundColor = Colors.Transparent,
            VerticalOptions = LayoutOptions.Center,
        };
        mark.SetAppThemeColor(Border.StrokeProperty, Color.FromArgb("#2E0F1B33"), Color.FromArgb("#40FFFFFF"));

        var grid = new Grid
        {
            ColumnSpacing = 13,
            ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Auto }, new ColumnDefinition { Width = GridLength.Star } },
        };
        Grid.SetColumn(mark, 0);
        Grid.SetColumn(lbl, 1);
        grid.Children.Add(mark);
        grid.Children.Add(lbl);

        var border = new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 16 },
            StrokeThickness = 1.5,
            Padding = 16,
            Content = grid,
        };
        border.SetAppThemeColor(Border.BackgroundColorProperty, Color.FromArgb("#FFFFFF"), Color.FromArgb("#141B2D"));
        border.SetAppThemeColor(Border.StrokeProperty, Color.FromArgb("#1A0F1B33"), Color.FromArgb("#26FFFFFF"));

        var tap = new TapGestureRecognizer();
        tap.Tapped += (s, e) => OnChoose(border, text, mark);
        border.GestureRecognizers.Add(tap);
        return border;
    }

    void OnChoose(Border border, string opt, Border mark)
    {
        if (_answered) return;
        _answered = true;
        var q = _quiz[_idx];
        bool correct = opt == q.Answer;
        if (correct) _score++;

        // Tanlangan variantni belgilash + to'g'ri javobni yashil qilish
        foreach (var child in OptionsStack.Children)
        {
            if (child is Border b && b.Content is Grid g && g.Children.Count > 1 && g.Children[1] is Label l)
            {
                if (l.Text == q.Answer)
                    Mark(b, "#1FA34D", "#E6F5EC", "#122A22", 0xe5ca);
                else if (b == border)
                    Mark(b, "#E0457B", "#FBE9F1", "#3A1620", 0xe5cd);
            }
        }

        MetaRight.Text = $"To'g'ri: {_score}";
        NextBtn.Text = _idx + 1 >= _quiz.Count ? "Natijani ko'rish" : "Keyingi savol";
        NextBtn.IsVisible = true;
    }

    void Mark(Border option, string accent, string tintLight, string tintDark, int glyph)
    {
        var col = Color.FromArgb(accent);
        option.Stroke = col;
        option.SetAppThemeColor(Border.BackgroundColorProperty, Color.FromArgb(tintLight), Color.FromArgb(tintDark));
        if (option.Content is Grid g && g.Children[0] is Border mark)
        {
            mark.BackgroundColor = col;
            mark.Stroke = col;
            mark.Content = new Label
            {
                FontFamily = "MaterialIcons", FontSize = 15, Text = ((char)glyph).ToString(),
                TextColor = Colors.White, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center,
            };
        }
    }

    void OnNext(object? sender, EventArgs e)
    {
        if (_idx + 1 >= _quiz.Count) { ShowResult(); return; }
        _idx++;
        ShowQuestion();
    }

    void ShowResult()
    {
        QuizPanel.IsVisible = false;
        ResultPanel.IsVisible = true;
        int pct = (int)Math.Round(100.0 * _score / _quiz.Count);
        bool great = pct >= 70;
        ScoreLabel.Text = $"{_score}/{_quiz.Count}";
        ResultTitle.Text = great ? "Ajoyib natija!" : "Yaxshi urinish!";
        ResultMsg.Text = great ? "Modal so'zlarni puxta bilasiz." : "Yana mashq qiling — har gal yaxshilanadi.";
    }

    void OnRestart(object? sender, EventArgs e) => StartQuiz();
}
