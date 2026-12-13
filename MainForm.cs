using System;
using System.Drawing;
using System.Windows.Forms;
using BahceIsleriOtomasyon.Controls;
using BahceIsleriOtomasyon.Helpers;

namespace BahceIsleriOtomasyon
{
    public class MainForm : Form
    {
        private TabControl tabControl;

        public MainForm()
        {
            InitializeMainForm();
        }

        private void InitializeMainForm()
        {
            Text = "Bahçe İşleri Veritabanı Yönetim ve Sipariş Otomasyonu";
            Size = new Size(1280, 760);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);
            BackColor = UiHelper.LightBg;

            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = UiHelper.DarkGreen,
                Padding = new Padding(16, 10, 16, 10)
            };

            var lblBaslik = new Label
            {
                Text = "BAHÇE İŞLERİ YÖNETİM VE SİPARİŞ OTOMASYONU",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 13)
            };
            headerPanel.Controls.Add(lblBaslik);

            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                Padding = new Point(12, 6)
            };

            SekmeEkle("Dashboard (Özet)", new DashboardControl());
            SekmeEkle("Yeni Sipariş", new YeniSiparisControl());
            SekmeEkle("Ürünler & Stok", new UrunControl());
            SekmeEkle("Müşteriler", new MusteriControl());
            SekmeEkle("Çalışanlar", new CalisanControl());
            SekmeEkle("Nakliyeciler", new NakliyeciControl());
            SekmeEkle("Kategoriler", new KategoriControl());
            SekmeEkle("Satıcılar", new SaticiControl());
            SekmeEkle("Siparişler & Detaylar", new SiparisYonetimControl());

            tabControl.SelectedIndexChanged += (s, e) =>
            {
                var aktif = tabControl.SelectedTab?.Controls[0];
                if (aktif is DashboardControl dash) dash.VerileriYukle();
                else if (aktif is YeniSiparisControl ys) ys.VerileriYukle();
                else if (aktif is UrunControl u) u.VerileriYukle();
                else if (aktif is MusteriControl m) m.VerileriYukle();
                else if (aktif is CalisanControl c) c.VerileriYukle();
                else if (aktif is NakliyeciControl n) n.VerileriYukle();
                else if (aktif is KategoriControl k) k.VerileriYukle();
                else if (aktif is SaticiControl sat) sat.VerileriYukle();
                else if (aktif is SiparisYonetimControl sy) sy.VerileriYukle();
            };

            Controls.Add(tabControl);
            Controls.Add(headerPanel);
        }

        private void SekmeEkle(string baslik, Control icerik)
        {
            var page = new TabPage(baslik) { BackColor = UiHelper.LightBg };
            icerik.Dock = DockStyle.Fill;
            page.Controls.Add(icerik);
            tabControl.TabPages.Add(page);
        }
    }
}
