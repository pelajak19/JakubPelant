using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grafeditor
{
    public partial class formMain : Form
    {
        int a;
        //objekt pro kreslení
        Graphics mobjGrafika;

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
            mobjGrafika = pbPlatno.CreateGraphics();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Pen lobjPero;

            lobjPero = new Pen(Color.FromArgb(255, 0, 0),5);
            
            mobjGrafika.DrawLine(lobjPero, 0, 0, 100, 100);

            mobjGrafika.DrawEllipse(lobjPero, 100, 100, 50, 50);

            mobjGrafika.FillEllipse(Brushes.Cornsilk, 200, 100, 50, 100);
        }

        //------------------------------------
        //pohyb myši nad plátnem
        //------------------------------------
        private void pbPlatno_MouseMove(object sender, MouseEventArgs e)
        {
            lblSouradniceMysi.Text="x: " + e.X + ",y: " + e.Y;
        }
    }
}
