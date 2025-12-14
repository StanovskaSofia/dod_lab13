namespace lab13
{
    partial class FServ
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.FServTB = new System.Windows.Forms.TextBox();
            this.FservBOk = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.FServTB.Location = new System.Drawing.Point(12, 12);
            this.FServTB.Name = "FServTB";
            this.FServTB.Size = new System.Drawing.Size(460, 20);
            this.FServTB.TabIndex = 0;
        
            this.FservBOk.Location = new System.Drawing.Point(197, 48);
            this.FservBOk.Name = "FservBOk";
            this.FservBOk.Size = new System.Drawing.Size(75, 23);
            this.FservBOk.TabIndex = 1;
            this.FservBOk.Text = "Ввести";
            this.FservBOk.UseVisualStyleBackColor = true;
            this.FservBOk.Click += new System.EventHandler(this.FservBOk_Click);
     
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 91);
            this.Controls.Add(this.FservBOk);
            this.Controls.Add(this.FServTB);
            this.Name = "FServ";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FServ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox FServTB;
        private System.Windows.Forms.Button FservBOk;
    }
}