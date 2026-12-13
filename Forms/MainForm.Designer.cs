namespace GameLauncher.Forms
{
    partial class MainForm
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
            this.TitelLabel = new System.Windows.Forms.Label();
            this.SpieleListView = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // TitelLabel
            // 
            this.TitelLabel.AutoSize = true;
            this.TitelLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.TitelLabel.Location = new System.Drawing.Point(12, 9);
            this.TitelLabel.Name = "TitelLabel";
            this.TitelLabel.Text = "Bibliothek";
            // 
            // SpieleListView
            // 
            this.SpieleListView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SpieleListView.Location = new System.Drawing.Point(12, 55);
            this.SpieleListView.MultiSelect = false;
            this.SpieleListView.Name = "SpieleListView";
            this.SpieleListView.Size = new System.Drawing.Size(776, 383);
            this.SpieleListView.TabIndex = 0;
            this.SpieleListView.UseCompatibleStateImageBehavior = false;
            this.SpieleListView.View = System.Windows.Forms.View.List;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TitelLabel);
            this.Controls.Add(this.SpieleListView);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Universal Game-Launcher";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label TitelLabel;
        private ListView SpieleListView;
    }
}
