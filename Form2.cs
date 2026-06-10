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
    public partial class Form2 : Form
    {

        string naam;
        string niveau;
        string aantalsommen;
        int huidigsomcount = 0;
        int somantwoord = 0;
        int aantalgoed = 0;


        Random random = new Random();



        public Form2(string naam, string niveau, string aantalsommen)
        {
            InitializeComponent();
            this.naam = naam;
            this.niveau = niveau;
            this.aantalsommen = aantalsommen;
        }



        private void Form2_Load(object sender, EventArgs e)
        {
            maxsom.Text = " / " + aantalsommen.ToString();
            huidigsom.Text = huidigsomcount.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            button1.Text = "som overslaan";

            // code voor sommen maken


            string[] tekens = { "+", "-", "/", "x" };
            string randomteken = tekens[random.Next(tekens.Length)];

            int getalA = 0;
            int getalB = 0;

            int getaldelen1 = 0;
            int getaldelen3 = 0;



            if (niveau == "basis school")
            {

                getalA = random.Next(1, 11);
                getalB = random.Next(1, 11);

            }

            else if (niveau == "middelbare school")
            {
                getalA = random.Next(1, 31);
                getalB = random.Next(1, 31);

            }

            else if (niveau == "MBO")

            {
                getalA = random.Next(1, 51);
                getalB = random.Next(1, 51);
            }


            if (randomteken == "/")
            //als het een deelsom is, gebruik deze getallen om uitkomst rond getal te maken
            {
                getaldelen1 = random.Next(1, 11);
                int getaldelen2 = random.Next(1, 11);
                getaldelen3 = getaldelen1 * getaldelen2;

                Atext.Text = getaldelen3.ToString(); // getal onder 10
                Btekst.Text = getaldelen1.ToString(); // random getal x random getal
                // komt samen uit op heel deelgetal
            }

            // anders, gebruik gewoon getalA en getalB
            else
            {

                Atext.Text = getalA.ToString();
                Btekst.Text = getalB.ToString();
            }
            tekentekst.Text = randomteken;


            //code voor uitrekenen sommen op beeld


            if (randomteken == "/")
            {
                somantwoord = getaldelen3 / getaldelen1;
            }
            else if (randomteken == "x")
            {
                somantwoord = getalA * getalB;
            }
            else if (randomteken == "+")
            {
                somantwoord = getalA + getalB;
            }
            else if (randomteken == "-")
            {
                somantwoord = getalA - getalB;
            }
            ;

        
            //code voor optelling links boven

            huidigsomcount++;
            huidigsom.Text = huidigsomcount.ToString();

            int max = int.Parse(aantalsommen); // aantal sommen over zetten naar int genaamd max

            if (huidigsomcount > max)
            {
                Form3 form3 = new Form3(naam, maxsom.Text.ToString(), aantalgoed.ToString());
                form3.ShowDialog();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //wanneer het ingetypte goed is, nadat op controleren is gedrukt:
            if (textBox1.Text == somantwoord.ToString())
            {
                SoundPlayer player = new SoundPlayer(Properties.Resources.goed);
                player.Play();
                aantalgoed++;
                button1.PerformClick(); // ga automaisch verder naar volgende som 
                textBox1.Text = "";
            }
            // als niet goed
            else
            {
                SoundPlayer player = new SoundPlayer(Properties.Resources.fout);
                player.Play();
            }
        }
    }
}
