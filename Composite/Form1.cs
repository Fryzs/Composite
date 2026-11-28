namespace Composite
{
    public partial class Form1 : Form
    {
        private const string TypeCompartment = "Відділення";
        private const string TypeSection = "Секція";
        private const string TypeItem = "Прикраса";

        private JewelryBox _root = null!;

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);

            // Типові межі NumericUpDown (0–100, без дробів) не дозволяли ввести
            // ні ціну на зразок 12000, ні вагу 3.2 г.
            nudPrice.Maximum = 10_000_000m;
            nudPrice.DecimalPlaces = 2;
            nudWeight.Maximum = 100_000m;
            nudWeight.DecimalPlaces = 2;
            nudWeight.Increment = 0.1m;
            nudCapacity.Minimum = 1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbType.Items.Clear();
            cbType.Items.AddRange(new object[] { TypeCompartment, TypeSection, TypeItem });
            cbType.SelectedIndex = 0;

            _root = new JewelryBox("Шкатулка №1", "дерево", true);

            var compRings = new Compartment("Відділення A", "кільця");
            compRings.Add(new JewelryItem("Кільце", "золото", 12000m, 3.2));

            var compEarrings = new Compartment("Відділення B", "сережки");
            var sec1 = new Section("Секція 1", 10);
            sec1.Add(new JewelryItem("Сережки-гвоздики", "срібло", 950m, 1.4));
            compEarrings.Add(sec1);

            _root.Add(compRings);
            _root.Add(compEarrings);

            RenderTree(_root);
            UpdateTotalsAndText();
        }

        // ═══════════════════════════════════════════════════════════════════════
        //  Дерево
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>Перебудовує дерево і виділяє вузол <paramref name="select"/>.</summary>
        private void RenderTree(IBoxComponent select)
        {
            tv.BeginUpdate();
            tv.Nodes.Clear();
            var rootNode = CreateNode(_root);
            tv.Nodes.Add(rootNode);
            tv.ExpandAll();
            tv.SelectedNode = FindNode(rootNode, select) ?? rootNode;
            tv.EndUpdate();
        }

        private static TreeNode? FindNode(TreeNode node, IBoxComponent component)
        {
            if (node.Tag == component) return node;
            foreach (TreeNode child in node.Nodes)
            {
                var found = FindNode(child, component);
                if (found != null) return found;
            }
            return null;
        }

        private TreeNode CreateNode(IBoxComponent component)
        {
            var node = new TreeNode(GetNodeText(component)) { Tag = component };
            if (component is BoxComposite composite)
            {
                foreach (var child in composite.Children)
                    node.Nodes.Add(CreateNode(child));
            }
            return node;
        }

        private static string GetNodeText(IBoxComponent c) => c switch
        {
            JewelryBox box => $"Шкатулка: {box.GetName()}",
            Compartment comp => $"Відділення: {comp.GetName()}",
            Section sec => $"Секція: {sec.GetName()} ({sec.Children.Count}/{sec.Capacity})",
            JewelryItem item => $"Прикраса: {item.GetName()}",
            _ => c.GetName(),
        };

        // ═══════════════════════════════════════════════════════════════════════
        //  Додавання / видалення
        // ═══════════════════════════════════════════════════════════════════════

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (tv.SelectedNode?.Tag is not BoxComposite target)
            {
                MessageBox.Show(this, "Оберіть у дереві шкатулку, відділення або секцію (не прикрасу).", "Додавання");
                return;
            }

            string type = cbType.SelectedItem?.ToString() ?? TypeItem;
            string name = txtName.Text.Trim();
            string extra = txtMaterialOrPurpose.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(this, "Введіть назву.", "Додавання");
                txtName.Focus();
                return;
            }

            IBoxComponent newComponent = type switch
            {
                TypeCompartment => new Compartment(name, string.IsNullOrWhiteSpace(extra) ? "загальне" : extra),
                TypeSection => new Section(name, (int)nudCapacity.Value),
                _ => new JewelryItem(name, string.IsNullOrWhiteSpace(extra) ? "невідомо" : extra,
                                     nudPrice.Value, (double)nudWeight.Value),
            };

            try
            {
                target.Add(newComponent);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Додавання", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Виділення лишається на тому ж контейнері, тож можна додавати далі.
            RenderTree(target);
            UpdateTotalsAndText();
            txtName.Clear();
            txtName.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var node = tv.SelectedNode;
            if (node == null) return;
            if (node.Parent == null)
            {
                MessageBox.Show(this, "Шкатулку (корінь) видаляти не можна.", "Видалення");
                return;
            }

            if (node.Parent.Tag is not BoxComposite parent || node.Tag is not IBoxComponent current) return;

            parent.Remove(current);
            RenderTree(parent);
            UpdateTotalsAndText();
        }

        // ═══════════════════════════════════════════════════════════════════════
        //  Підсумки
        // ═══════════════════════════════════════════════════════════════════════

        private void tv_AfterSelect(object sender, TreeViewEventArgs e) => UpdateTotalsAndText();

        private void btnRefreshText_Click(object sender, EventArgs e) => UpdateTotalsAndText();

        private void cbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string? type = cbType.SelectedItem?.ToString();
            nudPrice.Enabled = type == TypeItem;
            nudWeight.Enabled = type == TypeItem;
            nudCapacity.Enabled = type == TypeSection;
            txtMaterialOrPurpose.Enabled = type != TypeSection; // секції матеріал/призначення не потрібні
        }

        private void UpdateTotalsAndText()
        {
            lblTotals.Text = $"Разом у шкатулці: Ціна = {_root.GetPrice()} | Вага = {_root.GetWeight():0.###}";
            var lines = new List<string>();
            _root.Display(0, lines.Add);
            txtStructure.Lines = lines.ToArray();
        }
    }
}
