using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grafeditor
{
    public partial class formMain : Form
    {
        Point mintMouseCoords;
        Point currentMouseCoords;

        int a;
        //objekt pro kreslení
        Graphics mobjGrafika;
        Bitmap mobjBitmapa;
        bool kreslim = false;
        Pen aktualniPero = new Pen(Color.Black, 2);
        Color hlavniBarva = Color.Black;
        Color vedlejsiBarva = Color.White;

        //------------------------------------
        //kostruktor
        //------------------------------------

        public formMain()
        {
            InitializeComponent();
        }

        //------------------------------------
        //základní nastavení při nahrání formu
        //------------------------------------

        private void formMain_Load(object sender, EventArgs e)
        {
            //vytvoreni grafiky na picturebox

            mobjBitmapa = new Bitmap(500, 300);
            mobjGrafika = Graphics.FromImage(mobjBitmapa);
            pbPlatno.Image = mobjBitmapa;
            pbAktualniBarva.BackColor = hlavniBarva;
            pbBarvaPozadí.BackColor = vedlejsiBarva;

        }
               
        
        //------------------------------------
        //pohyb myši nad plátnem
        //------------------------------------
        private void pbPlatno_MouseMove(object sender, MouseEventArgs e)
        {
            lblSouradniceMysi.Text="x: " + e.X + ",y: " + e.Y;
            if (kreslim)
            {
                currentMouseCoords.X = e.X;
                currentMouseCoords.Y = e.Y;
                pbPlatno.Refresh();
            }
        }

        //-----------------------------------------------
        // stisk tlacitka myši nad plátnem
        //-----------------------------------------------
        private void pbPlatno_MouseDown(object sender, MouseEventArgs e)
        {
            
                kreslim = true;

                mintMouseCoords.X = e.X;
                mintMouseCoords.Y = e.Y;
                currentMouseCoords.X = e.X;
                currentMouseCoords.Y = e.Y;

                if (e.Button == MouseButtons.Left)
                    aktualniPero.Color = hlavniBarva;

                if (e.Button == MouseButtons.Right)
                    aktualniPero.Color = vedlejsiBarva;


            
        }
       
        //po zvednutí prstu z myši, vykreselní čáry
        private void pbPlatno_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                kreslim = false;
                mobjGrafika.DrawLine(aktualniPero, mintMouseCoords.X, mintMouseCoords.Y, e.X, e.Y);
                pbPlatno.Refresh();

            }
        }
        //kreslení neviditelné čáry při pohybu myši

        private void pbPlatno_Paint(object sender, PaintEventArgs e)
        {
            if (kreslim)
            {
                e.Graphics.DrawLine(aktualniPero, mintMouseCoords.X, mintMouseCoords.Y, currentMouseCoords.X, currentMouseCoords.Y);
            }

        }
        private void btClear_Click(object sender, EventArgs e)
        {
            mobjGrafika.Clear(Color.White);
            pbPlatno.Refresh();

        }
        //------------------------------------------
        //menu - Nový
        //------------------------------------------
        private void novýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //vycistit grafiku
            mobjGrafika.Clear(Color.White);

            //vycistit bitmapu
            pbPlatno.Refresh();

            //bitmapa na screen
            mobjGrafika.DrawImage(mobjBitmapa, 0, 0);
        }

       

        //------------------------------------------
        //menu - uložit soubor
        //------------------------------------------
        private void uložitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string lstrFileName;
            //otevřít dialog
            saveFileDialog1.ShowDialog(this);
            lstrFileName = saveFileDialog1.FileName + ".png";

            //uloit obrázek
            mobjBitmapa.Save(lstrFileName,ImageFormat.Png);
        }
        
        //------------------------------------------
        //menu - otevřít soubor
        //------------------------------------------
        private void otevřítToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string lstrFileName;

            //otevřít dialog
            openFileDialog1.ShowDialog();
            lstrFileName = openFileDialog1.FileName;

            //otevřít z disku
            mobjBitmapa = new Bitmap(lstrFileName);


            //bitmapa na screen
            //mobjGrafika.DrawImage(mobjBitmapa, 0, 0);
            pbPlatno.Image = mobjBitmapa;
        }

        private void konecToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //------------------------------------------
        //změny barev
        //------------------------------------------

        private void pbRed_Click(object sender, EventArgs e)
        {
            //červená barva
            if (Control.MouseButtons == MouseButtons.Left)
                pbAktualniBarva.BackColor = Color.Red;

            else if (Control.MouseButtons == MouseButtons.Right)
                pbBarvaPozadí.BackColor = Color.Red; 
            
        }

        private void pbYellow_Click(object sender, EventArgs e)
        {
            //žlutá barva
            if (Control.MouseButtons == MouseButtons.Left)
                pbAktualniBarva.BackColor = Color.Yellow;

            else if (Control.MouseButtons == MouseButtons.Right)
                pbBarvaPozadí.BackColor = Color.Yellow;
        }

        private void pbBlue_Click(object sender, EventArgs e)
        {
            //modrá barva
            if (Control.MouseButtons == MouseButtons.Left)
                pbAktualniBarva.BackColor = Color.Blue;

            else if (Control.MouseButtons == MouseButtons.Right)
                pbBarvaPozadí.BackColor = Color.Blue;
        }

        private void pbWhite_Click(object sender, EventArgs e)
        {
            //bílá barva
            if (Control.MouseButtons == MouseButtons.Left)
                pbAktualniBarva.BackColor = Color.White;

            else if (Control.MouseButtons == MouseButtons.Right)
                pbBarvaPozadí.BackColor = Color.White;
        }

        private void pbBlack_Click(object sender, EventArgs e)
        {
            //černá barva
            if (Control.MouseButtons == MouseButtons.Left)
                pbAktualniBarva.BackColor = Color.Black;

            else if (Control.MouseButtons == MouseButtons.Right)
                pbBarvaPozadí.BackColor = Color.Black;
        }

        private void btMore_Click(object sender, EventArgs e)
        {

        }
        //------------------------------------------
        //změny barvy aktuální hlavní barvy a barvy pozadí
        //------------------------------------------
        private void pbAktualniBarva_BackColorChanged(object sender, EventArgs e)
        {
            //aktuální hlavní barva
            hlavniBarva = pbAktualniBarva.BackColor;
        }

        private void pbBarvaPozadí_BackColorChanged(object sender, EventArgs e)
        {
            //aktuální vedlejší barva
            vedlejsiBarva = pbBarvaPozadí.BackColor;
        }
    }
}
