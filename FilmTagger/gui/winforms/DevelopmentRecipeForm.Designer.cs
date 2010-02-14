namespace FilmTagger.gui.winforms
{
    partial class DevelopmentRecipeForm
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
            System.Windows.Forms.Label labelLensName;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label labelInfo;
            System.Windows.Forms.Label labelDeveloper;
            System.Windows.Forms.Label labelTargetSensitivity;
            System.Windows.Forms.Label labelASA;
            System.Windows.Forms.Label labelDilution;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label labelH;
            System.Windows.Forms.Label labelM;
            System.Windows.Forms.Label labelS;
            System.Windows.Forms.Label labelTemperature;
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.comboBoxFilm = new System.Windows.Forms.ComboBox();
            this.comboBoxDeveloper = new System.Windows.Forms.ComboBox();
            this.radioButtonDilution1pn = new System.Windows.Forms.RadioButton();
            this.radioButtonDilutionEx = new System.Windows.Forms.RadioButton();
            this.textBoxDilutionEx = new System.Windows.Forms.TextBox();
            this.comboBoxTemperatureUnit = new System.Windows.Forms.ComboBox();
            this.checkBoxStandDevelopment = new System.Windows.Forms.CheckBox();
            this.buttonAddFilm = new System.Windows.Forms.Button();
            this.buttonAddDeveloper = new System.Windows.Forms.Button();
            this.labelPushPull = new System.Windows.Forms.Label();
            this.textBoxTemperature = new FilmTagger.gui.winforms.NumberOnlyTextBox();
            this.textBoxDevTimeS = new FilmTagger.gui.winforms.NumberOnlyTextBox();
            this.textBoxDevTimeM = new FilmTagger.gui.winforms.NumberOnlyTextBox();
            this.textBoxDevTimeH = new FilmTagger.gui.winforms.NumberOnlyTextBox();
            this.textBoxDilution = new FilmTagger.gui.winforms.NumberOnlyTextBox();
            this.textBoxTargetSensitivityASA = new FilmTagger.gui.winforms.NumberOnlyTextBox();
            this.tagTextBox = new FilmTagger.gui.winforms.TagTextBox();
            labelLensName = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            labelInfo = new System.Windows.Forms.Label();
            labelDeveloper = new System.Windows.Forms.Label();
            labelTargetSensitivity = new System.Windows.Forms.Label();
            labelASA = new System.Windows.Forms.Label();
            labelDilution = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            labelH = new System.Windows.Forms.Label();
            labelM = new System.Windows.Forms.Label();
            labelS = new System.Windows.Forms.Label();
            labelTemperature = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelLensName
            // 
            labelLensName.AutoSize = true;
            labelLensName.Location = new System.Drawing.Point(12, 15);
            labelLensName.Name = "labelLensName";
            labelLensName.Size = new System.Drawing.Size(25, 13);
            labelLensName.TabIndex = 1;
            labelLensName.Text = "&Film";
            // 
            // label2
            // 
            label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(12, 213);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(53, 13);
            label2.TabIndex = 27;
            label2.Text = "&Keywords";
            // 
            // labelInfo
            // 
            labelInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            labelInfo.Location = new System.Drawing.Point(94, 213);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new System.Drawing.Size(303, 31);
            labelInfo.TabIndex = 28;
            labelInfo.Text = "Enter the keywords in the textbox. Use a comma to separate multiple keywords, i.e" +
                ". \'beach, sunset\'.";
            // 
            // labelDeveloper
            // 
            labelDeveloper.AutoSize = true;
            labelDeveloper.Location = new System.Drawing.Point(12, 42);
            labelDeveloper.Name = "labelDeveloper";
            labelDeveloper.Size = new System.Drawing.Size(56, 13);
            labelDeveloper.TabIndex = 4;
            labelDeveloper.Text = "&Developer";
            // 
            // labelTargetSensitivity
            // 
            labelTargetSensitivity.AutoSize = true;
            labelTargetSensitivity.Location = new System.Drawing.Point(12, 69);
            labelTargetSensitivity.Name = "labelTargetSensitivity";
            labelTargetSensitivity.Size = new System.Drawing.Size(54, 13);
            labelTargetSensitivity.TabIndex = 7;
            labelTargetSensitivity.Text = "&Sensitivity";
            // 
            // labelASA
            // 
            labelASA.AutoSize = true;
            labelASA.Location = new System.Drawing.Point(203, 69);
            labelASA.Name = "labelASA";
            labelASA.Size = new System.Drawing.Size(28, 13);
            labelASA.TabIndex = 9;
            labelASA.Text = "ASA";
            // 
            // labelDilution
            // 
            labelDilution.AutoSize = true;
            labelDilution.Location = new System.Drawing.Point(12, 108);
            labelDilution.Name = "labelDilution";
            labelDilution.Size = new System.Drawing.Size(42, 13);
            labelDilution.TabIndex = 11;
            labelDilution.Text = "Di&lution";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(12, 134);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(47, 13);
            label1.TabIndex = 16;
            label1.Text = "D&uration";
            // 
            // labelH
            // 
            labelH.AutoSize = true;
            labelH.Location = new System.Drawing.Point(136, 134);
            labelH.Name = "labelH";
            labelH.Size = new System.Drawing.Size(13, 13);
            labelH.TabIndex = 17;
            labelH.Text = "&h";
            // 
            // labelM
            // 
            labelM.AutoSize = true;
            labelM.Location = new System.Drawing.Point(198, 134);
            labelM.Name = "labelM";
            labelM.Size = new System.Drawing.Size(15, 13);
            labelM.TabIndex = 19;
            labelM.Text = "&m";
            // 
            // labelS
            // 
            labelS.AutoSize = true;
            labelS.Location = new System.Drawing.Point(261, 134);
            labelS.Name = "labelS";
            labelS.Size = new System.Drawing.Size(12, 13);
            labelS.TabIndex = 21;
            labelS.Text = "&s";
            // 
            // labelTemperature
            // 
            labelTemperature.AutoSize = true;
            labelTemperature.Location = new System.Drawing.Point(12, 166);
            labelTemperature.Name = "labelTemperature";
            labelTemperature.Size = new System.Drawing.Size(67, 13);
            labelTemperature.TabIndex = 24;
            labelTemperature.Text = "&Temperature";
            // 
            // buttonOK
            // 
            this.buttonOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonOK.Enabled = false;
            this.buttonOK.Location = new System.Drawing.Point(322, 334);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(75, 23);
            this.buttonOK.TabIndex = 30;
            this.buttonOK.Text = "&OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(241, 334);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 31;
            this.buttonCancel.Text = "&Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // comboBoxFilm
            // 
            this.comboBoxFilm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilm.FormattingEnabled = true;
            this.comboBoxFilm.Location = new System.Drawing.Point(97, 12);
            this.comboBoxFilm.Name = "comboBoxFilm";
            this.comboBoxFilm.Size = new System.Drawing.Size(261, 21);
            this.comboBoxFilm.TabIndex = 2;
            this.comboBoxFilm.SelectedValueChanged += new System.EventHandler(this.comboBoxFilm_SelectedValueChanged);
            // 
            // comboBoxDeveloper
            // 
            this.comboBoxDeveloper.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDeveloper.FormattingEnabled = true;
            this.comboBoxDeveloper.Location = new System.Drawing.Point(97, 39);
            this.comboBoxDeveloper.Name = "comboBoxDeveloper";
            this.comboBoxDeveloper.Size = new System.Drawing.Size(261, 21);
            this.comboBoxDeveloper.TabIndex = 5;
            this.comboBoxDeveloper.SelectedValueChanged += new System.EventHandler(this.comboBoxDeveloper_SelectedValueChanged);
            // 
            // radioButtonDilution1pn
            // 
            this.radioButtonDilution1pn.AutoSize = true;
            this.radioButtonDilution1pn.Checked = true;
            this.radioButtonDilution1pn.Location = new System.Drawing.Point(97, 106);
            this.radioButtonDilution1pn.Name = "radioButtonDilution1pn";
            this.radioButtonDilution1pn.Size = new System.Drawing.Size(37, 17);
            this.radioButtonDilution1pn.TabIndex = 12;
            this.radioButtonDilution1pn.TabStop = true;
            this.radioButtonDilution1pn.Text = "1+";
            this.radioButtonDilution1pn.UseVisualStyleBackColor = true;
            this.radioButtonDilution1pn.CheckedChanged += new System.EventHandler(this.radioButtonDilution1pn_CheckedChanged);
            // 
            // radioButtonDilutionEx
            // 
            this.radioButtonDilutionEx.AutoSize = true;
            this.radioButtonDilutionEx.Location = new System.Drawing.Point(223, 106);
            this.radioButtonDilutionEx.Name = "radioButtonDilutionEx";
            this.radioButtonDilutionEx.Size = new System.Drawing.Size(62, 17);
            this.radioButtonDilutionEx.TabIndex = 14;
            this.radioButtonDilutionEx.Text = "custom:";
            this.radioButtonDilutionEx.UseVisualStyleBackColor = true;
            this.radioButtonDilutionEx.CheckedChanged += new System.EventHandler(this.radioButtonDilutionEx_CheckedChanged);
            // 
            // textBoxDilutionEx
            // 
            this.textBoxDilutionEx.Enabled = false;
            this.textBoxDilutionEx.Location = new System.Drawing.Point(284, 105);
            this.textBoxDilutionEx.Name = "textBoxDilutionEx";
            this.textBoxDilutionEx.Size = new System.Drawing.Size(113, 20);
            this.textBoxDilutionEx.TabIndex = 15;
            // 
            // comboBoxTemperatureUnit
            // 
            this.comboBoxTemperatureUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTemperatureUnit.FormattingEnabled = true;
            this.comboBoxTemperatureUnit.Location = new System.Drawing.Point(159, 163);
            this.comboBoxTemperatureUnit.Name = "comboBoxTemperatureUnit";
            this.comboBoxTemperatureUnit.Size = new System.Drawing.Size(38, 21);
            this.comboBoxTemperatureUnit.TabIndex = 26;
            // 
            // checkBoxStandDevelopment
            // 
            this.checkBoxStandDevelopment.AutoSize = true;
            this.checkBoxStandDevelopment.Location = new System.Drawing.Point(284, 133);
            this.checkBoxStandDevelopment.Name = "checkBoxStandDevelopment";
            this.checkBoxStandDevelopment.Size = new System.Drawing.Size(118, 17);
            this.checkBoxStandDevelopment.TabIndex = 23;
            this.checkBoxStandDevelopment.Text = "St&and development";
            this.checkBoxStandDevelopment.UseVisualStyleBackColor = true;
            // 
            // buttonAddFilm
            // 
            this.buttonAddFilm.Location = new System.Drawing.Point(364, 10);
            this.buttonAddFilm.Name = "buttonAddFilm";
            this.buttonAddFilm.Size = new System.Drawing.Size(33, 23);
            this.buttonAddFilm.TabIndex = 3;
            this.buttonAddFilm.Text = "...";
            this.buttonAddFilm.UseVisualStyleBackColor = true;
            // 
            // buttonAddDeveloper
            // 
            this.buttonAddDeveloper.Location = new System.Drawing.Point(364, 37);
            this.buttonAddDeveloper.Name = "buttonAddDeveloper";
            this.buttonAddDeveloper.Size = new System.Drawing.Size(33, 23);
            this.buttonAddDeveloper.TabIndex = 6;
            this.buttonAddDeveloper.Text = "...";
            this.buttonAddDeveloper.UseVisualStyleBackColor = true;
            // 
            // labelPushPull
            // 
            this.labelPushPull.AutoSize = true;
            this.labelPushPull.Location = new System.Drawing.Point(237, 69);
            this.labelPushPull.Name = "labelPushPull";
            this.labelPushPull.Size = new System.Drawing.Size(75, 13);
            this.labelPushPull.TabIndex = 10;
            this.labelPushPull.Text = "pushed/pulled";
            this.labelPushPull.Visible = false;
            // 
            // textBoxTemperature
            // 
            this.textBoxTemperature.AllowFloatingPoint = false;
            this.textBoxTemperature.Location = new System.Drawing.Point(97, 163);
            this.textBoxTemperature.Name = "textBoxTemperature";
            this.textBoxTemperature.Size = new System.Drawing.Size(52, 20);
            this.textBoxTemperature.TabIndex = 25;
            // 
            // textBoxDevTimeS
            // 
            this.textBoxDevTimeS.AllowFloatingPoint = false;
            this.textBoxDevTimeS.Location = new System.Drawing.Point(223, 131);
            this.textBoxDevTimeS.MaxLength = 2;
            this.textBoxDevTimeS.Name = "textBoxDevTimeS";
            this.textBoxDevTimeS.Size = new System.Drawing.Size(37, 20);
            this.textBoxDevTimeS.TabIndex = 22;
            this.textBoxDevTimeS.Text = "0";
            // 
            // textBoxDevTimeM
            // 
            this.textBoxDevTimeM.AllowFloatingPoint = false;
            this.textBoxDevTimeM.Location = new System.Drawing.Point(159, 131);
            this.textBoxDevTimeM.MaxLength = 2;
            this.textBoxDevTimeM.Name = "textBoxDevTimeM";
            this.textBoxDevTimeM.Size = new System.Drawing.Size(37, 20);
            this.textBoxDevTimeM.TabIndex = 20;
            this.textBoxDevTimeM.Text = "10";
            // 
            // textBoxDevTimeH
            // 
            this.textBoxDevTimeH.AllowFloatingPoint = false;
            this.textBoxDevTimeH.Location = new System.Drawing.Point(97, 131);
            this.textBoxDevTimeH.MaxLength = 2;
            this.textBoxDevTimeH.Name = "textBoxDevTimeH";
            this.textBoxDevTimeH.Size = new System.Drawing.Size(37, 20);
            this.textBoxDevTimeH.TabIndex = 18;
            this.textBoxDevTimeH.Text = "0";
            // 
            // textBoxDilution
            // 
            this.textBoxDilution.AllowFloatingPoint = false;
            this.textBoxDilution.Location = new System.Drawing.Point(131, 105);
            this.textBoxDilution.Name = "textBoxDilution";
            this.textBoxDilution.Size = new System.Drawing.Size(66, 20);
            this.textBoxDilution.TabIndex = 13;
            // 
            // textBoxTargetSensitivityASA
            // 
            this.textBoxTargetSensitivityASA.AllowFloatingPoint = false;
            this.textBoxTargetSensitivityASA.Location = new System.Drawing.Point(97, 66);
            this.textBoxTargetSensitivityASA.Name = "textBoxTargetSensitivityASA";
            this.textBoxTargetSensitivityASA.Size = new System.Drawing.Size(100, 20);
            this.textBoxTargetSensitivityASA.TabIndex = 8;
            this.textBoxTargetSensitivityASA.TextChanged += new System.EventHandler(this.textBoxTargetSensitivityASA_TextChanged);
            this.textBoxTargetSensitivityASA.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxTargetSensitivityASA_KeyPress);
            // 
            // tagTextBox
            // 
            this.tagTextBox.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.tagTextBox.Location = new System.Drawing.Point(97, 247);
            this.tagTextBox.Multiline = true;
            this.tagTextBox.Name = "tagTextBox";
            this.tagTextBox.Size = new System.Drawing.Size(300, 69);
            this.tagTextBox.TabIndex = 29;
            // 
            // DevelopmentRecipeForm
            // 
            this.AcceptButton = this.buttonOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(409, 369);
            this.Controls.Add(this.labelPushPull);
            this.Controls.Add(this.buttonAddDeveloper);
            this.Controls.Add(this.buttonAddFilm);
            this.Controls.Add(this.checkBoxStandDevelopment);
            this.Controls.Add(this.comboBoxTemperatureUnit);
            this.Controls.Add(this.textBoxTemperature);
            this.Controls.Add(labelTemperature);
            this.Controls.Add(labelS);
            this.Controls.Add(this.textBoxDevTimeS);
            this.Controls.Add(labelM);
            this.Controls.Add(this.textBoxDevTimeM);
            this.Controls.Add(labelH);
            this.Controls.Add(this.textBoxDevTimeH);
            this.Controls.Add(label1);
            this.Controls.Add(this.textBoxDilutionEx);
            this.Controls.Add(this.radioButtonDilutionEx);
            this.Controls.Add(this.textBoxDilution);
            this.Controls.Add(this.radioButtonDilution1pn);
            this.Controls.Add(labelDilution);
            this.Controls.Add(labelASA);
            this.Controls.Add(this.textBoxTargetSensitivityASA);
            this.Controls.Add(labelTargetSensitivity);
            this.Controls.Add(this.comboBoxDeveloper);
            this.Controls.Add(labelDeveloper);
            this.Controls.Add(this.comboBoxFilm);
            this.Controls.Add(labelInfo);
            this.Controls.Add(this.tagTextBox);
            this.Controls.Add(label2);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(labelLensName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "DevelopmentRecipeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Development Recipe Definition";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private TagTextBox tagTextBox;
        private System.Windows.Forms.ComboBox comboBoxFilm;
        private System.Windows.Forms.ComboBox comboBoxDeveloper;
        private NumberOnlyTextBox textBoxTargetSensitivityASA;
        private System.Windows.Forms.RadioButton radioButtonDilution1pn;
        private NumberOnlyTextBox textBoxDilution;
        private System.Windows.Forms.RadioButton radioButtonDilutionEx;
        private System.Windows.Forms.TextBox textBoxDilutionEx;
        private NumberOnlyTextBox textBoxDevTimeH;
        private NumberOnlyTextBox textBoxDevTimeM;
        private NumberOnlyTextBox textBoxDevTimeS;
        private NumberOnlyTextBox textBoxTemperature;
        private System.Windows.Forms.ComboBox comboBoxTemperatureUnit;
        private System.Windows.Forms.CheckBox checkBoxStandDevelopment;
        private System.Windows.Forms.Button buttonAddFilm;
        private System.Windows.Forms.Button buttonAddDeveloper;
        private System.Windows.Forms.Label labelPushPull;
    }
}