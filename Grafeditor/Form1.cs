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
        /// <summary>
        /// Aktuální bod myši při kreslení
        /// </summary>
        Point mintMouseCoords;

        /// <summary>
        /// Aktuální bod při pohybu myši
        /// </summary>
        Point currentMouseCoords;

        /// <summary>
        /// Objekt pro kreslení na bitmapu (plátno)
        /// </summary>
        Graphics mobjGrafika;

        /// <summary>
        /// Bitmapa (plátno kreslení)
        /// </summary>
        Bitmap mobjBitmapa;

        /// <summary>
        /// Indikuje zda uživatel kreslí
        /// </summary>
        bool kreslim = false;

        /// <summary>
        /// Pero pro hlavní kreslení (výplň čáry)
        /// </summary>
        Pen aktualniPero = new Pen(Color.Black, 2);

        /// <summary>
        /// Pero pro obrys čáry
        /// </summary>
        Pen peroObrys = new Pen(Color.White, 4);

        /// <summary>
        /// Barva hlavního kreslení
        /// </summary>
        Color hlavniBarva = Color.Black;

        /// <summary>
        /// Barva sekundární (pravé tlačítko)
        /// </summary>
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
            mobjBitmapa = new Bitmap(pbPlatno.Width, pbPlatno.Height);
            mobjGrafika = Graphics.FromImage(mobjBitmapa);
            pbPlatno.Image = mobjBitmapa;

            //nastavení výchozích barev a tloušťky čáry
            pbAktualniBarva.BackColor = hlavniBarva;
            pbBarvaPozadí.BackColor = vedlejsiBarva;
            tbTloustka.Minimum = 1;
            tbTloustka.Maximum = 20;
            tbTloustka.Value = 2;
            txtBoxTloustka.Text = tbTloustka.Value.ToString();

        }

        //------------------------------------
        //pohyb myši nad plátnem
        //------------------------------------
        private void pbPlatno_MouseMove(object sender, MouseEventArgs e)
        {
            lblSouradniceMysi.Text = "x: " + e.X + ",y: " + e.Y;
            if (kreslim)
            {
                currentMouseCoords.X = e.X;
                currentMouseCoords.Y = e.Y;
                pbPlatno.Invalidate();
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

            //kreslení levým tlačítkem, nastavení barev pro kreslení a obrys
            if (e.Button == MouseButtons.Left)
            {
                aktualniPero.Color = hlavniBarva;
                peroObrys.Color = vedlejsiBarva;
            }

            //kreslení pravým tlačítkem, nastavení barev pro kreslení a obrys
            if (e.Button == MouseButtons.Right)
            {
                aktualniPero.Color = vedlejsiBarva;
                peroObrys.Color = hlavniBarva;
            }

        }

        //po zvednutí prstu z myši, vykreselní čáry
        private void pbPlatno_MouseUp(object sender, MouseEventArgs e)
        {
            kreslim = false;
            
            //obrysová čára
            mobjGrafika.DrawLine(peroObrys, mintMouseCoords.X, mintMouseCoords.Y, e.X, e.Y);

            //vnitrni čára
            mobjGrafika.DrawLine(aktualniPero, mintMouseCoords.X, mintMouseCoords.Y, e.X, e.Y);
            pbPlatno.Invalidate();

        }

        //kreslení neviditelné čáry při pohybu myši
        private void pbPlatno_Paint(object sender, PaintEventArgs e)
        {
            if (kreslim)
            {
                e.Graphics.DrawLine(peroObrys, mintMouseCoords.X, mintMouseCoords.Y, currentMouseCoords.X, currentMouseCoords.Y);   
                e.Graphics.DrawLine(aktualniPero, mintMouseCoords.X, mintMouseCoords.Y, currentMouseCoords.X, currentMouseCoords.Y);
            }

        }

        //------------------------------------------
        //tlačítko vymazat
        //------------------------------------------
        private void btClear_Click(object sender, EventArgs e)
        {
            mobjGrafika.Clear(Color.White);
            pbPlatno.Invalidate();

        }

        //------------------------------------------
        //menu - Nový
        //------------------------------------------
        private void novýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //vycistit grafiku
            mobjGrafika.Clear(Color.White);

            //vycistit bitmapu
            pbPlatno.Invalidate();
 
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
            mobjBitmapa.Save(lstrFileName, ImageFormat.Png);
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
            mobjGrafika = Graphics.FromImage(mobjBitmapa);
            pbPlatno.Image = mobjBitmapa;
            pbPlatno.Invalidate();

        }
        //------------------------------------------
        //menu - zavřít program
        //------------------------------------------
        private void konecToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //------------------------------------------
        //změny barev
        //------------------------------------------

        //červená barva
        private void pbRed_MouseDown(object sender, MouseEventArgs e)
        {
            
            if (e.Button == MouseButtons.Left)
            {
                hlavniBarva = Color.Red;
                pbAktualniBarva.BackColor = Color.Red;
            }

            else if (e.Button == MouseButtons.Right)
            {
                vedlejsiBarva = Color.Red;
                pbBarvaPozadí.BackColor = Color.Red;
            }
        }
        //žlutá barva
        private void pbYellow_MouseDown(object sender, MouseEventArgs e)
        {
            
            if (e.Button == MouseButtons.Left)
            {
                hlavniBarva = Color.Yellow;
                pbAktualniBarva.BackColor = Color.Yellow;
            }

            else if (e.Button == MouseButtons.Right)
            {
                vedlejsiBarva = Color.Yellow;
                pbBarvaPozadí.BackColor = Color.Yellow;
            }
        }

        //modrá barva
        private void pbBlue_MouseDown(object sender, MouseEventArgs e)
        {
            
            if (e.Button == MouseButtons.Left)
            {
                hlavniBarva = Color.Blue;
                pbAktualniBarva.BackColor = Color.Blue;
            }

            else if (e.Button == MouseButtons.Right)
            {
                vedlejsiBarva = Color.Blue;
                pbBarvaPozadí.BackColor = Color.Blue;
            }
        }

        //bílá barva
        private void pbWhite_MouseDown(object sender, MouseEventArgs e)
        {
            
            if (e.Button == MouseButtons.Left)
            {
                hlavniBarva = Color.White;
                pbAktualniBarva.BackColor = Color.White;
            }

            else if (e.Button == MouseButtons.Right)
            {
                vedlejsiBarva = Color.White;
                pbBarvaPozadí.BackColor = Color.White;
            }
        }

        //černá barva
        private void pbBlack_MouseDown(object sender, MouseEventArgs e)
        {
            
            if (e.Button == MouseButtons.Left)
            {
                hlavniBarva = Color.Black;
                pbAktualniBarva.BackColor = Color.Black;
            }

            else if (e.Button == MouseButtons.Right)
            {
                vedlejsiBarva = Color.Black;
                pbBarvaPozadí.BackColor = Color.Black;
            }
        }

        //------------------------------------------
        //nastavení tloušťky čáry
        //------------------------------------------
        private void tbTloustka_Scroll(object sender, EventArgs e)
        {
            aktualniPero.Width = tbTloustka.Value;
            peroObrys.Width = tbTloustka.Value + 2;
            txtBoxTloustka.Text = tbTloustka.Value.ToString();
        }
    }
}
