using System;
using System.Collections.Generic;
using System.IO;

namespace _lab2
{
    public class XMLManager
    {
        public string? SelectedFilePath { get; private set; }
        public string? SelectedAttribute { get; set; }

        public IXmlStrategy Strategy { get; private set; }
        public HtmlTransformer? Transformer { get; private set; }

        public XMLManager()
        {
            Strategy = new XmlStrategyLinq();
        }

        public void LoadFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new ArgumentException("Invalid file path.", nameof(path));

            SelectedFilePath = path;
            Strategy.Parse(path);
        }

        public void SetStrategy(IXmlStrategy strategy)
        {
            Strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
            if (SelectedFilePath != null)
                Strategy.Parse(SelectedFilePath);
        }

        public IEnumerable<string> Search(string? keyword)
        {
            string k = keyword ?? string.Empty;
            string a = SelectedAttribute ?? string.Empty;
            return Strategy.Search(a, k);
        }

        public void SetXsl(string xslPath)
        {
            if (string.IsNullOrWhiteSpace(xslPath))
                throw new ArgumentException("XSL path is required.", nameof(xslPath));
            if (!File.Exists(xslPath))
                throw new FileNotFoundException("XSL not found", xslPath);

            Transformer = new HtmlTransformer(xslPath);
        }

        public string TransformToHtml(string? outputPath = null)
        {
            if (Transformer == null)
                throw new InvalidOperationException("XSL transformer is not set. Call SetXsl(...) first.");
            if (string.IsNullOrWhiteSpace(SelectedFilePath))
                throw new InvalidOperationException("XML file is not selected.");

            string outPath;
            if (!string.IsNullOrWhiteSpace(outputPath))
            {
                outPath = outputPath!;
            }
            else
            {
                var dir = Path.GetDirectoryName(SelectedFilePath) ?? Directory.GetCurrentDirectory();
                outPath = Path.Combine(dir, "output.html");
            }

            Transformer.Transform(SelectedFilePath, outPath);
            return outPath;
        }
    }
}

