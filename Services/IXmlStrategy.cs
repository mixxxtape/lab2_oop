using System.Collections.Generic;

namespace _lab2
{
    public interface IXmlStrategy
    {
        void Parse(string xmlPath);

        IEnumerable<string> Search(string attributeName, string keyword);
    }
}