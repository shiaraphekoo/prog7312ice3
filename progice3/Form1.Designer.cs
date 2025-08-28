namespace progice3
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

        private void InitializeComponent()
        {
            this.panelFullView = new System.Windows.Forms.Panel();
            this.richTextBoxFullStory = new System.Windows.Forms.RichTextBox();
            this.panelLineView = new System.Windows.Forms.Panel();
            this.labelCurrentLine = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnFullView = new System.Windows.Forms.Button();
            this.btnLineView = new System.Windows.Forms.Button();
            this.panelFullView.SuspendLayout();
            this.panelLineView.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFullView
            // 
            this.panelFullView.Controls.Add(this.richTextBoxFullStory);
            this.panelFullView.Location = new System.Drawing.Point(20, 60);
            this.panelFullView.Name = "panelFullView";
            this.panelFullView.Size = new System.Drawing.Size(750, 400);
            this.panelFullView.TabIndex = 0;
            // 
            // richTextBoxFullStory
            // 
            this.richTextBoxFullStory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBoxFullStory.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.richTextBoxFullStory.Location = new System.Drawing.Point(0, 0);
            this.richTextBoxFullStory.Name = "richTextBoxFullStory";
            this.richTextBoxFullStory.ReadOnly = true;
            this.richTextBoxFullStory.Size = new System.Drawing.Size(750, 400);
            this.richTextBoxFullStory.TabIndex = 0;
            this.richTextBoxFullStory.Text = "";
            // 
            // panelLineView
            // 
            this.panelLineView.Controls.Add(this.labelCurrentLine);
            this.panelLineView.Controls.Add(this.btnNext);
            this.panelLineView.Controls.Add(this.btnPrevious);
            this.panelLineView.Location = new System.Drawing.Point(20, 60);
            this.panelLineView.Name = "panelLineView";
            this.panelLineView.Size = new System.Drawing.Size(750, 400);
            this.panelLineView.TabIndex = 1;
            this.panelLineView.Visible = false;
            // 
            // labelCurrentLine
            // 
            this.labelCurrentLine.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelCurrentLine.Location = new System.Drawing.Point(10, 20);
            this.labelCurrentLine.Name = "labelCurrentLine";
            this.labelCurrentLine.Size = new System.Drawing.Size(730, 280);
            this.labelCurrentLine.TabIndex = 0;
            this.labelCurrentLine.Text = "Line will appear here";
            this.labelCurrentLine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNext
            // 
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNext.Location = new System.Drawing.Point(650, 320);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(90, 40);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "Next ▶";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPrevious.Location = new System.Drawing.Point(10, 320);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(90, 40);
            this.btnPrevious.TabIndex = 1;
            this.btnPrevious.Text = "⏮ Previous";
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnFullView
            // 
            this.btnFullView.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFullView.Location = new System.Drawing.Point(20, 15);
            this.btnFullView.Name = "btnFullView";
            this.btnFullView.Size = new System.Drawing.Size(130, 35);
            this.btnFullView.TabIndex = 2;
            this.btnFullView.Text = "📜 Full Story";
            this.btnFullView.UseVisualStyleBackColor = true;
            this.btnFullView.Click += new System.EventHandler(this.btnFullView_Click);
            // 
            // btnLineView
            // 
            this.btnLineView.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLineView.Location = new System.Drawing.Point(170, 15);
            this.btnLineView.Name = "btnLineView";
            this.btnLineView.Size = new System.Drawing.Size(130, 35);
            this.btnLineView.TabIndex = 3;
            this.btnLineView.Text = "🖼 Line View";
            this.btnLineView.UseVisualStyleBackColor = true;
            this.btnLineView.Click += new System.EventHandler(this.btnLineView_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.btnLineView);
            this.Controls.Add(this.btnFullView);
            this.Controls.Add(this.panelLineView);
            this.Controls.Add(this.panelFullView);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Story Game Linked List Viewer";
            this.panelFullView.ResumeLayout(false);
            this.panelLineView.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelFullView;
        private System.Windows.Forms.RichTextBox richTextBoxFullStory;
        private System.Windows.Forms.Panel panelLineView;
        private System.Windows.Forms.Label labelCurrentLine;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnFullView;
        private System.Windows.Forms.Button btnLineView;
    }
}
