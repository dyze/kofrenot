using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using Kofrenot.Core.Sheets;
using Kofrenot.UI.Platform;
using Microsoft.Win32;

namespace Kofrenot.UI.Views;

/// <summary>
/// The preview of a text imported into a sheet (<see cref="SheetImport"/>): from the clipboard or a
/// file, split as chosen. Nothing is written here: the sheet once imported is returned. The preview is
/// drawn in SheetImportDialog.Preview.
/// </summary>
public partial class SheetImportDialog : Window
{
    private const int MaxFileMegabytes = 5;

    private readonly Sheet _into;
    private string _text = string.Empty;

    private SheetImportDialog(Window owner, string name, Sheet into)
    {
        InitializeComponent();
        Owner = owner;
        _into = into;
        HeadingText.Text = $"Import text into “{name}”";
        ReadClipboard();
    }

    /// <summary>The sheet <paramref name="into"/> with the text imported; null when cancelled.</summary>
    public static Sheet? Ask(Window owner, string name, Sheet into)
    {
        var dialog = new SheetImportDialog(owner, name, into);
        return dialog.ShowDialog() == true ? dialog._import!.Result() : null;
    }

    // A new text: its separator and header guessed, then shown.
    private void Take(string text, string source)
    {
        _text = text;
        SourceText.Text = source;
        var split = DelimitedText.Guess(text);
        TabBox.IsChecked = split.Separators.Contains('\t');
        SemicolonBox.IsChecked = split.Separators.Contains(';');
        CommaBox.IsChecked = split.Separators.Contains(',');
        SpaceBox.IsChecked = OtherBox.IsChecked = MergeBox.IsChecked = false;
        HeaderBox.IsChecked = SheetImport.GuessHeader(text, split);
        Resplit();
    }

    private TextSplit Split()
    {
        var separators = string.Concat(
            new[] { (TabBox, "\t"), (SemicolonBox, ";"), (CommaBox, ","), (SpaceBox, " "), (OtherBox, OtherText.Text) }
                .Where(choice => choice.Item1.IsChecked == true)
                .Select(choice => choice.Item2));
        return new TextSplit(separators, MergeBox.IsChecked == true);
    }

    private void ReadClipboard()
    {
        var text = WindowsClipboard.ReadText();
        Take(text, text.Length == 0 ? "No text copied: copy some, or choose a file." : "From the clipboard");
    }

    private void Clipboard_Click(object sender, RoutedEventArgs e) => ReadClipboard();

    private void File_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Import a text file",
            Filter = "Text files (*.csv;*.tsv;*.txt)|*.csv;*.tsv;*.txt|All files (*.*)|*.*",
            CheckFileExists = true,
        };
        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            if (new FileInfo(dialog.FileName).Length > MaxFileMegabytes * 1024 * 1024)
            {
                StatusText.Text = $"A sheet takes a file up to {MaxFileMegabytes} MB.";
                return;
            }

            Take(DelimitedText.Decode(File.ReadAllBytes(dialog.FileName)), Path.GetFileName(dialog.FileName));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            StatusText.Text = $"The file cannot be read: {error.Message}";
        }
    }

    private void Split_Changed(object sender, RoutedEventArgs e) => Resplit();

    private void Other_Changed(object sender, TextChangedEventArgs e)
    {
        OtherBox.IsChecked = OtherText.Text.Length > 0;
        Resplit();
    }

    private void Import_Click(object sender, RoutedEventArgs e) => DialogResult = true;

    private void Window_SourceInitialized(object? sender, EventArgs e) =>
        NativeWindows.RemoveMinimizeMaximizeButtons(new WindowInteropHelper(this).Handle);
}
