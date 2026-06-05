using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
    
namespace otopark_çalışma
{
    public partial class Form1 : Form
    {
        int toplamKapasite = 50;
        int doluYer = 0;
        int girenSayisi = 0;
        int cikanSayisi = 0;
        int toplamKazanc = 0;

        int otomobilSayisi = 0;
        int motosikletSayisi = 0;
        int kamyonSayisi = 0;
        int otobusSayisi = 0;

        Dictionary<string, string> iceridekiAraclar = new Dictionary<string, string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (cmbAracTuru.Items.Count == 0)
            {
                cmbAracTuru.Items.Add("OTOMOBİL");
                cmbAracTuru.Items.Add("MOTOSİKLET");
                cmbAracTuru.Items.Add("KAMYON");
                cmbAracTuru.Items.Add("OTOBÜS");
            }

            EkraniGuncelle();
        }

        
        private void EkraniGuncelle()
        {
            lblDoluYer.Text = "Dolu Yer: " + doluYer;
            lblBosYer.Text = "Boş Yer: " + (toplamKapasite - doluYer);

            lblOtomobil.Text = "Otomobil sayısı: " + otomobilSayisi;
            lblMotosiklet.Text = "Motosiklet sayısı: " + motosikletSayisi;
            lblKamyon.Text = "Kamyon sayısı: " + kamyonSayisi;
            lblOtobus.Text = "Otobüs sayısı: " + otobusSayisi;

            lblGirenSayisi.Text = "Giren Araç Sayısı: " + girenSayisi;
            lblCikanSayisi.Text = "Çıkan Araç Sayısı: " + cikanSayisi;
            lblToplamKazanc.Text = "Toplam Kazanç: " + toplamKazanc + " TL";
        }

        private void btnGiris_Click_1(object sender, EventArgs e)
        {
            string plaka = txtPlaka.Text.ToUpper().Trim();
            string aracTuru = cmbAracTuru.Text;

            if (string.IsNullOrEmpty(plaka) || string.IsNullOrEmpty(aracTuru))
            {
                MessageBox.Show("Lütfen plaka ve araç türü giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (doluYer >= toplamKapasite)
            {
                MessageBox.Show("Otopark tamamen dolu!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (iceridekiAraclar.ContainsKey(plaka))
            {
                MessageBox.Show("Bu plakalı araç zaten içeride!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            iceridekiAraclar.Add(plaka, aracTuru);
            doluYer++;
            girenSayisi++;

            switch (aracTuru)
            {
                case "OTOMOBİL": otomobilSayisi++; break;
                case "MOTOSİKLET": motosikletSayisi++; break;
                case "KAMYON": kamyonSayisi++; break;
                case "OTOBÜS": otobusSayisi++; break;
            }

            EkraniGuncelle();
            txtPlaka.Clear();
            MessageBox.Show("Araç girişi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string plaka = txtPlaka.Text.ToUpper().Trim();

            if (string.IsNullOrEmpty(plaka))
            {
                MessageBox.Show("Çıkış yapmak için plaka girmelisiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!iceridekiAraclar.ContainsKey(plaka))
            {
                MessageBox.Show("Bu plakaya ait araç otoparkta bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string aracTuru = iceridekiAraclar[plaka];
            iceridekiAraclar.Remove(plaka);
            doluYer--;
            cikanSayisi++;

            int ucret = 0;
            switch (aracTuru)
            {
                case "OTOMOBİL":
                    ucret = 50;
                    otomobilSayisi--;
                    break;
                case "MOTOSİKLET":
                    ucret = 25;
                    motosikletSayisi--;
                    break;
                case "KAMYON":
                    ucret = 100;
                    kamyonSayisi--;
                    break;
                case "OTOBÜS":
                    ucret = 150;
                    otobusSayisi--;
                    break;
            }

            toplamKazanc += ucret;

            EkraniGuncelle();
            txtPlaka.Clear();
            MessageBox.Show($"Çıkış başarılı.\nAraç Türü: {aracTuru}\nTahsil Edilen Ücret: {ucret} TL", "Çıkış İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        

    }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Tüm veriler sıfırlanacak. Emin misiniz?", "Sıfırlama", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                doluYer = 0;
                girenSayisi = 0;
                cikanSayisi = 0;
                toplamKazanc = 0;
                otomobilSayisi = 0;
                motosikletSayisi = 0;
                kamyonSayisi = 0;
                otobusSayisi = 0;

                iceridekiAraclar.Clear();
                txtPlaka.Clear();
                EkraniGuncelle();
            }

        }
    }
}
