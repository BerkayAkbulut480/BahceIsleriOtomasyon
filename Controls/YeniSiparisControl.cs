using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BahceIsleriOtomasyon.Data;
using BahceIsleriOtomasyon.Helpers;
using Microsoft.Data.SqlClient;

namespace BahceIsleriOtomasyon.Controls
{
    public class YeniSiparisControl : UserControl
    {
        private ComboBox cmbMusteri, cmbCalisan, cmbNakliyeci, cmbUrun;
        private TextBox txtTeslimatAdresi;
        private NumericUpDown numAdet, numIndirim;
        private DataGridView dgvSepet;
        private Label lblGenelToplam;
        private DataTable _dtSepet;
        private DataTable _dtUrunler;

        public YeniSiparisControl()
        {
            SepetTablosunuHazirla();
            InitializeLayout();
            VerileriYukle();
        }

        private void SepetTablosunuHazirla()
        {
            _dtSepet = new DataTable();
            _dtSepet.Columns.Add("UrunID", typeof(int));
            _dtSepet.Columns.Add("Ürün Adı", typeof(string));
            _dtSepet.Columns.Add("Birim Fiyat", typeof(decimal));
            _dtSepet.Columns.Add("Adet", typeof(int));
            _dtSepet.Columns.Add("İndirim (%)", typeof(decimal));
            _dtSepet.Columns.Add("Ara Toplam", typeof(decimal));
        }

        private void InitializeLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = UiHelper.LightBg;
            Padding = new Padding(12);

            var siparisPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 115,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            cmbMusteri = ComboAlanEkle(siparisPanel, "Müşteri *:", 16, 16, 250);
            cmbMusteri.SelectedIndexChanged += CmbMusteri_SelectedIndexChanged;

            cmbCalisan = ComboAlanEkle(siparisPanel, "Sorumlu Çalışan *:", 400, 16, 240);
            cmbNakliyeci = ComboAlanEkle(siparisPanel, "Nakliyeci *:", 780, 16, 240);

            var lblAdres = new Label { Text = "Teslimat Adresi:", Location = new Point(16, 64), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            txtTeslimatAdresi = new TextBox { Location = new Point(140, 60), Width = 620, Font = new Font("Segoe UI", 9.5f) };
            siparisPanel.Controls.Add(lblAdres);
            siparisPanel.Controls.Add(txtTeslimatAdresi);

            var urunPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 86,
                BackColor = Color.FromArgb(236, 244, 236),
                Padding = new Padding(12)
            };

            var lblUrun = new Label { Text = "Ürün Seç:", Location = new Point(16, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            cmbUrun = new ComboBox { Location = new Point(16, 36), Width = 360, Font = new Font("Segoe UI", 9.5f), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblAdet = new Label { Text = "Adet:", Location = new Point(392, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            numAdet = new NumericUpDown { Location = new Point(392, 36), Width = 85, Minimum = 1, Maximum = 10000, Value = 1, Font = new Font("Segoe UI", 10f) };

            var lblIndirim = new Label { Text = "İndirim (%):", Location = new Point(492, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            numIndirim = new NumericUpDown { Location = new Point(492, 36), Width = 85, Minimum = 0, Maximum = 100, DecimalPlaces = 0, Value = 0, Font = new Font("Segoe UI", 10f) };

            var btnSepeteEkle = UiHelper.CreateButton("+ Sepete Ekle", UiHelper.PrimaryGreen, 130, 34);
            btnSepeteEkle.Location = new Point(595, 34);
            btnSepeteEkle.Click += BtnSepeteEkle_Click;

            var btnAdetGuncelle = UiHelper.CreateButton("Adet Güncelle", UiHelper.AccentBlue, 130, 34);
            btnAdetGuncelle.Location = new Point(735, 34);
            btnAdetGuncelle.Click += BtnAdetGuncelle_Click;

            var btnCikar = UiHelper.CreateButton("Sepetten Çıkar", UiHelper.DangerRed, 130, 34);
            btnCikar.Location = new Point(875, 34);
            btnCikar.Click += BtnCikar_Click;

            urunPanel.Controls.AddRange(new Control[]
            {
                lblUrun, cmbUrun, lblAdet, numAdet, lblIndirim, numIndirim,
                btnSepeteEkle, btnAdetGuncelle, btnCikar
            });

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 68,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            lblGenelToplam = new Label
            {
                Text = "SEPET TOPLAMI: 0,00 ₺",
                AutoSize = true,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = UiHelper.DarkGreen,
                Location = new Point(16, 20)
            };

            var btnSepetiTemizle = UiHelper.CreateButton("Sepeti Temizle", UiHelper.NeutralGray, 140, 40);
            btnSepetiTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSepetiTemizle.Location = new Point(bottomPanel.Width - 330, 14);
            btnSepetiTemizle.Click += (s, e) => { _dtSepet.Rows.Clear(); ToplamiGuncelle(); };

            var btnSiparisVer = UiHelper.CreateButton("Sipariş Ver", UiHelper.DarkGreen, 175, 40);
            btnSiparisVer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSiparisVer.Location = new Point(bottomPanel.Width - 180, 14);
            btnSiparisVer.Click += BtnSiparisVer_Click;

            bottomPanel.Controls.AddRange(new Control[] { lblGenelToplam, btnSepetiTemizle, btnSiparisVer });

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 8) };
            dgvSepet = new DataGridView { Dock = DockStyle.Fill, DataSource = _dtSepet };
            UiHelper.StyleGrid(dgvSepet);
            dgvSepet.DataBindingComplete += (s, e) =>
            {
                UiHelper.HideIdColumns(dgvSepet);
                if (dgvSepet.Columns.Contains("Birim Fiyat"))
                    dgvSepet.Columns["Birim Fiyat"].DefaultCellStyle.Format = "C2";
                if (dgvSepet.Columns.Contains("Ara Toplam"))
                    dgvSepet.Columns["Ara Toplam"].DefaultCellStyle.Format = "C2";
            };
            gridPanel.Controls.Add(dgvSepet);

            Controls.Add(gridPanel);
            Controls.Add(urunPanel);
            Controls.Add(siparisPanel);
            Controls.Add(bottomPanel);
        }

        private ComboBox ComboAlanEkle(Panel panel, string etiket, int x, int y, int width)
        {
            var lbl = new Label { Text = etiket, Location = new Point(x, y + 4), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            var cmb = new ComboBox { Location = new Point(x + 124, y), Width = width, Font = new Font("Segoe UI", 9.5f) };
            panel.Controls.Add(lbl);
            panel.Controls.Add(cmb);
            return cmb;
        }

        public void VerileriYukle()
        {
            try
            {
                UiHelper.BindComboBox(cmbMusteri, DbHelper.GetTable("SELECT MusteriID, AdSoyad, Adres, Sehir FROM Musteriler ORDER BY AdSoyad"), "AdSoyad", "MusteriID");
                UiHelper.BindComboBox(cmbCalisan, DbHelper.GetTable("SELECT CalisanID, AdSoyad FROM Calisanlar ORDER BY AdSoyad"), "AdSoyad", "CalisanID");
                UiHelper.BindComboBox(cmbNakliyeci, DbHelper.GetTable("SELECT NakliyeciID, FirmaAdi FROM Nakliyeciler ORDER BY FirmaAdi"), "FirmaAdi", "NakliyeciID");

                _dtUrunler = DbHelper.GetTable(@"
                    SELECT UrunID, UrunAdi, BirimFiyat, StokMiktari,
                           CONCAT(UrunAdi, N'  (Stok: ', StokMiktari, N' | ', FORMAT(BirimFiyat, 'N2'), N' ₺)') AS UrunBilgi
                    FROM Urunler
                    ORDER BY UrunAdi");

                UiHelper.BindComboBox(cmbUrun, _dtUrunler, "UrunBilgi", "UrunID");
                CmbMusteri_SelectedIndexChanged(null, null);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Sipariş ekranı yüklenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void CmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedItem is DataRowView drv)
            {
                txtTeslimatAdresi.Text = $"{drv["Adres"]}, {drv["Sehir"]}";
            }
        }

        private void BtnSepeteEkle_Click(object sender, EventArgs e)
        {
            if (!(cmbUrun.SelectedItem is DataRowView drv)) return;

            int urunId = Convert.ToInt32(drv["UrunID"]);
            string urunAdi = drv["UrunAdi"].ToString();
            decimal birimFiyat = Convert.ToDecimal(drv["BirimFiyat"]);
            int mevcutStok = Convert.ToInt32(drv["StokMiktari"]);
            int eklenecekAdet = (int)numAdet.Value;
            decimal indirim = numIndirim.Value;

            DataRow mevcutSatir = null;
            int sepettekiAdet = 0;
            foreach (DataRow r in _dtSepet.Rows)
            {
                if (Convert.ToInt32(r["UrunID"]) == urunId)
                {
                    mevcutSatir = r;
                    sepettekiAdet = Convert.ToInt32(r["Adet"]);
                    break;
                }
            }

            int toplamIstenen = sepettekiAdet + eklenecekAdet;
            if (toplamIstenen > mevcutStok)
            {
                MessageBox.Show($"Yetersiz stok!\n\nÜrün: {urunAdi}\nMevcut Stok: {mevcutStok}\nİstenen Toplam Adet: {toplamIstenen}",
                    "Stok Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal araToplam = birimFiyat * toplamIstenen * (1 - (indirim / 100m));

            if (mevcutSatir != null)
            {
                mevcutSatir["Adet"] = toplamIstenen;
                mevcutSatir["İndirim (%)"] = indirim;
                mevcutSatir["Ara Toplam"] = Math.Round(araToplam, 2);
            }
            else
            {
                _dtSepet.Rows.Add(urunId, urunAdi, birimFiyat, eklenecekAdet, indirim, Math.Round(araToplam, 2));
            }

            ToplamiGuncelle();
        }

        private void BtnAdetGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvSepet.CurrentRow == null)
            {
                MessageBox.Show("Adetini güncellemek için sepetten bir satır seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int satirIndex = dgvSepet.CurrentRow.Index;
            DataRow row = _dtSepet.Rows[satirIndex];
            int urunId = Convert.ToInt32(row["UrunID"]);
            int yeniAdet = (int)numAdet.Value;
            decimal yeniIndirim = numIndirim.Value;

            int mevcutStok = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT StokMiktari FROM Urunler WHERE UrunID=@ID", new SqlParameter("@ID", urunId)));
            if (yeniAdet > mevcutStok)
            {
                MessageBox.Show($"Yetersiz stok! Bu ürün için maksimum {mevcutStok} adet seçebilirsiniz.", "Stok Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal birimFiyat = Convert.ToDecimal(row["Birim Fiyat"]);
            row["Adet"] = yeniAdet;
            row["İndirim (%)"] = yeniIndirim;
            row["Ara Toplam"] = Math.Round(birimFiyat * yeniAdet * (1 - (yeniIndirim / 100m)), 2);

            ToplamiGuncelle();
        }

        private void BtnCikar_Click(object sender, EventArgs e)
        {
            if (dgvSepet.CurrentRow == null)
            {
                MessageBox.Show("Çıkarmak için sepetten bir satır seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _dtSepet.Rows.RemoveAt(dgvSepet.CurrentRow.Index);
            ToplamiGuncelle();
        }

        private void ToplamiGuncelle()
        {
            decimal toplam = 0;
            foreach (DataRow row in _dtSepet.Rows)
                toplam += Convert.ToDecimal(row["Ara Toplam"]);

            lblGenelToplam.Text = $"SEPET TOPLAMI: {toplam:C2}";
        }

        private void BtnSiparisVer_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedValue == null || cmbCalisan.SelectedValue == null || cmbNakliyeci.SelectedValue == null)
            {
                MessageBox.Show("Lütfen Müşteri, Çalışan ve Nakliyeci seçimlerini yapın.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_dtSepet.Rows.Count == 0)
            {
                MessageBox.Show("Sepetiniz boş! Sipariş oluşturmak için en az bir ürün ekleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string sqlSiparis = @"
                        INSERT INTO Siparisler (MusteriID, CalisanID, NakliyeciID, SiparisTarihi, TeslimatAdresi, Durum)
                        VALUES (@MusteriID, @CalisanID, @NakliyeciID, GETDATE(), @Adres, N'Hazırlanıyor');
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int yeniSiparisNo;
                    using (var cmdSiparis = new SqlCommand(sqlSiparis, conn, transaction))
                    {
                        cmdSiparis.Parameters.AddWithValue("@MusteriID", Convert.ToInt32(cmbMusteri.SelectedValue));
                        cmdSiparis.Parameters.AddWithValue("@CalisanID", Convert.ToInt32(cmbCalisan.SelectedValue));
                        cmdSiparis.Parameters.AddWithValue("@NakliyeciID", Convert.ToInt32(cmbNakliyeci.SelectedValue));
                        cmdSiparis.Parameters.AddWithValue("@Adres", string.IsNullOrWhiteSpace(txtTeslimatAdresi.Text) ? (object)DBNull.Value : txtTeslimatAdresi.Text.Trim());
                        yeniSiparisNo = (int)cmdSiparis.ExecuteScalar();
                    }

                    foreach (DataRow row in _dtSepet.Rows)
                    {
                        int urunId = Convert.ToInt32(row["UrunID"]);
                        string urunAdi = row["Ürün Adı"].ToString();
                        decimal birimFiyat = Convert.ToDecimal(row["Birim Fiyat"]);
                        int adet = Convert.ToInt32(row["Adet"]);
                        decimal indirim = Convert.ToDecimal(row["İndirim (%)"]);

                        using (var cmdStokKontrol = new SqlCommand("SELECT StokMiktari FROM Urunler WITH (UPDLOCK) WHERE UrunID = @UrunID", conn, transaction))
                        {
                            cmdStokKontrol.Parameters.AddWithValue("@UrunID", urunId);
                            int guncelStok = Convert.ToInt32(cmdStokKontrol.ExecuteScalar());
                            if (guncelStok < adet)
                                throw new InvalidOperationException($"'{urunAdi}' için yetersiz stok! Kalan stok: {guncelStok}");
                        }

                        string sqlDetay = @"
                            INSERT INTO SiparisDetaylari (SiparisNo, UrunID, BirimFiyat, Adet, Indirim)
                            VALUES (@SiparisNo, @UrunID, @BirimFiyat, @Adet, @Indirim)";

                        using (var cmdDetay = new SqlCommand(sqlDetay, conn, transaction))
                        {
                            cmdDetay.Parameters.AddWithValue("@SiparisNo", yeniSiparisNo);
                            cmdDetay.Parameters.AddWithValue("@UrunID", urunId);
                            cmdDetay.Parameters.AddWithValue("@BirimFiyat", birimFiyat);
                            cmdDetay.Parameters.AddWithValue("@Adet", adet);
                            cmdDetay.Parameters.AddWithValue("@Indirim", indirim);
                            cmdDetay.ExecuteNonQuery();
                        }

                        string sqlStokDus = "UPDATE Urunler SET StokMiktari = StokMiktari - @Adet WHERE UrunID = @UrunID";
                        using (var cmdStokDus = new SqlCommand(sqlStokDus, conn, transaction))
                        {
                            cmdStokDus.Parameters.AddWithValue("@Adet", adet);
                            cmdStokDus.Parameters.AddWithValue("@UrunID", urunId);
                            cmdStokDus.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();

                    _dtSepet.Rows.Clear();
                    ToplamiGuncelle();
                    VerileriYukle();

                    MessageBox.Show($"Sipariş başarıyla oluşturuldu ve stoklar güncellendi!\n\nSipariş No: {yeniSiparisNo}",
                        "Sipariş Onaylandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex)
                {
                    transaction.Rollback();
                    DbHelper.HandleSqlException(ex, "Sipariş kaydedilirken (Transaction geri alındı)");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Sipariş tamamlanamadı ve tüm işlemler geri alındı (Rollback):\n\n" + ex.Message,
                        "İşlem İptal Edildi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
