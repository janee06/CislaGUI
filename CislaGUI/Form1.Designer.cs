namespace CislaGUI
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
            this.txtVstup = new System.Windows.Forms.TextBox();
            this.btnVypocitat = new System.Windows.Forms.Button();
            this.lblVysledek = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtVstup
            // 
            this.txtVstup.Location = new System.Drawing.Point(33, 78);
            this.txtVstup.Name = "txtVstup";
            this.txtVstup.Size = new System.Drawing.Size(100, 26);
            this.txtVstup.TabIndex = 0;
            // 
            // btnVypocitat
            // 
            this.btnVypocitat.Location = new System.Drawing.Point(139, 74);
            this.btnVypocitat.Name = "btnVypocitat";
            this.btnVypocitat.Size = new System.Drawing.Size(92, 35);
            this.btnVypocitat.TabIndex = 1;
            this.btnVypocitat.Text = "Vypočítat";
            this.btnVypocitat.UseVisualStyleBackColor = true;
            this.btnVypocitat.Click += new System.EventHandler(this.btnVypocitat_Click);
            // 
            // lblVysledek
            // 
            this.lblVysledek.AutoSize = true;
            this.lblVysledek.Location = new System.Drawing.Point(275, 83);
            this.lblVysledek.Name = "lblVysledek";
            this.lblVysledek.Size = new System.Drawing.Size(0, 20);
            this.lblVysledek.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(704, 461);
            this.Controls.Add(this.lblVysledek);
            this.Controls.Add(this.btnVypocitat);
            this.Controls.Add(this.txtVstup);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtVstup;
        private System.Windows.Forms.Button btnVypocitat;
        private System.Windows.Forms.Label lblVysledek;
    }
}

