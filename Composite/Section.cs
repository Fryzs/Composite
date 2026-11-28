using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    public class Section : BoxComposite
    {
        public int Capacity { get; }

        public Section(string name, int capacity)
            : base(name)
        {
            Capacity = capacity;
        }

        public bool IsFull => Children.Count >= Capacity;

        public override void Add(IBoxComponent component)
        {
            // Раніше місткість лише показувалась, а додавати можна було без обмежень.
            if (IsFull)
                throw new InvalidOperationException($"Секція «{_name}» заповнена (місткість {Capacity}).");
            base.Add(component);
        }

        protected override string DisplayHeader() =>
            $"▦ Секція: {_name} | Місткість: {Capacity}";
    }
}
