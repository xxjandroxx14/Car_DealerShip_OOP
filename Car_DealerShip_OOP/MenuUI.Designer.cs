namespace Car_DealerShip_OOP
{
    partial class MenuUI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            listBox1 = new ListBox();
            label2 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            listBox2 = new ListBox();
            label3 = new Label();
            listBox3 = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(94, 82);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "BRAND";
            // 
            // listBox1
            // 
            listBox1.DisplayMember = "5";
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Items.AddRange(new object[] { "TOYOTA", "", "HONDA", "", "NISSAN", "", "HYUNDAI", "", "MITSUBISHI" });
            listBox1.Location = new Point(94, 118);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(75, 154);
            listBox1.TabIndex = 2;
            listBox1.ValueMember = "5";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(301, 82);
            label2.Name = "label2";
            label2.Size = new Size(103, 15);
            label2.TabIndex = 3;
            label2.Text = "EXPLORE VEHICLE";
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 15;
            listBox2.Items.AddRange(new object[] { "SEDAN     ", "", "SUV", "", "VANS", "", "RACING" });
            listBox2.Location = new Point(301, 118);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(120, 124);
            listBox2.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(503, 82);
            label3.Name = "label3";
            label3.Size = new Size(85, 15);
            label3.TabIndex = 5;
            label3.Text = "BUYING GUIDE";
            // 
            // listBox3
            // 
            listBox3.FormattingEnabled = true;
            listBox3.ItemHeight = 15;
            listBox3.Items.AddRange(new object[] { "FINANCE", "", "CASH", "", "PRICE LIST" });
            listBox3.Location = new Point(503, 118);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(120, 109);
            listBox3.TabIndex = 6;
            // 
            // MenuUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBox3);
            Controls.Add(label3);
            Controls.Add(listBox2);
            Controls.Add(label2);
            Controls.Add(listBox1);
            Controls.Add(label1);
            Name = "MenuUI";
            Text = "MenuUI";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox listBox1;
        private Label label2;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private ListBox listBox2;
        private Label label3;
        private ListBox listBox3;
    }
}