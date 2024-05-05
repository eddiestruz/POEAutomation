namespace AddCreator
{
    partial class PicksForm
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
            this.BackPic = new System.Windows.Forms.PictureBox();
            this.FrontPic = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.BackPic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FrontPic)).BeginInit();
            this.SuspendLayout();
            // 
            // BackPic
            // 
            this.BackPic.Location = new System.Drawing.Point(0, 0);
            this.BackPic.Name = "BackPic";
            this.BackPic.Size = new System.Drawing.Size(1464, 783);
            this.BackPic.TabIndex = 0;
            this.BackPic.TabStop = false;
            // 
            // FrontPic
            // 
            this.FrontPic.Location = new System.Drawing.Point(377, 79);
            this.FrontPic.Name = "FrontPic";
            this.FrontPic.Size = new System.Drawing.Size(722, 663);
            this.FrontPic.TabIndex = 1;
            this.FrontPic.TabStop = false;
            // 
            // PicksForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1465, 780);
            this.Controls.Add(this.FrontPic);
            this.Controls.Add(this.BackPic);
            this.Name = "PicksForm";
            this.Text = "PicksForm";
            ((System.ComponentModel.ISupportInitialize)(this.BackPic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FrontPic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox BackPic;
        private System.Windows.Forms.PictureBox FrontPic;
    }
}