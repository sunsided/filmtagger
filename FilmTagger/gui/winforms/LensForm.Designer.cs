namespace FilmTagger.gui.winforms
{
    partial class LensForm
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
            this.textBoxLensName = new System.Windows.Forms.TextBox();
            this.labelFocalLength = new System.Windows.Forms.Label();
            this.textBoxMinFocalLength = new System.Windows.Forms.TextBox();
            this.labelFocalLengthDash = new System.Windows.Forms.Label();
            this.textBoxMaxFocalLength = new System.Windows.Forms.TextBox();
            this.labelFocalLengthUnit = new System.Windows.Forms.Label();
            this.checkBoxPrimeLens = new System.Windows.Forms.CheckBox();
            this.labelMaxAperture = new System.Windows.Forms.Label();
            this.textBoxMaxMaxAperture = new System.Windows.Forms.TextBox();
            this.labelApertureDash = new System.Windows.Forms.Label();
            this.textBoxMinMaxAperture = new System.Windows.Forms.TextBox();
            this.checkBoxNameAsTag = new System.Windows.Forms.CheckBox();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.labelInfo = new System.Windows.Forms.Label();
            this.tagTextBox = new FilmTagger.gui.winforms.TagTextBox();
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
            // textBoxLensName
            // 
            this.textBoxLensName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxLensName.Location = new System.Drawing.Point(97, 12);
            this.textBoxLensName.Name = "textBoxLensName";
            this.textBoxLensName.Size = new System.Drawing.Size(300, 20);
            this.textBoxLensName.TabIndex = 1;
            this.textBoxLensName.Text = "New Lens";
            // 
            // labelFocalLength
            // 
            this.labelFocalLength.AutoSize = true;
            this.labelFocalLength.Location = new System.Drawing.Point(12, 78);
            this.labelFocalLength.Name = "labelFocalLength";
            this.labelFocalLength.Size = new System.Drawing.Size(65, 13);
            this.labelFocalLength.TabIndex = 3;
            this.labelFocalLength.Text = "&Focal length";
            // 
            // textBoxMinFocalLength
            // 
            this.textBoxMinFocalLength.Location = new System.Drawing.Point(97, 75);
            this.textBoxMinFocalLength.Name = "textBoxMinFocalLength";
            this.textBoxMinFocalLength.Size = new System.Drawing.Size(59, 20);
            this.textBoxMinFocalLength.TabIndex = 4;
            this.textBoxMinFocalLength.Text = "10";
            this.textBoxMinFocalLength.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMinFocalLength_KeyPress);
            // 
            // labelFocalLengthDash
            // 
            this.labelFocalLengthDash.AutoSize = true;
            this.labelFocalLengthDash.Location = new System.Drawing.Point(162, 78);
            this.labelFocalLengthDash.Name = "labelFocalLengthDash";
            this.labelFocalLengthDash.Size = new System.Drawing.Size(10, 13);
            this.labelFocalLengthDash.TabIndex = 5;
            this.labelFocalLengthDash.Text = "-";
            // 
            // textBoxMaxFocalLength
            // 
            this.textBoxMaxFocalLength.Location = new System.Drawing.Point(178, 75);
            this.textBoxMaxFocalLength.Name = "textBoxMaxFocalLength";
            this.textBoxMaxFocalLength.Size = new System.Drawing.Size(59, 20);
            this.textBoxMaxFocalLength.TabIndex = 6;
            this.textBoxMaxFocalLength.Text = "20";
            this.textBoxMaxFocalLength.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMaxFocalLength_KeyPress);
            // 
            // labelFocalLengthUnit
            // 
            this.labelFocalLengthUnit.AutoSize = true;
            this.labelFocalLengthUnit.Location = new System.Drawing.Point(243, 78);
            this.labelFocalLengthUnit.Name = "labelFocalLengthUnit";
            this.labelFocalLengthUnit.Size = new System.Drawing.Size(23, 13);
            this.labelFocalLengthUnit.TabIndex = 7;
            this.labelFocalLengthUnit.Text = "mm";
            // 
            // checkBoxPrimeLens
            // 
            this.checkBoxPrimeLens.AutoSize = true;
            this.checkBoxPrimeLens.Location = new System.Drawing.Point(281, 77);
            this.checkBoxPrimeLens.Name = "checkBoxPrimeLens";
            this.checkBoxPrimeLens.Size = new System.Drawing.Size(78, 17);
            this.checkBoxPrimeLens.TabIndex = 8;
            this.checkBoxPrimeLens.Text = "&Prime Lens";
            this.checkBoxPrimeLens.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.checkBoxPrimeLens.UseVisualStyleBackColor = true;
            this.checkBoxPrimeLens.CheckedChanged += new System.EventHandler(this.checkBoxPrimeLens_CheckedChanged);
            // 
            // labelMaxAperture
            // 
            this.labelMaxAperture.AutoSize = true;
            this.labelMaxAperture.Location = new System.Drawing.Point(12, 111);
            this.labelMaxAperture.Name = "labelMaxAperture";
            this.labelMaxAperture.Size = new System.Drawing.Size(72, 13);
            this.labelMaxAperture.TabIndex = 9;
            this.labelMaxAperture.Text = "Max. &aperture";
            // 
            // textBoxMaxMaxAperture
            // 
            this.textBoxMaxMaxAperture.Location = new System.Drawing.Point(178, 108);
            this.textBoxMaxMaxAperture.Name = "textBoxMaxMaxAperture";
            this.textBoxMaxMaxAperture.Size = new System.Drawing.Size(59, 20);
            this.textBoxMaxMaxAperture.TabIndex = 12;
            this.textBoxMaxMaxAperture.Text = "5.6";
            this.textBoxMaxMaxAperture.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMaxMaxAperture_KeyPress);
            // 
            // labelApertureDash
            // 
            this.labelApertureDash.AutoSize = true;
            this.labelApertureDash.Location = new System.Drawing.Point(162, 111);
            this.labelApertureDash.Name = "labelApertureDash";
            this.labelApertureDash.Size = new System.Drawing.Size(10, 13);
            this.labelApertureDash.TabIndex = 11;
            this.labelApertureDash.Text = "-";
            // 
            // textBoxMinMaxAperture
            // 
            this.textBoxMinMaxAperture.Location = new System.Drawing.Point(97, 108);
            this.textBoxMinMaxAperture.Name = "textBoxMinMaxAperture";
            this.textBoxMinMaxAperture.Size = new System.Drawing.Size(59, 20);
            this.textBoxMinMaxAperture.TabIndex = 10;
            this.textBoxMinMaxAperture.Text = "3.5";
            this.textBoxMinMaxAperture.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMinMaxAperture_KeyPress);
            // 
            // checkBoxNameAsTag
            // 
            this.checkBoxNameAsTag.AutoSize = true;
            this.checkBoxNameAsTag.Location = new System.Drawing.Point(97, 38);
            this.checkBoxNameAsTag.Name = "checkBoxNameAsTag";
            this.checkBoxNameAsTag.Size = new System.Drawing.Size(106, 17);
            this.checkBoxNameAsTag.TabIndex = 2;
            this.checkBoxNameAsTag.Text = "Use name as &tag";
            this.checkBoxNameAsTag.UseVisualStyleBackColor = true;
            // 
            // buttonOK
            // 
            this.buttonOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonOK.Location = new System.Drawing.Point(322, 261);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(75, 23);
            this.buttonOK.TabIndex = 15;
            this.buttonOK.Text = "&OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(241, 261);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 16;
            this.buttonCancel.Text = "&Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 140);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "&Keywords";
            // 
            // labelInfo
            // 
            this.labelInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.labelInfo.Location = new System.Drawing.Point(94, 140);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(303, 31);
            this.labelInfo.TabIndex = 17;
            this.labelInfo.Text = "Enter the keywords in the textbox. Use a comma to separate multiple keywords, i.e" +
                ". \'beach, sunset\'.";
            // 
            // tagTextBox
            // 
            this.tagTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tagTextBox.Location = new System.Drawing.Point(97, 174);
            this.tagTextBox.Multiline = true;
            this.tagTextBox.Name = "tagTextBox";
            this.tagTextBox.Size = new System.Drawing.Size(300, 69);
            this.tagTextBox.TabIndex = 14;
            // 
            // LensForm
            // 
            this.AcceptButton = this.buttonOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(409, 296);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.tagTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.checkBoxNameAsTag);
            this.Controls.Add(this.textBoxMaxMaxAperture);
            this.Controls.Add(this.labelApertureDash);
            this.Controls.Add(this.textBoxMinMaxAperture);
            this.Controls.Add(this.labelMaxAperture);
            this.Controls.Add(this.checkBoxPrimeLens);
            this.Controls.Add(this.labelFocalLengthUnit);
            this.Controls.Add(this.textBoxMaxFocalLength);
            this.Controls.Add(this.labelFocalLengthDash);
            this.Controls.Add(this.textBoxMinFocalLength);
            this.Controls.Add(this.labelFocalLength);
            this.Controls.Add(this.textBoxLensName);
            this.Controls.Add(this.labelLensName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LensForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lens Definition";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelLensName;
        private System.Windows.Forms.TextBox textBoxLensName;
        private System.Windows.Forms.Label labelFocalLength;
        private System.Windows.Forms.TextBox textBoxMinFocalLength;
        private System.Windows.Forms.Label labelFocalLengthDash;
        private System.Windows.Forms.TextBox textBoxMaxFocalLength;
        private System.Windows.Forms.Label labelFocalLengthUnit;
        private System.Windows.Forms.CheckBox checkBoxPrimeLens;
        private System.Windows.Forms.Label labelMaxAperture;
        private System.Windows.Forms.TextBox textBoxMaxMaxAperture;
        private System.Windows.Forms.Label labelApertureDash;
        private System.Windows.Forms.TextBox textBoxMinMaxAperture;
        private System.Windows.Forms.CheckBox checkBoxNameAsTag;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label label2;
        private TagTextBox tagTextBox;
        private System.Windows.Forms.Label labelInfo;
    }
}