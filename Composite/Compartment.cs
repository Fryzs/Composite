using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    public class Compartment : BoxComposite
    {
        public string Purpose { get; }

        public Compartment(string name, string purpose)
            : base(name)
        {
            Purpose = purpose;
        }

        protected override string DisplayHeader() =>
            $"▣ Відділення: {_name} | Для: {Purpose}";
    }
}
