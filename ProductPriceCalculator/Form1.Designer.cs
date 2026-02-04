namespace ProductPriceCalculator
{
    partial class Form1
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.giiff = new System.Windows.Forms.PictureBox();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.allrightsreserved = new System.Windows.Forms.Label();
            this.lblproductname = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.txtProductPrice = new System.Windows.Forms.TextBox();
            this.lblpric = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lstResults = new System.Windows.Forms.ListBox();
            this.rdbVat8 = new System.Windows.Forms.RadioButton();
            this.rdbVat18 = new System.Windows.Forms.RadioButton();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.giiff)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.giiff);
            this.panel1.Controls.Add(this.linkLabel1);
            this.panel1.Controls.Add(this.allrightsreserved);
            this.panel1.Location = new System.Drawing.Point(12, 289);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(294, 100);
            this.panel1.TabIndex = 0;
            // 
            // giiff
            // 
            this.giiff.Image = global::ProductPriceCalculator.Properties.Resources.calculate;
            this.giiff.Location = new System.Drawing.Point(8, 3);
            this.giiff.Name = "giiff";
            this.giiff.Size = new System.Drawing.Size(283, 73);
            this.giiff.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.giiff.TabIndex = 2;
            this.giiff.TabStop = false;
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(5, 79);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(102, 18);
            this.linkLabel1.TabIndex = 1;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "lnkDeveloper";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // allrightsreserved
            // 
            this.allrightsreserved.AutoSize = true;
            this.allrightsreserved.Font = new System.Drawing.Font("Georgia", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.allrightsreserved.Location = new System.Drawing.Point(105, 79);
            this.allrightsreserved.Name = "allrightsreserved";
            this.allrightsreserved.Size = new System.Drawing.Size(186, 18);
            this.allrightsreserved.TabIndex = 0;
            this.allrightsreserved.Text = "© 2026 All rights reserved.";
            // 
            // lblproductname
            // 
            this.lblproductname.AutoSize = true;
            this.lblproductname.Location = new System.Drawing.Point(4, 112);
            this.lblproductname.Name = "lblproductname";
            this.lblproductname.Size = new System.Drawing.Size(115, 18);
            this.lblproductname.TabIndex = 1;
            this.lblproductname.Text = "Product Name:";
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(125, 112);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(100, 26);
            this.txtProductName.TabIndex = 5;
            this.txtProductName.TextChanged += new System.EventHandler(this.txtProductName_TextChanged);
            // 
            // txtProductPrice
            // 
            this.txtProductPrice.Location = new System.Drawing.Point(125, 144);
            this.txtProductPrice.Name = "txtProductPrice";
            this.txtProductPrice.Size = new System.Drawing.Size(100, 26);
            this.txtProductPrice.TabIndex = 6;
            this.txtProductPrice.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtProductPrice_KeyDown);
            this.txtProductPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductPrice_KeyPress);
            // 
            // lblpric
            // 
            this.lblpric.AutoSize = true;
            this.lblpric.Location = new System.Drawing.Point(78, 144);
            this.lblpric.Name = "lblpric";
            this.lblpric.Size = new System.Drawing.Size(41, 18);
            this.lblpric.TabIndex = 7;
            this.lblpric.Text = "Pric:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label3);
            this.panel2.Location = new System.Drawing.Point(12, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(295, 67);
            this.panel2.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(3, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(291, 28);
            this.label3.TabIndex = 9;
            this.label3.Text = "Product Price and Tax Calculation";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(136, 176);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(89, 37);
            this.btnCalculate.TabIndex = 9;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.button1_Click);
            // 
            // lstResults
            // 
            this.lstResults.FormattingEnabled = true;
            this.lstResults.HorizontalScrollbar = true;
            this.lstResults.ItemHeight = 18;
            this.lstResults.Location = new System.Drawing.Point(12, 228);
            this.lstResults.Name = "lstResults";
            this.lstResults.Size = new System.Drawing.Size(295, 58);
            this.lstResults.TabIndex = 10;
            this.lstResults.SelectedIndexChanged += new System.EventHandler(this.lstResults_SelectedIndexChanged);
            // 
            // rdbVat8
            // 
            this.rdbVat8.AutoSize = true;
            this.rdbVat8.Location = new System.Drawing.Point(243, 116);
            this.rdbVat8.Name = "rdbVat8";
            this.rdbVat8.Size = new System.Drawing.Size(48, 22);
            this.rdbVat8.TabIndex = 11;
            this.rdbVat8.TabStop = true;
            this.rdbVat8.Text = "%8";
            this.rdbVat8.UseVisualStyleBackColor = true;
            // 
            // rdbVat18
            // 
            this.rdbVat18.AutoSize = true;
            this.rdbVat18.Location = new System.Drawing.Point(243, 148);
            this.rdbVat18.Name = "rdbVat18";
            this.rdbVat18.Size = new System.Drawing.Size(56, 22);
            this.rdbVat18.TabIndex = 12;
            this.rdbVat18.TabStop = true;
            this.rdbVat18.Text = "%18";
            this.rdbVat18.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(319, 395);
            this.ControlBox = false;
            this.Controls.Add(this.rdbVat18);
            this.Controls.Add(this.rdbVat8);
            this.Controls.Add(this.lstResults);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblpric);
            this.Controls.Add(this.txtProductPrice);
            this.Controls.Add(this.txtProductName);
            this.Controls.Add(this.lblproductname);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Product Price & Tax Calculator";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.giiff)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblproductname;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.TextBox txtProductPrice;
        private System.Windows.Forms.Label lblpric;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Label allrightsreserved;
        private System.Windows.Forms.PictureBox giiff;
        private System.Windows.Forms.ListBox lstResults;
        private System.Windows.Forms.RadioButton rdbVat8;
        private System.Windows.Forms.RadioButton rdbVat18;
    }
}

