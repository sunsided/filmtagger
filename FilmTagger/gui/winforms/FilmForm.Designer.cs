namespace FilmTagger.gui.winforms
{
    partial class FilmForm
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
            this.labelLensName = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelSensitivityASA = new System.Windows.Forms.Label();
            this.textBoxFilmSpeedASA = new FilmTagger.gui.winforms.NumberOnlyTextBox();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.labelInfo = new System.Windows.Forms.Label();
            this.tagTextBox = new FilmTagger.gui.winforms.TagTextBox();
            this.labelFilmType = new System.Windows.Forms.Label();
            this.comboBoxFilmType = new System.Windows.Forms.ComboBox();
            this.comboBoxFilmColorType = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // labelLensName
            // 
            this.labelLensName.AutoSize = true;
            this.labelLensName.Location = new System.Drawing.Point(12, 15);
            this.labelLensName.Name = "labelLensName";
            this.labelLensName.Size = new System.Drawing.Size(35, 13);
            this.labelLensName.TabIndex = 0;
            this.labelLensName.Text = "&Name";
            // 
            // textBoxName
            // 
            this.textBoxName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxName.Location = new System.Drawing.Point(97, 12);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(300, 20);
            this.textBoxName.TabIndex = 1;
            this.textBoxName.Text = "New Film";
            // 
            // labelSensitivityASA
            // 
            this.labelSensitivityASA.AutoSize = true;
            this.labelSensitivityASA.Location = new System.Drawing.Point(12, 41);
            this.labelSensitivityASA.Name = "labelSensitivityASA";
            this.labelSensitivityASA.Size = new System.Drawing.Size(28, 13);
            this.labelSensitivityASA.TabIndex = 3;
            this.labelSensitivityASA.Text = "&ASA";
            // 
            // textBoxFilmSpeedASA
            // 
            this.textBoxFilmSpeedASA.AllowFloatingPoint = false;
            this.textBoxFilmSpeedASA.Location = new System.Drawing.Point(97, 38);
            this.textBoxFilmSpeedASA.Name = "textBoxFilmSpeedASA";
            this.textBoxFilmSpeedASA.Size = new System.Drawing.Size(59, 20);
            this.textBoxFilmSpeedASA.TabIndex = 4;
            this.textBoxFilmSpeedASA.Text = "100";
            this.textBoxFilmSpeedASA.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBoxMinFocalLengthKeyPress);
            // 
            // buttonOK
            // 
            this.buttonOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonOK.Location = new System.Drawing.Point(322, 225);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(75, 23);
            this.buttonOK.TabIndex = 15;
            this.buttonOK.Text = "&OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.ButtonOkClick);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(241, 225);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 16;
            this.buttonCancel.Text = "&Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.ButtonCancelClick);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "&Keywords";
            // 
            // labelInfo
            // 
            this.labelInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.labelInfo.Location = new System.Drawing.Point(94, 104);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(303, 31);
            this.labelInfo.TabIndex = 17;
            this.labelInfo.Text = "Enter the keywords in the textbox. Use a comma to separate multiple keywords, i.e" +
                ". \'beach, sunset\'.";
            // 
            // tagTextBox
            // 
            this.tagTextBox.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.tagTextBox.Location = new System.Drawing.Point(97, 138);
            this.tagTextBox.Multiline = true;
            this.tagTextBox.Name = "tagTextBox";
            this.tagTextBox.Size = new System.Drawing.Size(300, 69);
            this.tagTextBox.TabIndex = 14;
            // 
            // labelFilmType
            // 
            this.labelFilmType.AutoSize = true;
            this.labelFilmType.Location = new System.Drawing.Point(12, 67);
            this.labelFilmType.Name = "labelFilmType";
            this.labelFilmType.Size = new System.Drawing.Size(52, 13);
            this.labelFilmType.TabIndex = 18;
            this.labelFilmType.Text = "Film &Type";
            // 
            // comboBoxFilmType
            // 
            this.comboBoxFilmType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilmType.FormattingEnabled = true;
            this.comboBoxFilmType.Location = new System.Drawing.Point(254, 64);
            this.comboBoxFilmType.Name = "comboBoxFilmType";
            this.comboBoxFilmType.Size = new System.Drawing.Size(143, 21);
            this.comboBoxFilmType.TabIndex = 19;
            // 
            // comboBoxFilmColorType
            // 
            this.comboBoxFilmColorType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilmColorType.FormattingEnabled = true;
            this.comboBoxFilmColorType.Location = new System.Drawing.Point(97, 64);
            this.comboBoxFilmColorType.Name = "comboBoxFilmColorType";
            this.comboBoxFilmColorType.Size = new System.Drawing.Size(143, 21);
            this.comboBoxFilmColorType.TabIndex = 20;
            // 
            // FilmForm
            // 
            this.AcceptButton = this.buttonOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(409, 260);
            this.Controls.Add(this.comboBoxFilmColorType);
            this.Controls.Add(this.comboBoxFilmType);
            this.Controls.Add(this.labelFilmType);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.tagTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.textBoxFilmSpeedASA);
            this.Controls.Add(this.labelSensitivityASA);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.labelLensName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FilmForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Film Definition";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelLensName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelSensitivityASA;
        private NumberOnlyTextBox textBoxFilmSpeedASA;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label label2;
        private TagTextBox tagTextBox;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.Label labelFilmType;
        private System.Windows.Forms.ComboBox comboBoxFilmType;
        private System.Windows.Forms.ComboBox comboBoxFilmColorType;
    }
}