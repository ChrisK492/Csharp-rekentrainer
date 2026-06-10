namespace C__Rekentrainer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Niveaukeuze.Items.Add("basis school");
            Niveaukeuze.Items.Add("middelbare school");
            Niveaukeuze.Items.Add("MBO");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string naam = Naamtext.Text.ToString();
            string niveau = Niveaukeuze.SelectedItem.ToString();
            string aantalsommen = aantalsommenText.Text.ToString();

            Form2 form2 = new Form2(naam, niveau, aantalsommen);
            form2.ShowDialog();
        }
    }
}
