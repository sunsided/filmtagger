namespace FilmTagger.gui.winforms
{
    partial class MainForm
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
            System.Windows.Forms.ToolStripSeparator menuElementsSeparator1;
            this.toolStripContainer1 = new System.Windows.Forms.ToolStripContainer();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuElements = new System.Windows.Forms.ToolStripMenuItem();
            this.menuElementsFilms = new System.Windows.Forms.ToolStripMenuItem();
            this.menuElementsDevelopers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuElementsRecipes = new System.Windows.Forms.ToolStripMenuItem();
            this.menuElementsLenses = new System.Windows.Forms.ToolStripMenuItem();
            this.menuElementsCameras = new System.Windows.Forms.ToolStripMenuItem();
            menuElementsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripContainer1.TopToolStripPanel.SuspendLayout();
            this.toolStripContainer1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripContainer1
            // 
            // 
            // toolStripContainer1.ContentPanel
            // 
            this.toolStripContainer1.ContentPanel.Size = new System.Drawing.Size(546, 419);
            this.toolStripContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer1.Location = new System.Drawing.Point(0, 0);
            this.toolStripContainer1.Name = "toolStripContainer1";
            this.toolStripContainer1.Size = new System.Drawing.Size(546, 443);
            this.toolStripContainer1.TabIndex = 0;
            this.toolStripContainer1.Text = "toolStripContainer1";
            // 
            // toolStripContainer1.TopToolStripPanel
            // 
            this.toolStripContainer1.TopToolStripPanel.Controls.Add(this.menuStrip1);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuElements});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(546, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "mainMenu";
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFileExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(37, 20);
            this.menuFile.Text = "&File";
            // 
            // menuFileExit
            // 
            this.menuFileExit.Name = "menuFileExit";
            this.menuFileExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.menuFileExit.Size = new System.Drawing.Size(134, 22);
            this.menuFileExit.Text = "E&xit";
            this.menuFileExit.Click += new System.EventHandler(this.ExitToolStripMenuItemClick);
            // 
            // menuElements
            // 
            this.menuElements.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuElementsFilms,
            this.menuElementsDevelopers,
            this.menuElementsRecipes,
            menuElementsSeparator1,
            this.menuElementsLenses,
            this.menuElementsCameras});
            this.menuElements.Name = "menuElements";
            this.menuElements.Size = new System.Drawing.Size(67, 20);
            this.menuElements.Text = "&Elements";
            // 
            // menuElementsFilms
            // 
            this.menuElementsFilms.Name = "menuElementsFilms";
            this.menuElementsFilms.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt)
                        | System.Windows.Forms.Keys.F)));
            this.menuElementsFilms.Size = new System.Drawing.Size(255, 22);
            this.menuElementsFilms.Text = "Manage &Films ...";
            this.menuElementsFilms.Click += new System.EventHandler(this.MenuElementsFilmsClick);
            // 
            // menuElementsDevelopers
            // 
            this.menuElementsDevelopers.Name = "menuElementsDevelopers";
            this.menuElementsDevelopers.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt)
                        | System.Windows.Forms.Keys.D)));
            this.menuElementsDevelopers.Size = new System.Drawing.Size(255, 22);
            this.menuElementsDevelopers.Text = "Manage &Developers ...";
            this.menuElementsDevelopers.Click += new System.EventHandler(this.MenuElementsDevelopersClick);
            // 
            // menuElementsRecipes
            // 
            this.menuElementsRecipes.Name = "menuElementsRecipes";
            this.menuElementsRecipes.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt)
                        | System.Windows.Forms.Keys.R)));
            this.menuElementsRecipes.Size = new System.Drawing.Size(255, 22);
            this.menuElementsRecipes.Text = "Manage &Recipes ...";
            this.menuElementsRecipes.Click += new System.EventHandler(this.MenuElementsRecipesClick);
            // 
            // menuElementsSeparator1
            // 
            menuElementsSeparator1.Name = "menuElementsSeparator1";
            menuElementsSeparator1.Size = new System.Drawing.Size(252, 6);
            // 
            // menuElementsLenses
            // 
            this.menuElementsLenses.Name = "menuElementsLenses";
            this.menuElementsLenses.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt)
                        | System.Windows.Forms.Keys.L)));
            this.menuElementsLenses.Size = new System.Drawing.Size(255, 22);
            this.menuElementsLenses.Text = "Manage &Lenses ...";
            this.menuElementsLenses.Click += new System.EventHandler(this.MenuElementsLensesClick);
            // 
            // menuElementsCameras
            // 
            this.menuElementsCameras.Name = "menuElementsCameras";
            this.menuElementsCameras.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt)
                        | System.Windows.Forms.Keys.C)));
            this.menuElementsCameras.Size = new System.Drawing.Size(255, 22);
            this.menuElementsCameras.Text = "Manage &Cameras ...";
            this.menuElementsCameras.Click += new System.EventHandler(this.MenuElementsCamerasClick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(546, 443);
            this.Controls.Add(this.toolStripContainer1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "Filmtagger";
            this.toolStripContainer1.TopToolStripPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.PerformLayout();
            this.toolStripContainer1.ResumeLayout(false);
            this.toolStripContainer1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolStripContainer toolStripContainer1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuFileExit;
        private System.Windows.Forms.ToolStripMenuItem menuElements;
        private System.Windows.Forms.ToolStripMenuItem menuElementsFilms;
        private System.Windows.Forms.ToolStripMenuItem menuElementsDevelopers;
        private System.Windows.Forms.ToolStripMenuItem menuElementsRecipes;
        private System.Windows.Forms.ToolStripMenuItem menuElementsLenses;
        private System.Windows.Forms.ToolStripMenuItem menuElementsCameras;
    }
}