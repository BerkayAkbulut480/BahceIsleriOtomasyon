using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BahceIsleriOtomasyon.Data;
using BahceIsleriOtomasyon.Helpers;
using Microsoft.Data.SqlClient;

namespace BahceIsleriOtomasyon.Controls
{
    public class SiparisYonetimControl : UserControl
    {
        private ComboBox cmbMusteri, cmbCalisan, cmbNakliyeci, cmbDurum;
        private TextBox txtAdres;
        private DataGridView dgvSiparisler;
        private int? _seciliSiparisNo = null;

        private ComboBox cmbUrun;
        private NumericUpDown numAdet, numIndirim;
        private DataGridView dgvDetaylar;
        private Label lblDetayBaslik;
        private int? _seciliDetayId = null;

        public SiparisYonetimControl()
        {
            InitializeLayout();
            VerileriYukle();
        }

        private void InitializeLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = UiHelper.LightBg;
            Padding = new Padding(10);

            var ustPanel = new Panel { Dock = DockStyle.Top, Height = 325, BackColor = UiHelper.LightBg };

            var siparisForm = new Panel { Dock = DockStyle.Top, Height = 125, BackColor = Color.White, Padding = new Padding(10) };
            cmbMusteri = ComboAlanEkle(siparisForm, "Müşteri:", 12, 12, 210);
            cmbCalisan = ComboAlanEkle(siparisForm, "Çalışan:", 320, 12, 200);
            cmbNakliyeci = ComboAlanEkle(siparisForm, "Nakliyeci:", 620, 12, 210);

            var lblDurum = new Label { Text = "Durum:", Location = new Point(12, 50), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            cmbDurum = new ComboBox { Location = new Point(100, 46), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            cmbDurum.Items.AddRange(new object[] { "Hazırlanıyor", "Kargoda", "Teslim Edildi", "İptal Edildi" });
            cmbDurum.SelectedIndex = 0;

            var lblAdres = new Label { Text = "Teslimat Adresi:", Location = new Point(320, 50), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            txtAdres = new TextBox { Location = new Point(425, 46), Width = 490, Font = new Font("Segoe UI", 9.5f) };

            var btnSipEkle = UiHelper.CreateButton("Sipariş Ekle", UiHelper.PrimaryGreen, 115, 30);
            btnSipEkle.Location = new Point(12, 84);
            btnSipEkle.Click += BtnSipEkle_Click;

            var btnSipGuncelle = UiHelper.CreateButton("Güncelle", UiHelper.AccentBlue, 105, 30);
            btnSipGuncelle.Location = new Point(135, 84);
            btnSipGuncelle.Click += BtnSipGuncelle_Click;

            var btnSipSil = UiHelper.CreateButton("Siparişi Sil", UiHelper.DangerRed, 110, 30);
            btnSipSil.Location = new Point(248, 84);
            btnSipSil.Click += BtnSipSil_Click;

            siparisForm.Controls.AddRange(new Control[] { lblDurum, cmbDurum, lblAdres, txtAdres, btnSipEkle, btnSipGuncelle, btnSipSil });

            dgvSiparisler = new DataGridView { Dock = DockStyle.Fill };
            UiHelper.StyleGrid(dgvSiparisler);
            dgvSiparisler.CellClick += DgvSiparisler_CellClick;

            var sipGridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 6) };
            sipGridWrap.Controls.Add(dgvSiparisler);

            ustPanel.Controls.Add(sipGridWrap);
            ustPanel.Controls.Add(siparisForm);

            var altPanel = new Panel { Dock = DockStyle.Fill, BackColor = UiHelper.LightBg, Padding = new Padding(0, 6, 0, 0) };

            var detayForm = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(236, 244, 236), Padding = new Padding(10) };

            lblDetayBaslik = new Label
            {
                Text = "Seçili Sipariş Detayları (Yukarıdan bir sipariş seçin)",
                Location = new Point(12, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = UiHelper.DarkGreen
            };

            var lblUrun = new Label { Text = "Ürün:", Location = new Point(12, 44), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            cmbUrun = new ComboBox { Location = new Point(60, 40), Width = 310, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };

            var lblAdet = new Label { Text = "Adet:", Location = new Point(382, 44), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            numAdet = new NumericUpDown { Location = new Point(425, 40), Width = 75, Minimum = 1, Maximum = 10000, Value = 1 };

            var lblInd = new Label { Text = "İndirim (%):", Location = new Point(510, 44), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            numIndirim = new NumericUpDown { Location = new Point(590, 40), Width = 75, Minimum = 0, Maximum = 100, Value = 0 };

            var btnDetayEkle = UiHelper.CreateButton("Detay Ekle", UiHelper.PrimaryGreen, 105, 30);
            btnDetayEkle.Location = new Point(680, 38);
            btnDetayEkle.Click += BtnDetayEkle_Click;

            var btnDetayGuncelle = UiHelper.CreateButton("Güncelle", UiHelper.AccentBlue, 95, 30);
            btnDetayGuncelle.Location = new Point(792, 38);
            btnDetayGuncelle.Click += BtnDetayGuncelle_Click;

            var btnDetaySil = UiHelper.CreateButton("Detay Sil", UiHelper.DangerRed, 95, 30);
            btnDetaySil.Location = new Point(894, 38);
            btnDetaySil.Click += BtnDetaySil_Click;

            detayForm.Controls.AddRange(new Control[]
            {
                lblDetayBaslik, lblUrun, cmbUrun, lblAdet, numAdet, lblInd, numIndirim,
                btnDetayEkle, btnDetayGuncelle, btnDetaySil
            });

            dgvDetaylar = new DataGridView { Dock = DockStyle.Fill };
            UiHelper.StyleGrid(dgvDetaylar);
            dgvDetaylar.CellClick += DgvDetaylar_CellClick;

            var detayGridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0) };
            detayGridWrap.Controls.Add(dgvDetaylar);

            altPanel.Controls.Add(detayGridWrap);
            altPanel.Controls.Add(detayForm);

            Controls.Add(altPanel);
            Controls.Add(ustPanel);
        }

        private ComboBox ComboAlanEkle(Panel panel, string etiket, int x, int y, int width)
        {
            var lbl = new Label { Text = etiket, Location = new Point(x, y + 4), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            var cmb = new ComboBox { Location = new Point(x + 88, y), Width = width, Font = new Font("Segoe UI", 9.5f) };
            panel.Controls.Add(lbl);
            panel.Controls.Add(cmb);
            return cmb;
        }

        public void VerileriYukle()
        {
            try
            {
                UiHelper.BindComboBox(cmbMusteri, DbHelper.GetTable("SELECT MusteriID, AdSoyad FROM Musteriler ORDER BY AdSoyad"), "AdSoyad", "MusteriID");
                UiHelper.BindComboBox(cmbCalisan, DbHelper.GetTable("SELECT CalisanID, AdSoyad FROM Calisanlar ORDER BY AdSoyad"), "AdSoyad", "CalisanID");
                UiHelper.BindComboBox(cmbNakliyeci, DbHelper.GetTable("SELECT NakliyeciID, FirmaAdi FROM Nakliyeciler ORDER BY FirmaAdi"), "FirmaAdi", "NakliyeciID");
                UiHelper.BindComboBox(cmbUrun, DbHelper.GetTable("SELECT UrunID, UrunAdi, BirimFiyat, StokMiktari FROM Urunler ORDER BY UrunAdi"), "UrunAdi", "UrunID");

                string sql = @"
                    SELECT s.SiparisNo AS [Sipariş No],
                           s.MusteriID, s.CalisanID, s.NakliyeciID,
                           m.AdSoyad AS [Müşteri],
                           c.AdSoyad AS [Sorumlu Çalışan],
                           n.FirmaAdi AS [Nakliyeci],
                           s.SiparisTarihi AS [Sipariş Tarihi],
                           s.Durum,
                           s.TeslimatAdresi AS [Teslimat Adresi]
                    FROM Siparisler s
                    INNER JOIN Musteriler m ON s.MusteriID = m.MusteriID
                    INNER JOIN Calisanlar c ON s.CalisanID = c.CalisanID
                    INNER JOIN Nakliyeciler n ON s.NakliyeciID = n.NakliyeciID
                    ORDER BY s.SiparisNo DESC";

                dgvSiparisler.DataSource = DbHelper.GetTable(sql);
                UiHelper.HideIdColumns(dgvSiparisler);

                if (_seciliSiparisNo != null)
                    DetaylariYukle(_seciliSiparisNo.Value);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Siparişler yüklenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvSiparisler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSiparisler.Rows[e.RowIndex];
            _seciliSiparisNo = Convert.ToInt32(row.Cells["Sipariş No"].Value);
            cmbMusteri.SelectedValue = Convert.ToInt32(row.Cells["MusteriID"].Value);
            cmbCalisan.SelectedValue = Convert.ToInt32(row.Cells["CalisanID"].Value);
            cmbNakliyeci.SelectedValue = Convert.ToInt32(row.Cells["NakliyeciID"].Value);
            cmbDurum.SelectedItem = row.Cells["Durum"].Value?.ToString() ?? "Hazırlanıyor";
            txtAdres.Text = row.Cells["Teslimat Adresi"].Value?.ToString();

            DetaylariYukle(_seciliSiparisNo.Value);
        }

        private void DetaylariYukle(int siparisNo)
        {
            try
            {
                _seciliDetayId = null;
                lblDetayBaslik.Text = $"Sipariş No #{siparisNo} - Sipariş Detayları";

                string sql = @"
                    SELECT sd.DetayID, sd.UrunID,
                           u.UrunAdi AS [Ürün Adı],
                           sd.BirimFiyat AS [Birim Fiyat],
                           sd.Adet,
                           sd.Indirim AS [İndirim (%)],
                           CAST(sd.BirimFiyat * sd.Adet * (1 - sd.Indirim / 100.0) AS DECIMAL(12,2)) AS [Ara Toplam]
                    FROM SiparisDetaylari sd
                    INNER JOIN Urunler u ON sd.UrunID = u.UrunID
                    WHERE sd.SiparisNo = @SiparisNo";

                dgvDetaylar.DataSource = DbHelper.GetTable(sql, new SqlParameter("@SiparisNo", siparisNo));
                UiHelper.HideIdColumns(dgvDetaylar);

                if (dgvDetaylar.Columns.Contains("Birim Fiyat"))
                    dgvDetaylar.Columns["Birim Fiyat"].DefaultCellStyle.Format = "C2";
                if (dgvDetaylar.Columns.Contains("Ara Toplam"))
                    dgvDetaylar.Columns["Ara Toplam"].DefaultCellStyle.Format = "C2";
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Sipariş detayları yüklenirken"); }
        }

        private void DgvDetaylar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDetaylar.Rows[e.RowIndex];
            _seciliDetayId = Convert.ToInt32(row.Cells["DetayID"].Value);
            cmbUrun.SelectedValue = Convert.ToInt32(row.Cells["UrunID"].Value);
            numAdet.Value = Convert.ToDecimal(row.Cells["Adet"].Value);
            numIndirim.Value = Convert.ToDecimal(row.Cells["İndirim (%)"].Value);
        }

        private void BtnSipEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"INSERT INTO Siparisler (MusteriID, CalisanID, NakliyeciID, SiparisTarihi, TeslimatAdresi, Durum)
                               VALUES (@MusteriID, @CalisanID, @NakliyeciID, GETDATE(), @Adres, @Durum)";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@MusteriID", Convert.ToInt32(cmbMusteri.SelectedValue)),
                    new SqlParameter("@CalisanID", Convert.ToInt32(cmbCalisan.SelectedValue)),
                    new SqlParameter("@NakliyeciID", Convert.ToInt32(cmbNakliyeci.SelectedValue)),
                    new SqlParameter("@Adres", string.IsNullOrWhiteSpace(txtAdres.Text) ? (object)DBNull.Value : txtAdres.Text.Trim()),
                    new SqlParameter("@Durum", cmbDurum.SelectedItem?.ToString() ?? "Hazırlanıyor"));

                VerileriYukle();
                MessageBox.Show("Yeni sipariş kaydı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Sipariş eklenirken"); }
        }

        private void BtnSipGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliSiparisNo == null)
            {
                MessageBox.Show("Güncellemek için listeden bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string sql = @"UPDATE Siparisler
                               SET MusteriID=@MusteriID, CalisanID=@CalisanID, NakliyeciID=@NakliyeciID,
                                   TeslimatAdresi=@Adres, Durum=@Durum
                               WHERE SiparisNo=@SiparisNo";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@MusteriID", Convert.ToInt32(cmbMusteri.SelectedValue)),
                    new SqlParameter("@CalisanID", Convert.ToInt32(cmbCalisan.SelectedValue)),
                    new SqlParameter("@NakliyeciID", Convert.ToInt32(cmbNakliyeci.SelectedValue)),
                    new SqlParameter("@Adres", string.IsNullOrWhiteSpace(txtAdres.Text) ? (object)DBNull.Value : txtAdres.Text.Trim()),
                    new SqlParameter("@Durum", cmbDurum.SelectedItem?.ToString() ?? "Hazırlanıyor"),
                    new SqlParameter("@SiparisNo", _seciliSiparisNo.Value));

                VerileriYukle();
                MessageBox.Show("Sipariş güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Sipariş güncellenirken"); }
        }

        private void BtnSipSil_Click(object sender, EventArgs e)
        {
            if (_seciliSiparisNo == null)
            {
                MessageBox.Show("Silmek için listeden bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"#{_seciliSiparisNo} numaralı siparişi silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Siparisler WHERE SiparisNo=@SiparisNo", new SqlParameter("@SiparisNo", _seciliSiparisNo.Value));
                _seciliSiparisNo = null;
                dgvDetaylar.DataSource = null;
                lblDetayBaslik.Text = "Seçili Sipariş Detayları (Yukarıdan bir sipariş seçin)";
                VerileriYukle();
                MessageBox.Show("Sipariş silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Sipariş silinirken"); }
        }

        private void BtnDetayEkle_Click(object sender, EventArgs e)
        {
            if (_seciliSiparisNo == null)
            {
                MessageBox.Show("Detay eklemek için önce yukarıdan bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!(cmbUrun.SelectedItem is DataRowView drv)) return;

            int urunId = Convert.ToInt32(drv["UrunID"]);
            decimal birimFiyat = Convert.ToDecimal(drv["BirimFiyat"]);
            int adet = (int)numAdet.Value;
            decimal indirim = numIndirim.Value;

            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                var tran = conn.BeginTransaction();
                try
                {
                    int mevcutStok;
                    using (var cmdStok = new SqlCommand("SELECT StokMiktari FROM Urunler WITH (UPDLOCK) WHERE UrunID=@ID", conn, tran))
                    {
                        cmdStok.Parameters.AddWithValue("@ID", urunId);
                        mevcutStok = Convert.ToInt32(cmdStok.ExecuteScalar());
                    }
                    if (mevcutStok < adet)
                        throw new InvalidOperationException($"Yetersiz stok! Mevcut stok: {mevcutStok}");

                    using (var cmdIns = new SqlCommand(
                        "INSERT INTO SiparisDetaylari (SiparisNo, UrunID, BirimFiyat, Adet, Indirim) VALUES (@SipNo, @UrunID, @Fiyat, @Adet, @Ind)", conn, tran))
                    {
                        cmdIns.Parameters.AddWithValue("@SipNo", _seciliSiparisNo.Value);
                        cmdIns.Parameters.AddWithValue("@UrunID", urunId);
                        cmdIns.Parameters.AddWithValue("@Fiyat", birimFiyat);
                        cmdIns.Parameters.AddWithValue("@Adet", adet);
                        cmdIns.Parameters.AddWithValue("@Ind", indirim);
                        cmdIns.ExecuteNonQuery();
                    }

                    using (var cmdUpd = new SqlCommand("UPDATE Urunler SET StokMiktari = StokMiktari - @Adet WHERE UrunID=@ID", conn, tran))
                    {
                        cmdUpd.Parameters.AddWithValue("@Adet", adet);
                        cmdUpd.Parameters.AddWithValue("@ID", urunId);
                        cmdUpd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    DetaylariYukle(_seciliSiparisNo.Value);
                    MessageBox.Show("Sipariş detayı eklendi ve stok düşüldü.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex) { tran.Rollback(); DbHelper.HandleSqlException(ex, "Detay eklenirken"); }
                catch (Exception ex) { tran.Rollback(); MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }

        private void BtnDetayGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliDetayId == null || _seciliSiparisNo == null)
            {
                MessageBox.Show("Güncellemek için alttaki listeden bir sipariş detayı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int yeniAdet = (int)numAdet.Value;
            decimal yeniIndirim = numIndirim.Value;

            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                var tran = conn.BeginTransaction();
                try
                {
                    int eskiAdet, urunId;
                    using (var cmdEski = new SqlCommand("SELECT UrunID, Adet FROM SiparisDetaylari WHERE DetayID=@ID", conn, tran))
                    {
                        cmdEski.Parameters.AddWithValue("@ID", _seciliDetayId.Value);
                        using (var rd = cmdEski.ExecuteReader())
                        {
                            if (!rd.Read()) throw new InvalidOperationException("Detay kaydı bulunamadı.");
                            urunId = rd.GetInt32(0);
                            eskiAdet = rd.GetInt32(1);
                        }
                    }

                    int fark = yeniAdet - eskiAdet;
                    if (fark > 0)
                    {
                        using (var cmdStok = new SqlCommand("SELECT StokMiktari FROM Urunler WITH (UPDLOCK) WHERE UrunID=@ID", conn, tran))
                        {
                            cmdStok.Parameters.AddWithValue("@ID", urunId);
                            int mevcutStok = Convert.ToInt32(cmdStok.ExecuteScalar());
                            if (mevcutStok < fark)
                                throw new InvalidOperationException($"Yetersiz stok! En fazla {eskiAdet + mevcutStok} adet yapabilirsiniz.");
                        }
                    }

                    using (var cmdUpdDetay = new SqlCommand("UPDATE SiparisDetaylari SET Adet=@Adet, Indirim=@Ind WHERE DetayID=@ID", conn, tran))
                    {
                        cmdUpdDetay.Parameters.AddWithValue("@Adet", yeniAdet);
                        cmdUpdDetay.Parameters.AddWithValue("@Ind", yeniIndirim);
                        cmdUpdDetay.Parameters.AddWithValue("@ID", _seciliDetayId.Value);
                        cmdUpdDetay.ExecuteNonQuery();
                    }

                    using (var cmdUpdStok = new SqlCommand("UPDATE Urunler SET StokMiktari = StokMiktari - @Fark WHERE UrunID=@ID", conn, tran))
                    {
                        cmdUpdStok.Parameters.AddWithValue("@Fark", fark);
                        cmdUpdStok.Parameters.AddWithValue("@ID", urunId);
                        cmdUpdStok.ExecuteNonQuery();
                    }

                    tran.Commit();
                    DetaylariYukle(_seciliSiparisNo.Value);
                    MessageBox.Show("Sipariş detayı ve stok güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex) { tran.Rollback(); DbHelper.HandleSqlException(ex, "Detay güncellenirken"); }
                catch (Exception ex) { tran.Rollback(); MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }

        private void BtnDetaySil_Click(object sender, EventArgs e)
        {
            if (_seciliDetayId == null || _seciliSiparisNo == null)
            {
                MessageBox.Show("Silmek için alttaki listeden bir sipariş detayı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Seçili sipariş detayını silip adeti stoğa iade etmek istiyor musunuz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            using (var conn = DbHelper.CreateConnection())
            {
                conn.Open();
                var tran = conn.BeginTransaction();
                try
                {
                    int urunId, adet;
                    using (var cmdOku = new SqlCommand("SELECT UrunID, Adet FROM SiparisDetaylari WHERE DetayID=@ID", conn, tran))
                    {
                        cmdOku.Parameters.AddWithValue("@ID", _seciliDetayId.Value);
                        using (var rd = cmdOku.ExecuteReader())
                        {
                            if (!rd.Read()) throw new InvalidOperationException("Detay kaydı bulunamadı.");
                            urunId = rd.GetInt32(0);
                            adet = rd.GetInt32(1);
                        }
                    }

                    using (var cmdDel = new SqlCommand("DELETE FROM SiparisDetaylari WHERE DetayID=@ID", conn, tran))
                    {
                        cmdDel.Parameters.AddWithValue("@ID", _seciliDetayId.Value);
                        cmdDel.ExecuteNonQuery();
                    }

                    using (var cmdIade = new SqlCommand("UPDATE Urunler SET StokMiktari = StokMiktari + @Adet WHERE UrunID=@ID", conn, tran))
                    {
                        cmdIade.Parameters.AddWithValue("@Adet", adet);
                        cmdIade.Parameters.AddWithValue("@ID", urunId);
                        cmdIade.ExecuteNonQuery();
                    }

                    tran.Commit();
                    DetaylariYukle(_seciliSiparisNo.Value);
                    MessageBox.Show("Detay silindi ve ürün stoğa iade edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex) { tran.Rollback(); DbHelper.HandleSqlException(ex, "Detay silinirken"); }
                catch (Exception ex) { tran.Rollback(); MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }
}
