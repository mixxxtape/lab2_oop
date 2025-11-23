using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace _lab2
{
    public class XmlStrategySax : IXmlStrategy
    {
        private string? xmlPath;

        public void Parse(string xmlPath)
        {
            if (string.IsNullOrWhiteSpace(xmlPath) || !System.IO.File.Exists(xmlPath))
                throw new ArgumentException("Invalid xml path.", nameof(xmlPath));
            this.xmlPath = xmlPath;
        }

        public IEnumerable<string> Search(string attributeName, string keyword)
        {
            if (string.IsNullOrEmpty(xmlPath)) yield break;
            attributeName ??= string.Empty;
            keyword ??= string.Empty;

            using var reader = XmlReader.Create(xmlPath, new XmlReaderSettings { IgnoreComments = true, IgnoreWhitespace = true });

            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && reader.Name == "book")
                {
                    bool match = false;

                    if (!string.IsNullOrEmpty(attributeName))
                    {
                        if (reader.HasAttributes)
                        {
                            var val = reader.GetAttribute(attributeName);
                            if (!string.IsNullOrEmpty(val) && val.Equals(keyword, StringComparison.OrdinalIgnoreCase))
                                match = true;
                        }
                    }

                    if (match)
                    {
                        var outer = XNode.ReadFrom(reader) as XElement;
                        if (outer != null)
                            yield return outer.ToString();
                    }
                }
            }
        }

    }
}