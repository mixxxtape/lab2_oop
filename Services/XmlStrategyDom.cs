using System;
using System.Collections.Generic;
using System.Xml;

namespace _lab2
{
    public class XmlStrategyDom : IXmlStrategy
    {
        private XmlDocument? doc;

        public void Parse(string xmlPath)
        {
            doc = new XmlDocument();
            doc.Load(xmlPath);
        }

        public IEnumerable<string> Search(string attributeName, string keyword)
        {
            if (doc == null) yield break;
            attributeName ??= string.Empty;
            keyword ??= string.Empty;

            var nodes = doc.SelectNodes("/library/book");
            if (nodes == null) yield break;

            foreach (XmlNode node in nodes)
            {
                if (!string.IsNullOrEmpty(attributeName))
                {
                    var attr = node.Attributes?[attributeName];
                    if (attr != null && attr.Value.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                        yield return node.OuterXml;
                }
                else
                {
                    if (!string.IsNullOrEmpty(node.InnerText) && node.InnerText.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                        yield return node.OuterXml;
                }
            }
        }
    }
}