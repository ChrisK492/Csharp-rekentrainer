using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Media;
using System.Text;
using System.Windows.Forms;


namespace C__Rekentrainer
{
    public partial class Form3 : Form
    {

        string naam;
        string maxsom;
        string aantalgoed;
        public Form3(string naam, string maxsom, string aantalgoed)
        {
            InitializeComponent();
            this.naam = naam;
            this.maxsom = maxsom;
            this.aantalgoed = aantalgoed;
        }

        private void Form3_Load(object sender, EventArgs e)
        {

            label1.Text = "Je hebt " + aantalgoed + maxsom + " goed";

            // in maxsom staat letterlijk " / 7" <-- bijvoorbeeld
            // de slash werkt niet om mee te rekenen dus pak ik de laatste character + int ervan maken

            int Laatstevanmaxsom = int.Parse(maxsom[maxsom.Length - 1].ToString()); 

            //parse om strings naar int om te zetten
            // als aantalgoed groter is dan 60% van maximaal, dan geslaagd
            if (int.Parse(aantalgoed) > Laatstevanmaxsom * 0.6)
            {
                label2.Text = "goedzo " + naam + " dat is een voldoende!";
                SoundPlayer player = new SoundPlayer(Properties.Resources.gewonnen);
                player.Play();
            }
            //anders helaas
            else
            {
                label2.Text = "helaas " + naam + " dat is een onvoldoende!";
                SoundPlayer player = new SoundPlayer(Properties.Resources.verloren);
                player.Play();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}

