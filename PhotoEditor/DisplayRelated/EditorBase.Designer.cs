using System.Windows.Forms;

namespace PhotoEditor
{
    partial class EditorBase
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
            this.button1 = new System.Windows.Forms.Button();
            this.MousePoss = new System.Windows.Forms.Label();
            this.ClearSelection = new System.Windows.Forms.Button();
            this.ClearObject = new System.Windows.Forms.Button();
            this.Undo = new System.Windows.Forms.Button();
            this.GetBackOrgPart = new System.Windows.Forms.Button();
            this.UploadObject = new System.Windows.Forms.Button();
            this.Accept = new System.Windows.Forms.Button();
            this.Reject = new System.Windows.Forms.Button();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(119, 541);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Upload";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Upload_Click);
            // 
            // MousePoss
            // 
            this.MousePoss.AutoSize = true;
            this.MousePoss.Location = new System.Drawing.Point(46, 546);
            this.MousePoss.Name = "MousePoss";
            this.MousePoss.Size = new System.Drawing.Size(44, 13);
            this.MousePoss.TabIndex = 2;
            this.MousePoss.Text = "y=0,x=0";
            // 
            // ClearSelection
            // 
            this.ClearSelection.Location = new System.Drawing.Point(453, 546);
            this.ClearSelection.Name = "ClearSelection";
            this.ClearSelection.Size = new System.Drawing.Size(75, 23);
            this.ClearSelection.TabIndex = 3;
            this.ClearSelection.Text = "Reset Selection";
            this.ClearSelection.UseVisualStyleBackColor = true;
            this.ClearSelection.Click += new System.EventHandler(this.Restart_Click);
            // 
            // ClearObject
            // 
            this.ClearObject.Location = new System.Drawing.Point(545, 546);
            this.ClearObject.Name = "ClearObject";
            this.ClearObject.Size = new System.Drawing.Size(75, 23);
            this.ClearObject.TabIndex = 4;
            this.ClearObject.Text = "Clear Object";
            this.ClearObject.UseVisualStyleBackColor = true;
            this.ClearObject.Click += new System.EventHandler(this.ClearObject_Click);
            // 
            // Undo
            // 
            this.Undo.Location = new System.Drawing.Point(781, 546);
            this.Undo.Name = "Undo";
            this.Undo.Size = new System.Drawing.Size(75, 23);
            this.Undo.TabIndex = 5;
            this.Undo.Text = "Undo Clear";
            this.Undo.UseVisualStyleBackColor = true;
            this.Undo.Click += new System.EventHandler(this.Undo_Click);
            // 
            // GetBackOrgPart
            // 
            this.GetBackOrgPart.Location = new System.Drawing.Point(642, 546);
            this.GetBackOrgPart.Name = "GetBackOrgPart";
            this.GetBackOrgPart.Size = new System.Drawing.Size(121, 23);
            this.GetBackOrgPart.TabIndex = 6;
            this.GetBackOrgPart.Text = "Get Back Org Part";
            this.GetBackOrgPart.UseVisualStyleBackColor = true;
            this.GetBackOrgPart.Click += new System.EventHandler(this.GetBackOrgPart_Click);
            // 
            // UploadObject
            // 
            this.UploadObject.Location = new System.Drawing.Point(218, 541);
            this.UploadObject.Name = "UploadObject";
            this.UploadObject.Size = new System.Drawing.Size(119, 23);
            this.UploadObject.TabIndex = 7;
            this.UploadObject.Text = "Upload Object";
            this.UploadObject.UseVisualStyleBackColor = true;
            this.UploadObject.Click += new System.EventHandler(this.UploadObject_Click);
            // 
            // Accept
            // 
            this.Accept.Location = new System.Drawing.Point(903, 428);
            this.Accept.Name = "Accept";
            this.Accept.Size = new System.Drawing.Size(45, 23);
            this.Accept.TabIndex = 8;
            this.Accept.Text = "V";
            this.Accept.UseVisualStyleBackColor = true;
            this.Accept.Visible = false;
            this.Accept.Click += new System.EventHandler(this.Accept_Click);
            // 
            // Reject
            // 
            this.Reject.Location = new System.Drawing.Point(969, 428);
            this.Reject.Name = "Reject";
            this.Reject.Size = new System.Drawing.Size(45, 23);
            this.Reject.TabIndex = 9;
            this.Reject.Text = "X";
            this.Reject.UseVisualStyleBackColor = true;
            this.Reject.Visible = false;
            this.Reject.Click += new System.EventHandler(this.Reject_Click);
            // 
            // trackBar1
            // 
            this.trackBar1.Location = new System.Drawing.Point(919, 524);
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(104, 45);
            this.trackBar1.TabIndex = 1;
            this.trackBar1.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // Editor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1026, 581);
            this.Controls.Add(this.trackBar1);
            this.Controls.Add(this.Reject);
            this.Controls.Add(this.Accept);
            this.Controls.Add(this.UploadObject);
            this.Controls.Add(this.GetBackOrgPart);
            this.Controls.Add(this.Undo);
            this.Controls.Add(this.ClearObject);
            this.Controls.Add(this.ClearSelection);
            this.Controls.Add(this.MousePoss);
            this.Controls.Add(this.button1);
            this.Name = "Editor";
            this.Text = "Select By Avg";
            this.Scroll += new System.Windows.Forms.ScrollEventHandler(this.Editor_Scroll);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Editor_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Editor_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Editor_MouseUp);
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private Label MousePoss;
        private Button ClearSelection;
        private Button ClearObject;
        private Button Undo;
        private Button GetBackOrgPart;
        private Button UploadObject;
        private Button Accept;
        private Button Reject;
        private TrackBar trackBar1;
    }
}