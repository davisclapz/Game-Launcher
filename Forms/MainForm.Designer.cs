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
            TitelLabel = new Label();
            AnzahlLabel = new Label();
            SortierenLabel = new Label();
            SortierenComboBox = new ComboBox();
            AbsteigendCheckBox = new CheckBox();
            SpieleListView = new ListView();
            FavoritSpalte = new ColumnHeader();
            TitelSpalte = new ColumnHeader();
            HinzufuegenButton = new Button();
            EntfernenButton = new Button();
            SpielenButton = new Button();
            SuspendLayout();
            // 
            // TitelLabel
            // 
            TitelLabel.AutoSize = true;
            TitelLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            TitelLabel.Location = new Point(15, 11);
            TitelLabel.Margin = new Padding(4, 0, 4, 0);
            TitelLabel.Name = "TitelLabel";
            TitelLabel.Size = new Size(174, 45);
            TitelLabel.TabIndex = 0;
            TitelLabel.Text = "Bibliothek";
            // 
            // AnzahlLabel
            // 
            AnzahlLabel.AutoSize = true;
            AnzahlLabel.ForeColor = Color.FromArgb(140, 152, 166);
            AnzahlLabel.Location = new Point(200, 26);
            AnzahlLabel.Margin = new Padding(4, 0, 4, 0);
            AnzahlLabel.Name = "AnzahlLabel";
            AnzahlLabel.Size = new Size(74, 25);
            AnzahlLabel.TabIndex = 1;
            AnzahlLabel.Text = "0 Spiele";
            // 
            // SortierenLabel
            // 
            SortierenLabel.AutoSize = true;
            SortierenLabel.Location = new Point(412, 74);
            SortierenLabel.Margin = new Padding(4, 0, 4, 0);
            SortierenLabel.Name = "SortierenLabel";
            SortierenLabel.Size = new Size(125, 25);
            SortierenLabel.TabIndex = 2;
            SortierenLabel.Text = "Sortieren nach";
            // 
            // SortierenComboBox
            // 
            SortierenComboBox.BackColor = Color.FromArgb(42, 54, 68);
            SortierenComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            SortierenComboBox.FlatStyle = FlatStyle.Flat;
            SortierenComboBox.ForeColor = Color.FromArgb(220, 226, 232);
            SortierenComboBox.Location = new Point(556, 69);
            SortierenComboBox.Margin = new Padding(4, 4, 4, 4);
            SortierenComboBox.Name = "SortierenComboBox";
            SortierenComboBox.Size = new Size(224, 33);
            SortierenComboBox.TabIndex = 1;
            SortierenComboBox.SelectedIndexChanged += SortierenComboBox_SelectedIndexChanged;
            // 
            // AbsteigendCheckBox
            // 
            AbsteigendCheckBox.AutoSize = true;
            AbsteigendCheckBox.Location = new Point(796, 71);
            AbsteigendCheckBox.Margin = new Padding(4, 4, 4, 4);
            AbsteigendCheckBox.Name = "AbsteigendCheckBox";
            AbsteigendCheckBox.Size = new Size(126, 29);
            AbsteigendCheckBox.TabIndex = 2;
            AbsteigendCheckBox.Text = "absteigend";
            AbsteigendCheckBox.UseVisualStyleBackColor = false;
            AbsteigendCheckBox.CheckedChanged += AbsteigendCheckBox_CheckedChanged;
            // 
            // SpieleListView
            // 
            SpieleListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            SpieleListView.BackColor = Color.FromArgb(32, 42, 54);
            SpieleListView.BorderStyle = BorderStyle.None;
            SpieleListView.Columns.AddRange(new ColumnHeader[] { FavoritSpalte, TitelSpalte });
            SpieleListView.Font = new Font("Segoe UI", 11F);
            SpieleListView.ForeColor = Color.FromArgb(220, 226, 232);
            SpieleListView.FullRowSelect = true;
            SpieleListView.HeaderStyle = ColumnHeaderStyle.None;
            SpieleListView.Location = new Point(15, 119);
            SpieleListView.Margin = new Padding(4, 4, 4, 4);
            SpieleListView.MultiSelect = false;
            SpieleListView.Name = "SpieleListView";
            SpieleListView.Size = new Size(1095, 500);
            SpieleListView.TabIndex = 3;
            SpieleListView.UseCompatibleStateImageBehavior = false;
            SpieleListView.View = View.Details;
            SpieleListView.SelectedIndexChanged += SpieleListView_SelectedIndexChanged;
            SpieleListView.Resize += SpieleListView_Resize;
            // 
            // FavoritSpalte
            // 
            FavoritSpalte.Text = "";
            FavoritSpalte.Width = 34;
            // 
            // TitelSpalte
            // 
            TitelSpalte.Text = "Titel";
            TitelSpalte.Width = 480;
            // 
            // HinzufuegenButton
            // 
            HinzufuegenButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            HinzufuegenButton.BackColor = Color.FromArgb(76, 140, 220);
            HinzufuegenButton.FlatAppearance.BorderSize = 0;
            HinzufuegenButton.FlatStyle = FlatStyle.Flat;
            HinzufuegenButton.ForeColor = Color.White;
            HinzufuegenButton.Location = new Point(15, 638);
            HinzufuegenButton.Margin = new Padding(4, 4, 4, 4);
            HinzufuegenButton.Name = "HinzufuegenButton";
            HinzufuegenButton.Size = new Size(200, 48);
            HinzufuegenButton.TabIndex = 4;
            HinzufuegenButton.Text = "+  Spiel hinzufügen";
            HinzufuegenButton.UseVisualStyleBackColor = false;
            HinzufuegenButton.Click += HinzufuegenButton_Click;
            // 
            // EntfernenButton
            // 
            EntfernenButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            EntfernenButton.BackColor = Color.FromArgb(52, 66, 82);
            EntfernenButton.FlatAppearance.BorderSize = 0;
            EntfernenButton.FlatStyle = FlatStyle.Flat;
            EntfernenButton.ForeColor = Color.White;
            EntfernenButton.Location = new Point(239, 639);
            EntfernenButton.Margin = new Padding(4, 4, 4, 4);
            EntfernenButton.Name = "EntfernenButton";
            EntfernenButton.Size = new Size(200, 48);
            EntfernenButton.TabIndex = 5;
            EntfernenButton.Text = "Entfernen";
            EntfernenButton.UseVisualStyleBackColor = false;
            EntfernenButton.Click += EntfernenButton_Click;
            // 
            // SpielenButton
            // 
            SpielenButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            SpielenButton.BackColor = Color.FromArgb(70, 150, 60);
            SpielenButton.FlatAppearance.BorderSize = 0;
            SpielenButton.FlatStyle = FlatStyle.Flat;
            SpielenButton.ForeColor = Color.White;
            SpielenButton.Location = new Point(910, 638);
            SpielenButton.Margin = new Padding(4, 4, 4, 4);
            SpielenButton.Name = "SpielenButton";
            SpielenButton.Size = new Size(200, 48);
            SpielenButton.TabIndex = 6;
            SpielenButton.Text = "▶  Spielen";
            SpielenButton.UseVisualStyleBackColor = false;
            SpielenButton.Click += SpielenButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(23, 29, 37);
            ClientSize = new Size(1125, 700);
            Controls.Add(TitelLabel);
            Controls.Add(AnzahlLabel);
            Controls.Add(SortierenLabel);
            Controls.Add(SortierenComboBox);
            Controls.Add(AbsteigendCheckBox);
            Controls.Add(SpieleListView);
            Controls.Add(HinzufuegenButton);
            Controls.Add(EntfernenButton);
            Controls.Add(SpielenButton);
            ForeColor = Color.FromArgb(220, 226, 232);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(1070, 636);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Universal Game-Launcher";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();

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
        private Button SpielenButton;
    }
}
