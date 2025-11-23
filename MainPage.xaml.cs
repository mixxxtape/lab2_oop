using Microsoft.Maui.Controls;
using System;
using System.Linq;
using System.Xml.Linq;
using System.IO;

namespace _lab2
{
    public partial class MainPage : ContentPage
    {
        private readonly XMLManager manager = new XMLManager();

        public MainPage()
        {
            InitializeComponent();
            StrategyPicker.SelectedIndex = 0; 
        }

        private async void BtnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                var file = await FilePicker.Default.PickAsync();
                if (file == null) return;

                manager.LoadFile(file.FullPath);

                var doc = XDocument.Load(file.FullPath);
                var attrs = doc.Descendants("book")
                               .SelectMany(b => b.Attributes().Select(a => a.Name.LocalName))
                               .Distinct()
                               .ToList();

                AttributePicker.ItemsSource = attrs;
                AttributePicker.SelectedItem = null;

                ResultLabel.Text = $"Файл завантажено: {Path.GetFileName(file.FullPath)}\nАтрибути підвантажені: {string.Join(", ", attrs)}";
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка", ex.Message, "OK");
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                manager.SelectedAttribute = AttributePicker.SelectedItem?.ToString();
                string keyword = KeywordEntry.Text ?? string.Empty;

                var results = manager.Search(keyword);

                var arr = results.ToArray();
                if (arr.Length == 0)
                {
                    ResultLabel.Text = "Нічого не знайдено.";
                }
                else
                {
                    ResultLabel.Text = string.Join("\n\n", arr);
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("Помилка", ex.Message, "OK");
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ResultLabel.Text = "";
            KeywordEntry.Text = "";
            AttributePicker.SelectedItem = null;
        }

        private async void BtnExit_Click(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Вихід", "Чи дійсно ви хочете завершити роботу з програмою?", "Так", "Ні");
            if (answer)
            {
                System.Diagnostics.Process.GetCurrentProcess().Kill();
            }
        }

        private async void BtnTransform_Click(object sender, EventArgs e)
        {
            try
            {
                var xslFile = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Оберіть XSL файл (.xsl)" });
                if (xslFile == null) return;

                var ext = Path.GetExtension(xslFile.FullPath)?.ToLowerInvariant();
                if (ext != ".xsl")
                {
                    await DisplayAlert("Помилка", "Будь ласка, оберіть файл з розширенням .xsl.", "OK");
                    return;
                }

                manager.SetXsl(xslFile.FullPath);

                if (string.IsNullOrWhiteSpace(manager.SelectedFilePath))
                {
                    await DisplayAlert("Помилка", "Спочатку оберіть XML-файл.", "OK");
                    return;
                }

                string xmlDir = Path.GetDirectoryName(manager.SelectedFilePath) ?? FileSystem.Current.AppDataDirectory;
                string output = Path.Combine(xmlDir, "output.html");

                string resultPath = manager.TransformToHtml(output);

                await DisplayAlert("Готово", $"HTML збережено: {resultPath}", "Добре");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка", ex.Message, "OK");
            }
        }

        private void StrategyPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (StrategyPicker.SelectedItem == null) return;

            var sel = StrategyPicker.SelectedItem.ToString();
            switch (sel)
            {
                case "LINQ":
                    manager.SetStrategy(new XmlStrategyLinq());
                    break;
                case "DOM":
                    manager.SetStrategy(new XmlStrategyDom());
                    break;
                case "SAX":
                    manager.SetStrategy(new XmlStrategySax());
                    break;
                default:
                    manager.SetStrategy(new XmlStrategyLinq());
                    break;
            }

            if (!string.IsNullOrWhiteSpace(manager.SelectedFilePath))
                manager.SetStrategy(manager.Strategy);
        }
    }
}