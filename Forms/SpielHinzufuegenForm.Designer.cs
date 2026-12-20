namespace GameLauncher.Forms
{
    partial class SpielHinzufuegenForm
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
            this.NameLabel = new System.Windows.Forms.Label();
            this.PfadLabel = new System.Windows.Forms.Label();
            this.KategorieLabel = new System.Windows.Forms.Label();
            this.PublisherLabel = new System.Windows.Forms.Label();
            this.UskLabel = new System.Windows.Forms.Label();
            this.InstallationsdatumLabel = new System.Windows.Forms.Label();
            this.NameTextBox = new System.Windows.Forms.TextBox();
            this.PfadTextBox = new System.Windows.Forms.TextBox();
            this.DurchsuchenButton = new System.Windows.Forms.Button();
            this.KategorieComboBox = new System.Windows.Forms.ComboBox();
            this.PublisherTextBox = new System.Windows.Forms.TextBox();
            this.UskComboBox = new System.Windows.Forms.ComboBox();
            this.InstallationsdatumPicker = new System.Windows.Forms.DateTimePicker();
            this.HinzufuegenButton = new System.Windows.Forms.Button();
            this.AbbrechenButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Location = new System.Drawing.Point(16, 23);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Text = "Titel";
            // 
            // PfadLabel
            // 
            this.PfadLabel.AutoSize = true;
            this.PfadLabel.Location = new System.Drawing.Point(16, 63);
            this.PfadLabel.Name = "PfadLabel";
            this.PfadLabel.Text = "Installationspfad";
            // 
            // KategorieLabel
            // 
            this.KategorieLabel.AutoSize = true;
            this.KategorieLabel.Location = new System.Drawing.Point(16, 103);
            this.KategorieLabel.Name = "KategorieLabel";
            this.KategorieLabel.Text = "Kategorie";
            // 
            // PublisherLabel
            // 
            this.PublisherLabel.AutoSize = true;
            this.PublisherLabel.Location = new System.Drawing.Point(16, 143);
            this.PublisherLabel.Name = "PublisherLabel";
            this.PublisherLabel.Text = "Publisher";
            // 
            // UskLabel
            // 
            this.UskLabel.AutoSize = true;
            this.UskLabel.Location = new System.Drawing.Point(16, 183);
            this.UskLabel.Name = "UskLabel";
            this.UskLabel.Text = "USK-Einstufung";
            // 
            // InstallationsdatumLabel
            // 
            this.InstallationsdatumLabel.AutoSize = true;
            this.InstallationsdatumLabel.Location = new System.Drawing.Point(16, 223);
            this.InstallationsdatumLabel.Name = "InstallationsdatumLabel";
            this.InstallationsdatumLabel.Text = "Installationsdatum";
            // 
            // NameTextBox
            // 
            this.NameTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(54)))), ((int)(((byte)(68)))));
            this.NameTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(226)))), ((int)(((byte)(232)))));
            this.NameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NameTextBox.MaxLength = 100;
            this.NameTextBox.Location = new System.Drawing.Point(160, 20);
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.Size = new System.Drawing.Size(344, 27);
            this.NameTextBox.TabIndex = 0;
            // 
            // PfadTextBox
            // 
            this.PfadTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(54)))), ((int)(((byte)(68)))));
            this.PfadTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(226)))), ((int)(((byte)(232)))));
            this.PfadTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PfadTextBox.MaxLength = 255;
            this.PfadTextBox.Location = new System.Drawing.Point(160, 60);
            this.PfadTextBox.Name = "PfadTextBox";
            this.PfadTextBox.Size = new System.Drawing.Size(228, 27);
            this.PfadTextBox.TabIndex = 1;
            // 
            // DurchsuchenButton
            // 
            this.DurchsuchenButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.DurchsuchenButton.FlatAppearance.BorderSize = 0;
            this.DurchsuchenButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DurchsuchenButton.ForeColor = System.Drawing.Color.White;
            this.DurchsuchenButton.Location = new System.Drawing.Point(396, 58);
            this.DurchsuchenButton.Name = "DurchsuchenButton";
            this.DurchsuchenButton.Size = new System.Drawing.Size(108, 34);
            this.DurchsuchenButton.TabIndex = 2;
            this.DurchsuchenButton.Text = "Durchsuchen";
            this.DurchsuchenButton.UseVisualStyleBackColor = false;
            this.DurchsuchenButton.Click += new System.EventHandler(this.DurchsuchenButton_Click);
            // 
            // KategorieComboBox
            // 
            this.KategorieComboBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(54)))), ((int)(((byte)(68)))));
            this.KategorieComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(226)))), ((int)(((byte)(232)))));
            this.KategorieComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.KategorieComboBox.MaxLength = 50;
            this.KategorieComboBox.Location = new System.Drawing.Point(160, 100);
            this.KategorieComboBox.Name = "KategorieComboBox";
            this.KategorieComboBox.Size = new System.Drawing.Size(200, 27);
            this.KategorieComboBox.TabIndex = 3;
            // 
            // PublisherTextBox
            // 
            this.PublisherTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(54)))), ((int)(((byte)(68)))));
            this.PublisherTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(226)))), ((int)(((byte)(232)))));
            this.PublisherTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PublisherTextBox.MaxLength = 100;
            this.PublisherTextBox.Location = new System.Drawing.Point(160, 140);
            this.PublisherTextBox.Name = "PublisherTextBox";
            this.PublisherTextBox.Size = new System.Drawing.Size(344, 27);
            this.PublisherTextBox.TabIndex = 4;
            // 
            // UskComboBox
            // 
            this.UskComboBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(54)))), ((int)(((byte)(68)))));
            this.UskComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(226)))), ((int)(((byte)(232)))));
            this.UskComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.UskComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UskComboBox.Location = new System.Drawing.Point(160, 180);
            this.UskComboBox.Name = "UskComboBox";
            this.UskComboBox.Size = new System.Drawing.Size(100, 27);
            this.UskComboBox.TabIndex = 5;
            // 
            // InstallationsdatumPicker
            // 
            this.InstallationsdatumPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.InstallationsdatumPicker.Location = new System.Drawing.Point(160, 220);
            this.InstallationsdatumPicker.Name = "InstallationsdatumPicker";
            this.InstallationsdatumPicker.Size = new System.Drawing.Size(200, 27);
            this.InstallationsdatumPicker.TabIndex = 6;
            // 
            // HinzufuegenButton
            // 
            this.HinzufuegenButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(140)))), ((int)(((byte)(220)))));
            this.HinzufuegenButton.FlatAppearance.BorderSize = 0;
            this.HinzufuegenButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HinzufuegenButton.ForeColor = System.Drawing.Color.White;
            this.HinzufuegenButton.Location = new System.Drawing.Point(270, 276);
            this.HinzufuegenButton.Name = "HinzufuegenButton";
            this.HinzufuegenButton.Size = new System.Drawing.Size(120, 34);
            this.HinzufuegenButton.TabIndex = 7;
            this.HinzufuegenButton.Text = "Hinzufügen";
            this.HinzufuegenButton.UseVisualStyleBackColor = false;
            this.HinzufuegenButton.Click += new System.EventHandler(this.HinzufuegenButton_Click);
            // 
            // AbbrechenButton
            // 
            this.AbbrechenButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.AbbrechenButton.FlatAppearance.BorderSize = 0;
            this.AbbrechenButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AbbrechenButton.ForeColor = System.Drawing.Color.White;
            this.AbbrechenButton.Location = new System.Drawing.Point(398, 276);
            this.AbbrechenButton.Name = "AbbrechenButton";
            this.AbbrechenButton.Size = new System.Drawing.Size(106, 34);
            this.AbbrechenButton.TabIndex = 8;
            this.AbbrechenButton.Text = "Abbrechen";
            this.AbbrechenButton.UseVisualStyleBackColor = false;
            this.AbbrechenButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // SpielHinzufuegenForm
            // 
            this.AcceptButton = this.HinzufuegenButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(29)))), ((int)(((byte)(37)))));
            this.CancelButton = this.AbbrechenButton;
            this.ClientSize = new System.Drawing.Size(520, 326);
            this.Controls.Add(this.NameLabel);
            this.Controls.Add(this.PfadLabel);
            this.Controls.Add(this.KategorieLabel);
            this.Controls.Add(this.PublisherLabel);
            this.Controls.Add(this.UskLabel);
            this.Controls.Add(this.InstallationsdatumLabel);
            this.Controls.Add(this.NameTextBox);
            this.Controls.Add(this.PfadTextBox);
            this.Controls.Add(this.DurchsuchenButton);
            this.Controls.Add(this.KategorieComboBox);
            this.Controls.Add(this.PublisherTextBox);
            this.Controls.Add(this.UskComboBox);
            this.Controls.Add(this.InstallationsdatumPicker);
            this.Controls.Add(this.HinzufuegenButton);
            this.Controls.Add(this.AbbrechenButton);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(226)))), ((int)(((byte)(232)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SpielHinzufuegenForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Spiel hinzufügen";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label NameLabel;
        private Label PfadLabel;
        private Label KategorieLabel;
        private Label PublisherLabel;
        private Label UskLabel;
        private Label InstallationsdatumLabel;
        private TextBox NameTextBox;
        private TextBox PfadTextBox;
        private Button DurchsuchenButton;
        private ComboBox KategorieComboBox;
        private TextBox PublisherTextBox;
        private ComboBox UskComboBox;
        private DateTimePicker InstallationsdatumPicker;
        private Button HinzufuegenButton;
        private Button AbbrechenButton;
    }
}
