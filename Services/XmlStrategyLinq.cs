using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace _lab2
{
    public class XmlStrategyLinq : IXmlStrategy
    {
        private XDocument? doc;

        public void Parse(string xmlPath)
        {
            doc = XDocument.Load(xmlPath);
        }

        public IEnumerable<string> Search(string attributeName, string keyword)
        {
            if (doc == null) yield break;
            attributeName ??= string.Empty;
            keyword ??= string.Empty;
            var books = doc.Descendants("book");

            foreach (var book in books)
            {
                if (!string.IsNullOrEmpty(attributeName))
                {
                    var attr = book.Attribute(attributeName);
                    if (attr != null && attr.Value.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                        yield return book.ToString();
                }
                else
                {
                    if (!string.IsNullOrEmpty(book.Value) && book.Value.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                        yield return book.ToString();
                }
            }
        }
    }
}