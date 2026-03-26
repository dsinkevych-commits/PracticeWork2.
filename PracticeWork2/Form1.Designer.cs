namespace PracticeWork2_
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            label1 = new Label();
            comboBoxPetrol = new ComboBox();
            numericUpDownLiters = new NumericUpDown();
            checkBoxCoffee = new CheckBox();
            checkBoxHotdog = new CheckBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            buttonOrder = new Button();
            buttonCancel = new Button();
            buttonExit = new Button();
            label2 = new Label();
            checkBoxDiscount = new CheckBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLiters).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(7, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(373, 200);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(checkBoxDiscount);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(numericUpDownLiters);
            tabPage1.Controls.Add(comboBoxPetrol);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(365, 172);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(checkBoxHotdog);
            tabPage2.Controls.Add(checkBoxCoffee);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(365, 172);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 3);
            label1.Name = "label1";
            label1.Size = new Size(91, 15);
            label1.TabIndex = 0;
            label1.Text = "Марка бензину";
            // 
            // comboBoxPetrol
            // 
            comboBoxPetrol.FormattingEnabled = true;
            comboBoxPetrol.Items.AddRange(new object[] { "62", "95", "98" });
            comboBoxPetrol.Location = new Point(98, 3);
            comboBoxPetrol.Name = "comboBoxPetrol";
            comboBoxPetrol.Size = new Size(121, 23);
            comboBoxPetrol.TabIndex = 1;
            // 
            // numericUpDownLiters
            // 
            numericUpDownLiters.Location = new Point(98, 44);
            numericUpDownLiters.Name = "numericUpDownLiters";
            numericUpDownLiters.Size = new Size(120, 23);
            numericUpDownLiters.TabIndex = 2;
            // 
            // checkBoxCoffee
            // 
            checkBoxCoffee.AutoSize = true;
            checkBoxCoffee.Location = new Point(11, 13);
            checkBoxCoffee.Name = "checkBoxCoffee";
            checkBoxCoffee.Size = new Size(96, 19);
            checkBoxCoffee.TabIndex = 0;
            checkBoxCoffee.Text = "Кава - 30 грн";
            checkBoxCoffee.UseVisualStyleBackColor = true;
            // 
            // checkBoxHotdog
            // 
            checkBoxHotdog.AutoSize = true;
            checkBoxHotdog.Location = new Point(11, 38);
            checkBoxHotdog.Name = "checkBoxHotdog";
            checkBoxHotdog.Size = new Size(113, 19);
            checkBoxHotdog.TabIndex = 1;
            checkBoxHotdog.Text = "Хот-дог - 50 грн";
            checkBoxHotdog.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(buttonOrder);
            flowLayoutPanel1.Controls.Add(buttonCancel);
            flowLayoutPanel1.Controls.Add(buttonExit);
            flowLayoutPanel1.Location = new Point(14, 214);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(366, 100);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // buttonOrder
            // 
            buttonOrder.Location = new Point(3, 3);
            buttonOrder.Name = "buttonOrder";
            buttonOrder.Size = new Size(75, 23);
            buttonOrder.TabIndex = 0;
            buttonOrder.Text = "Замовити";
            buttonOrder.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(84, 3);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 1;
            buttonCancel.Text = "Відмінити";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(165, 3);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(75, 23);
            buttonExit.TabIndex = 2;
            buttonExit.Text = "Вихід";
            buttonExit.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 46);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 3;
            label2.Text = "Кількість літрів";
            // 
            // checkBoxDiscount
            // 
            checkBoxDiscount.AutoSize = true;
            checkBoxDiscount.Location = new Point(9, 83);
            checkBoxDiscount.Name = "checkBoxDiscount";
            checkBoxDiscount.Size = new Size(194, 19);
            checkBoxDiscount.TabIndex = 4;
            checkBoxDiscount.Text = "Дисконтна картка (знижка 5%)";
            checkBoxDiscount.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLiters).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private NumericUpDown numericUpDownLiters;
        private ComboBox comboBoxPetrol;
        private Label label1;
        private TabPage tabPage2;
        private CheckBox checkBoxHotdog;
        private CheckBox checkBoxCoffee;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button buttonOrder;
        private Button buttonCancel;
        private Button buttonExit;
        private Label label2;
        private CheckBox checkBoxDiscount;
    }
}
