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
            this.AnzahlLabel = new System.Windows.Forms.Label();
            this.SortierenLabel = new System.Windows.Forms.Label();
            this.SortierenComboBox = new System.Windows.Forms.ComboBox();
            this.AbsteigendCheckBox = new System.Windows.Forms.CheckBox();
            this.SpieleListView = new System.Windows.Forms.ListView();
            this.FavoritSpalte = new System.Windows.Forms.ColumnHeader();
            this.TitelSpalte = new System.Windows.Forms.ColumnHeader();
            this.HinzufuegenButton = new System.Windows.Forms.Button();
            this.EntfernenButton = new System.Windows.Forms.Button();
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
            // AnzahlLabel
            //
            this.AnzahlLabel.AutoSize = true;
            this.AnzahlLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.AnzahlLabel.Location = new System.Drawing.Point(160, 21);
            this.AnzahlLabel.Name = "AnzahlLabel";
            this.AnzahlLabel.Text = "0 Spiele";
            //
            // SortierenLabel
            //
            this.SortierenLabel.AutoSize = true;
            this.SortierenLabel.Location = new System.Drawing.Point(330, 59);
            this.SortierenLabel.Name = "SortierenLabel";
            this.SortierenLabel.Text = "Sortieren nach";
            //
            // SortierenComboBox
            //
            this.SortierenComboBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(54)))), ((int)(((byte)(68)))));
            this.SortierenComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SortierenComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SortierenComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(226)))), ((int)(((byte)(232)))));
            this.SortierenComboBox.Location = new System.Drawing.Point(445, 55);
            this.SortierenComboBox.Name = "SortierenComboBox";
            this.SortierenComboBox.Size = new System.Drawing.Size(180, 28);
            this.SortierenComboBox.TabIndex = 1;
            this.SortierenComboBox.SelectedIndexChanged += new System.EventHandler(this.SortierenComboBox_SelectedIndexChanged);
            //
            // AbsteigendCheckBox
            //
            this.AbsteigendCheckBox.AutoSize = true;
            this.AbsteigendCheckBox.Location = new System.Drawing.Point(637, 57);
            this.AbsteigendCheckBox.Name = "AbsteigendCheckBox";
            this.AbsteigendCheckBox.TabIndex = 2;
            this.AbsteigendCheckBox.Text = "absteigend";
            this.AbsteigendCheckBox.UseVisualStyleBackColor = false;
            this.AbsteigendCheckBox.CheckedChanged += new System.EventHandler(this.AbsteigendCheckBox_CheckedChanged);
            //
            // SpieleListView
            //
            this.SpieleListView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SpieleListView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(42)))), ((int)(((byte)(54)))));
            this.SpieleListView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SpieleListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.FavoritSpalte,
            this.TitelSpalte});
            this.SpieleListView.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.SpieleListView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(226)))), ((int)(((byte)(232)))));
            this.SpieleListView.FullRowSelect = true;
            this.SpieleListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.SpieleListView.HideSelection = false;
            this.SpieleListView.Location = new System.Drawing.Point(12, 95);
            this.SpieleListView.MultiSelect = false;
            this.SpieleListView.Name = "SpieleListView";
            this.SpieleListView.Size = new System.Drawing.Size(876, 400);
            this.SpieleListView.TabIndex = 3;
            this.SpieleListView.UseCompatibleStateImageBehavior = false;
            this.SpieleListView.View = System.Windows.Forms.View.Details;
            this.SpieleListView.SelectedIndexChanged += new System.EventHandler(this.SpieleListView_SelectedIndexChanged);
            this.SpieleListView.Resize += new System.EventHandler(this.SpieleListView_Resize);
            //
            // FavoritSpalte
            //
            this.FavoritSpalte.Text = "";
            this.FavoritSpalte.Width = 34;
            //
            // TitelSpalte
            //
            this.TitelSpalte.Text = "Titel";
            this.TitelSpalte.Width = 480;
            //
            // HinzufuegenButton
            //
            this.HinzufuegenButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.HinzufuegenButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(140)))), ((int)(((byte)(220)))));
            this.HinzufuegenButton.FlatAppearance.BorderSize = 0;
            this.HinzufuegenButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HinzufuegenButton.ForeColor = System.Drawing.Color.White;
            this.HinzufuegenButton.Location = new System.Drawing.Point(12, 510);
            this.HinzufuegenButton.Name = "HinzufuegenButton";
            this.HinzufuegenButton.Size = new System.Drawing.Size(160, 38);
            this.HinzufuegenButton.TabIndex = 4;
            this.HinzufuegenButton.Text = "+  Spiel hinzufügen";
            this.HinzufuegenButton.UseVisualStyleBackColor = false;
            this.HinzufuegenButton.Click += new System.EventHandler(this.HinzufuegenButton_Click);
            //
            // EntfernenButton
            //
            this.EntfernenButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.EntfernenButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.EntfernenButton.FlatAppearance.BorderSize = 0;
            this.EntfernenButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EntfernenButton.ForeColor = System.Drawing.Color.White;
            this.EntfernenButton.Location = new System.Drawing.Point(348, 510);
            this.EntfernenButton.Name = "EntfernenButton";
            this.EntfernenButton.Size = new System.Drawing.Size(160, 38);
            this.EntfernenButton.TabIndex = 5;
            this.EntfernenButton.Text = "Entfernen";
            this.EntfernenButton.UseVisualStyleBackColor = false;
            this.EntfernenButton.Click += new System.EventHandler(this.EntfernenButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(29)))), ((int)(((byte)(37)))));
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.TitelLabel);
            this.Controls.Add(this.AnzahlLabel);
            this.Controls.Add(this.SortierenLabel);
            this.Controls.Add(this.SortierenComboBox);
            this.Controls.Add(this.AbsteigendCheckBox);
            this.Controls.Add(this.SpieleListView);
            this.Controls.Add(this.HinzufuegenButton);
            this.Controls.Add(this.EntfernenButton);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(226)))), ((int)(((byte)(232)))));
            this.MinimumSize = new System.Drawing.Size(860, 520);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Universal Game-Launcher";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label TitelLabel;
        private Label AnzahlLabel;
        private Label SortierenLabel;
        private ComboBox SortierenComboBox;
        private CheckBox AbsteigendCheckBox;
        private ListView SpieleListView;
        private ColumnHeader FavoritSpalte;
        private ColumnHeader TitelSpalte;
        private Button HinzufuegenButton;
        private Button EntfernenButton;
    }
}
