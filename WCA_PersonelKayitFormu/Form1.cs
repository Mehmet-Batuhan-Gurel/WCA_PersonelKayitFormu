namespace WCA_PersonelKayitFormu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbUnvan.SelectedIndex = 0;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            Personel p = new Personel();
            p.TcKimlikNo = txtTCKimlikNo.Text;
            p.Ad = txtAd.Text;
            p.Soyad = txtSoyad.Text;
            p.Email = txtEmail.Text;
            p.Telefon = txtTelefon.Text;
            p.DogumTarihi = dateTimePicker1.Value;
            p.Unvan = UnvanParse(cmbUnvan.SelectedItem.ToString());

            listBox1.Items.Add(p);
        }
    public Unvan UnvanParse(string value)
        {
            switch (value)
            {
                case "Eğitmen":
                    return Unvan.Egitmen;
                case "Satış Temsilcisi":
                    return Unvan.SatisTemsilcisi;
                case "Developer":
                    return Unvan.Developer;
                case "Takım Lideri":
                    return Unvan.TakimLideri;
                   
                case "Direktör":
                    return Unvan.Direktor;

                case "Genel Müdür":
                    return Unvan.GenelMudur;
                case "Lütfen Ünvan Seçiniz":
                    throw new Exception("Ünvan seçimi yapmadınız");
                default:
                    return Unvan.Diger;
            }
        }

    }

}
