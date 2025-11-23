using System;
using System.IO;
using System.Xml.Xsl;

namespace _lab2
{
    public class HtmlTransformer
    {
        private readonly string xslPath;

        public HtmlTransformer(string xslPath)
        {
            this.xslPath = xslPath ?? throw new ArgumentNullException(nameof(xslPath));
        }

        public void Transform(string xmlPath, string outputHtmlPath)
        {
            if (string.IsNullOrWhiteSpace(xslPath))
                throw new ArgumentException("XSL path is not set.", nameof(xslPath));

            if (!File.Exists(xslPath))
                throw new FileNotFoundException($"XSL file not found: {xslPath}", xslPath);

            if (string.IsNullOrWhiteSpace(xmlPath) || !File.Exists(xmlPath))
                throw new FileNotFoundException($"XML file not found: {xmlPath}", xmlPath);

            var xslt = new XslCompiledTransform();
            xslt.Load(xslPath);

            var outDir = Path.GetDirectoryName(outputHtmlPath);
            if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
                Directory.CreateDirectory(outDir);

            xslt.Transform(xmlPath, outputHtmlPath);
        }
    }
}