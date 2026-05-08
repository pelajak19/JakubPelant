namespace Grafeditor
{
    partial class formMain
    {
        /// <summary>
        /// Vyžaduje se proměnná návrháře.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Uvolněte všechny používané prostředky.
        /// </summary>
        /// <param name="disposing">hodnota true, když by se měl spravovaný prostředek odstranit; jinak false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kód generovaný Návrhářem Windows Form

        /// <summary>
        /// Metoda vyžadovaná pro podporu Návrháře - neupravovat
        /// obsah této metody v editoru kódu.
        /// </summary>
        private void InitializeComponent()
        {
            this.pbPlatno = new System.Windows.Forms.PictureBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblSouradniceMysi = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.novýToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.otevřítToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uložitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.konecToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btClear = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pbBlack = new System.Windows.Forms.PictureBox();
            this.btMore = new System.Windows.Forms.Button();
            this.pbWhite = new System.Windows.Forms.PictureBox();
            this.pbBlue = new System.Windows.Forms.PictureBox();
            this.pbYellow = new System.Windows.Forms.PictureBox();
            this.pbRed = new System.Windows.Forms.PictureBox();
            this.pbAktualniBarva = new System.Windows.Forms.PictureBox();
            this.pbBarvaPozadí = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbTloustka = new System.Windows.Forms.TrackBar();
            this.txtBoxTloustka = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlatno)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbBlack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbWhite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBlue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbYellow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAktualniBarva)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBarvaPozadí)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbTloustka)).BeginInit();
            this.SuspendLayout();
            // 
            // pbPlatno
            // 
            this.pbPlatno.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pbPlatno.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pbPlatno.Location = new System.Drawing.Point(141, 126);
            this.pbPlatno.Name = "pbPlatno";
            this.pbPlatno.Size = new System.Drawing.Size(500, 300);
            this.pbPlatno.TabIndex = 0;
            this.pbPlatno.TabStop = false;
            this.pbPlatno.Paint += new System.Windows.Forms.PaintEventHandler(this.pbPlatno_Paint);
            this.pbPlatno.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbPlatno_MouseDown);
            this.pbPlatno.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbPlatno_MouseMove);
            this.pbPlatno.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbPlatno_MouseUp);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblSouradniceMysi});
            this.statusStrip1.Location = new System.Drawing.Point(0, 453);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(692, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblSouradniceMysi
            // 
            this.lblSouradniceMysi.Name = "lblSouradniceMysi";
            this.lblSouradniceMysi.Size = new System.Drawing.Size(118, 17);
            this.lblSouradniceMysi.Text = "toolStripStatusLabel1";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(692, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novýToolStripMenuItem,
            this.otevřítToolStripMenuItem,
            this.uložitToolStripMenuItem,
            this.konecToolStripMenuItem});
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(57, 20);
            this.toolStripMenuItem2.Text = "Soubor";
            // 
            // novýToolStripMenuItem
            // 
            this.novýToolStripMenuItem.Name = "novýToolStripMenuItem";
            this.novýToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.novýToolStripMenuItem.Text = "Nový";
            this.novýToolStripMenuItem.Click += new System.EventHandler(this.novýToolStripMenuItem_Click);
            // 
            // otevřítToolStripMenuItem
            // 
            this.otevřítToolStripMenuItem.Name = "otevřítToolStripMenuItem";
            this.otevřítToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.otevřítToolStripMenuItem.Text = "Otevřít";
            this.otevřítToolStripMenuItem.Click += new System.EventHandler(this.otevřítToolStripMenuItem_Click);
            // 
            // uložitToolStripMenuItem
            // 
            this.uložitToolStripMenuItem.Name = "uložitToolStripMenuItem";
            this.uložitToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.uložitToolStripMenuItem.Text = "Uložit";
            this.uložitToolStripMenuItem.Click += new System.EventHandler(this.uložitToolStripMenuItem_Click);
            // 
            // konecToolStripMenuItem
            // 
            this.konecToolStripMenuItem.Name = "konecToolStripMenuItem";
            this.konecToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.konecToolStripMenuItem.Text = "Konec";
            this.konecToolStripMenuItem.Click += new System.EventHandler(this.konecToolStripMenuItem_Click);
            // 
            // btClear
            // 
            this.btClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btClear.Location = new System.Drawing.Point(12, 335);
            this.btClear.Name = "btClear";
            this.btClear.Size = new System.Drawing.Size(107, 91);
            this.btClear.TabIndex = 4;
            this.btClear.Text = "Vyčistit";
            this.btClear.UseVisualStyleBackColor = true;
            this.btClear.Click += new System.EventHandler(this.btClear_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pbBlack);
            this.panel1.Controls.Add(this.btMore);
            this.panel1.Controls.Add(this.pbWhite);
            this.panel1.Controls.Add(this.pbBlue);
            this.panel1.Controls.Add(this.pbYellow);
            this.panel1.Controls.Add(this.pbRed);
            this.panel1.Controls.Add(this.pbAktualniBarva);
            this.panel1.Controls.Add(this.pbBarvaPozadí);
            this.panel1.Location = new System.Drawing.Point(12, 27);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(107, 302);
            this.panel1.TabIndex = 5;
            // 
            // pbBlack
            // 
            this.pbBlack.BackColor = System.Drawing.Color.Black;
            this.pbBlack.Location = new System.Drawing.Point(12, 204);
            this.pbBlack.Name = "pbBlack";
            this.pbBlack.Size = new System.Drawing.Size(32, 29);
            this.pbBlack.TabIndex = 7;
            this.pbBlack.TabStop = false;
            this.pbBlack.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbBlack_MouseDown);
            // 
            // btMore
            // 
            this.btMore.Location = new System.Drawing.Point(12, 239);
            this.btMore.Name = "btMore";
            this.btMore.Size = new System.Drawing.Size(32, 32);
            this.btMore.TabIndex = 6;
            this.btMore.Text = "...";
            this.btMore.UseVisualStyleBackColor = true;
            // 
            // pbWhite
            // 
            this.pbWhite.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pbWhite.Location = new System.Drawing.Point(12, 169);
            this.pbWhite.Name = "pbWhite";
            this.pbWhite.Size = new System.Drawing.Size(32, 29);
            this.pbWhite.TabIndex = 5;
            this.pbWhite.TabStop = false;
            this.pbWhite.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbWhite_MouseDown);
            // 
            // pbBlue
            // 
            this.pbBlue.BackColor = System.Drawing.Color.Blue;
            this.pbBlue.Location = new System.Drawing.Point(12, 134);
            this.pbBlue.Name = "pbBlue";
            this.pbBlue.Size = new System.Drawing.Size(32, 29);
            this.pbBlue.TabIndex = 4;
            this.pbBlue.TabStop = false;
            this.pbBlue.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbBlue_MouseDown);
            // 
            // pbYellow
            // 
            this.pbYellow.BackColor = System.Drawing.Color.Yellow;
            this.pbYellow.Location = new System.Drawing.Point(12, 99);
            this.pbYellow.Name = "pbYellow";
            this.pbYellow.Size = new System.Drawing.Size(32, 29);
            this.pbYellow.TabIndex = 3;
            this.pbYellow.TabStop = false;
            this.pbYellow.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbYellow_MouseDown);
            // 
            // pbRed
            // 
            this.pbRed.BackColor = System.Drawing.Color.Red;
            this.pbRed.Location = new System.Drawing.Point(12, 64);
            this.pbRed.Name = "pbRed";
            this.pbRed.Size = new System.Drawing.Size(32, 29);
            this.pbRed.TabIndex = 2;
            this.pbRed.TabStop = false;
            this.pbRed.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbRed_MouseDown);
            // 
            // pbAktualniBarva
            // 
            this.pbAktualniBarva.BackColor = System.Drawing.Color.Black;
            this.pbAktualniBarva.Location = new System.Drawing.Point(30, 29);
            this.pbAktualniBarva.Name = "pbAktualniBarva";
            this.pbAktualniBarva.Size = new System.Drawing.Size(32, 29);
            this.pbAktualniBarva.TabIndex = 1;
            this.pbAktualniBarva.TabStop = false;
            // 
            // pbBarvaPozadí
            // 
            this.pbBarvaPozadí.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pbBarvaPozadí.Location = new System.Drawing.Point(12, 13);
            this.pbBarvaPozadí.Name = "pbBarvaPozadí";
            this.pbBarvaPozadí.Size = new System.Drawing.Size(32, 29);
            this.pbBarvaPozadí.TabIndex = 0;
            this.pbBarvaPozadí.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbTloustka);
            this.groupBox1.Controls.Add(this.txtBoxTloustka);
            this.groupBox1.Location = new System.Drawing.Point(140, 34);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(501, 85);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tloušťka čáry";
            // 
            // tbTloustka
            // 
            this.tbTloustka.Location = new System.Drawing.Point(16, 22);
            this.tbTloustka.Name = "tbTloustka";
            this.tbTloustka.Size = new System.Drawing.Size(253, 45);
            this.tbTloustka.TabIndex = 1;
            this.tbTloustka.Scroll += new System.EventHandler(this.tbTloustka_Scroll);
            // 
            // txtBoxTloustka
            // 
            this.txtBoxTloustka.Location = new System.Drawing.Point(288, 22);
            this.txtBoxTloustka.Name = "txtBoxTloustka";
            this.txtBoxTloustka.Size = new System.Drawing.Size(183, 20);
            this.txtBoxTloustka.TabIndex = 0;
            this.txtBoxTloustka.Text = "1";
            // 
            // formMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 475);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btClear);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.pbPlatno);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "formMain";
            this.Text = "miniGedit";
            this.Load += new System.EventHandler(this.formMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbPlatno)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbBlack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbWhite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBlue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbYellow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAktualniBarva)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBarvaPozadí)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbTloustka)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbPlatno;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblSouradniceMysi;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem novýToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem otevřítToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem uložitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem konecToolStripMenuItem;
        private System.Windows.Forms.Button btClear;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pbAktualniBarva;
        private System.Windows.Forms.PictureBox pbBarvaPozadí;
        private System.Windows.Forms.Button btMore;
        private System.Windows.Forms.PictureBox pbWhite;
        private System.Windows.Forms.PictureBox pbBlue;
        private System.Windows.Forms.PictureBox pbYellow;
        private System.Windows.Forms.PictureBox pbRed;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtBoxTloustka;
        private System.Windows.Forms.PictureBox pbBlack;
        private System.Windows.Forms.TrackBar tbTloustka;
    }
}

