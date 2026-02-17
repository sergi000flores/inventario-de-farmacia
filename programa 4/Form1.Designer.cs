namespace programa_4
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
            labelId = new Label();
            labelName = new Label();
            labelQty = new Label();
            labelPrice = new Label();
            textBoxId = new TextBox();
            textBoxName = new TextBox();
            textBoxQty = new TextBox();
            textBoxPrice = new TextBox();
            buttonAdd = new Button();
            buttonGet = new Button();
            buttonList = new Button();
            comboBoxStorage = new ComboBox();
            labelStorage = new Label();
            listBoxOutput = new ListBox();
            SuspendLayout();
            // 
            // labelId
            // 
            labelId.AutoSize = true;
            labelId.Location = new Point(12, 15);
            labelId.Name = "labelId";
            labelId.Size = new Size(17, 15);
            labelId.TabIndex = 0;
            labelId.Text = "Id";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 45);
            labelName.Name = "labelName";
            labelName.Size = new Size(51, 15);
            labelName.TabIndex = 1;
            labelName.Text = "Nombre";
            // 
            // labelQty
            // 
            labelQty.AutoSize = true;
            labelQty.Location = new Point(12, 75);
            labelQty.Name = "labelQty";
            labelQty.Size = new Size(53, 15);
            labelQty.TabIndex = 2;
            labelQty.Text = "cantidad";
            labelQty.Click += labelQty_Click;
            // 
            // labelPrice
            // 
            labelPrice.AutoSize = true;
            labelPrice.Location = new Point(12, 105);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new Size(40, 15);
            labelPrice.TabIndex = 3;
            labelPrice.Text = "Precio";
            // 
            // textBoxId
            // 
            textBoxId.Location = new Point(90, 12);
            textBoxId.Name = "textBoxId";
            textBoxId.Size = new Size(150, 23);
            textBoxId.TabIndex = 4;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(90, 42);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(150, 23);
            textBoxName.TabIndex = 5;
            // 
            // textBoxQty
            // 
            textBoxQty.Location = new Point(90, 72);
            textBoxQty.Name = "textBoxQty";
            textBoxQty.Size = new Size(150, 23);
            textBoxQty.TabIndex = 6;
            // 
            // textBoxPrice
            // 
            textBoxPrice.Location = new Point(90, 102);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(150, 23);
            textBoxPrice.TabIndex = 7;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(12, 140);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(75, 23);
            buttonAdd.TabIndex = 8;
            buttonAdd.Text = "agregar";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonGet
            // 
            buttonGet.Location = new Point(105, 140);
            buttonGet.Name = "buttonGet";
            buttonGet.Size = new Size(75, 23);
            buttonGet.TabIndex = 9;
            buttonGet.Text = "buscar";
            buttonGet.UseVisualStyleBackColor = true;
            buttonGet.Click += buttonGet_Click;
            // 
            // buttonList
            // 
            buttonList.Location = new Point(190, 140);
            buttonList.Name = "buttonList";
            buttonList.Size = new Size(75, 23);
            buttonList.TabIndex = 10;
            buttonList.Text = "List";
            buttonList.UseVisualStyleBackColor = true;
            buttonList.Click += buttonList_Click;
            // 
            // comboBoxStorage
            // 
            comboBoxStorage.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStorage.FormattingEnabled = true;
            comboBoxStorage.Items.AddRange(new object[] { "Sequential", "Indexed", "Direct" });
            comboBoxStorage.Location = new Point(104, 180);
            comboBoxStorage.Name = "comboBoxStorage";
            comboBoxStorage.Size = new Size(175, 23);
            comboBoxStorage.TabIndex = 11;
            comboBoxStorage.SelectedIndexChanged += comboBoxStorage_SelectedIndexChanged;
            // 
            // labelStorage
            // 
            labelStorage.AutoSize = true;
            labelStorage.Location = new Point(2, 183);
            labelStorage.Name = "labelStorage";
            labelStorage.Size = new Size(96, 15);
            labelStorage.TabIndex = 12;
            labelStorage.Text = "almacenamiento";
            // 
            // listBoxOutput
            // 
            listBoxOutput.FormattingEnabled = true;
            listBoxOutput.ItemHeight = 15;
            listBoxOutput.Location = new Point(290, 12);
            listBoxOutput.Name = "listBoxOutput";
            listBoxOutput.Size = new Size(480, 364);
            listBoxOutput.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 400);
            Controls.Add(listBoxOutput);
            Controls.Add(labelStorage);
            Controls.Add(comboBoxStorage);
            Controls.Add(buttonList);
            Controls.Add(buttonGet);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxPrice);
            Controls.Add(textBoxQty);
            Controls.Add(textBoxName);
            Controls.Add(textBoxId);
            Controls.Add(labelPrice);
            Controls.Add(labelQty);
            Controls.Add(labelName);
            Controls.Add(labelId);
            Name = "Form1";
            Text = "Pharmacy Inventory - File Organizations Demo";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelId;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelQty;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.TextBox textBoxId;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxQty;
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonGet;
        private System.Windows.Forms.Button buttonList;
        private System.Windows.Forms.ComboBox comboBoxStorage;
        private System.Windows.Forms.Label labelStorage;
        private System.Windows.Forms.ListBox listBoxOutput;
    }
}

