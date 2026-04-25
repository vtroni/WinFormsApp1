namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (CountryBox.Text == "")
            {
                MessageBox.Show("Please enter a country name.");
            }
            else if (AthletesBox.Text == "")
            {
                MessageBox.Show("Please enter the number of athletes.");
            }
            else if (MedalsBox.Text == "")
            {
                MessageBox.Show("Please enter the number of medals.");
            }
            else if (RankBox.Text == "")
            {
                MessageBox.Show("Please enter the rank.");
            }
            else if (GoldMedalsBox.Text == "")
            {
                MessageBox.Show("Please enter the number of gold medals.");
            }
            else
            {
                Country country = new Country(CountryBox.Text, int.Parse(AthletesBox.Text), int.Parse(MedalsBox.Text), int.Parse(RankBox.Text), int.Parse(GoldMedalsBox.Text));
                ResultBox.Text += country.GetInfo() + Environment.NewLine;
            }
        }
    }
}
