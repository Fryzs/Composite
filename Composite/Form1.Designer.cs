namespace Composite
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtName = new TextBox();
            txtMaterialOrPurpose = new TextBox();
            nudPrice = new NumericUpDown();
            nudWeight = new NumericUpDown();
            nudCapacity = new NumericUpDown();
            cbType = new ComboBox();
            btnAdd = new Button();
            btnRemove = new Button();
            btnRefreshText = new Button();
            lblTotals = new Label();
            txtStructure = new TextBox();
            tv = new TreeView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(51, 35);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 0;
            // 
            // txtMaterialOrPurpose
            // 
            txtMaterialOrPurpose.Location = new Point(51, 82);
            txtMaterialOrPurpose.Name = "txtMaterialOrPurpose";
            txtMaterialOrPurpose.Size = new Size(100, 23);
            txtMaterialOrPurpose.TabIndex = 1;
            // 
            // nudPrice
            // 
            nudPrice.Location = new Point(342, 35);
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(89, 23);
            nudPrice.TabIndex = 2;
            // 
            // nudWeight
            // 
            nudWeight.Location = new Point(342, 83);
            nudWeight.Name = "nudWeight";
            nudWeight.Size = new Size(89, 23);
            nudWeight.TabIndex = 3;
            // 
            // nudCapacity
            // 
            nudCapacity.Location = new Point(342, 134);
            nudCapacity.Name = "nudCapacity";
            nudCapacity.Size = new Size(89, 23);
            nudCapacity.TabIndex = 4;
            // 
            // cbType
            // 
            cbType.FormattingEnabled = true;
            cbType.Location = new Point(51, 154);
            cbType.Name = "cbType";
            cbType.Size = new Size(113, 23);
            cbType.TabIndex = 5;
            cbType.SelectedIndexChanged += cbType_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(215, 415);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(336, 415);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(75, 23);
            btnRemove.TabIndex = 7;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnRefreshText
            // 
            btnRefreshText.Location = new Point(464, 415);
            btnRefreshText.Name = "btnRefreshText";
            btnRefreshText.Size = new Size(75, 23);
            btnRefreshText.TabIndex = 8;
            btnRefreshText.Text = "RefreshText";
            btnRefreshText.UseVisualStyleBackColor = true;
            btnRefreshText.Click += btnRefreshText_Click;
            // 
            // lblTotals
            // 
            lblTotals.AutoSize = true;
            lblTotals.Location = new Point(515, 46);
            lblTotals.Name = "lblTotals";
            lblTotals.Size = new Size(38, 15);
            lblTotals.TabIndex = 9;
            lblTotals.Text = "label1";
            // 
            // txtStructure
            // 
            txtStructure.Location = new Point(15, 210);
            txtStructure.Multiline = true;
            txtStructure.Name = "txtStructure";
            txtStructure.Size = new Size(281, 199);
            txtStructure.TabIndex = 10;
            // 
            // tv
            // 
            tv.Location = new Point(499, 64);
            tv.Name = "tv";
            tv.Size = new Size(289, 209);
            tv.TabIndex = 11;
            tv.AfterSelect += tv_AfterSelect;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(75, 17);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 12;
            label1.Text = "Назва";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 66);
            label2.Name = "label2";
            label2.Size = new Size(131, 15);
            label2.TabIndex = 13;
            label2.Text = "Додаткова інформація";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(373, 17);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 14;
            label3.Text = "Ціна";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(373, 65);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 15;
            label4.Text = "Вага";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(344, 116);
            label5.Name = "label5";
            label5.Size = new Size(87, 15);
            label5.TabIndex = 16;
            label5.Text = "Міскість секції";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tv);
            Controls.Add(txtStructure);
            Controls.Add(lblTotals);
            Controls.Add(btnRefreshText);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(cbType);
            Controls.Add(nudCapacity);
            Controls.Add(nudWeight);
            Controls.Add(nudPrice);
            Controls.Add(txtMaterialOrPurpose);
            Controls.Add(txtName);
            Name = "Form1";
            Text = "Шкатулка для прикрас";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtMaterialOrPurpose;
        private NumericUpDown nudPrice;
        private NumericUpDown nudWeight;
        private NumericUpDown nudCapacity;
        private ComboBox cbType;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnRefreshText;
        private Label lblTotals;
        private TextBox txtStructure;
        private TreeView tv;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
