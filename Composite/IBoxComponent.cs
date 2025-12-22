using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    public interface IBoxComponent
    {
        string GetName();
        decimal GetPrice();
        double GetWeight();
        void Display(int indent, Action<string> writeLine);
    }
}
