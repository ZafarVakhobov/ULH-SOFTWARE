using System.Windows;
using Microsoft.Win32;
using ULH.Core.Language;
using ULH.Core.Text;

namespace ULH.Desktop;
public partial class MainWindow : Window
{
    private readonly UzbekTransliterator _transliterator = new(new ConservativeDictionaryClassifier());
    public MainWindow() => InitializeComponent();
    private void Convert_Click(object sender, RoutedEventArgs e)
    {
        var result = _transliterator.Convert(InputText.Text);
        OutputText.Text = result.ConvertedText;
        if (result.Warnings.Count > 0)
            MessageBox.Show("Some words were ambiguous and have been left unchanged. The language engine will be expanded with a reviewed Uzbek lexicon.", "Uzbek Latin Helper", MessageBoxButton.OK, MessageBoxImage.Information);
    }
    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(OutputText.Text)) Clipboard.SetText(OutputText.Text);
    }
    private void Upload_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Title = "Select an Office or text document", Filter = "Supported files|*.docx;*.xlsx;*.pptx;*.txt|All files|*.*" };
        if (dialog.ShowDialog() == true) MessageBox.Show("Document conversion module is scheduled for milestone 4. No file has been modified.", "Document Converter", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
