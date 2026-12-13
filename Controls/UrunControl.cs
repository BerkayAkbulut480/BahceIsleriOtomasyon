using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using BahceIsleriOtomasyon.Data;
using BahceIsleriOtomasyon.Helpers;
using Microsoft.Data.SqlClient;

namespace BahceIsleriOtomasyon.Controls
{
    public class UrunControl : UserControl
    {
        private TextBox txtUrunAdi, txtFiyat, txtStok, txtBirim;
        private ComboBox cmbKategori, cmbSatici;
        private NumericUpDown numStokEkle;
        private DataGridView dgv;
        private int? _seciliUrunId = null;

        public UrunControl()
        {
            InitializeLayout();
            VerileriYukle();
        }

        private void InitializeLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = UiHelper.LightBg;
            Padding = new Padding(12);

            var topContainer = new Panel
            {
                Dock = DockStyle.Top,
                Height = 195,
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            txtUrunAdi = TextAlanEkle(topContainer, "Ürün Adı *:", 16, 16, 250);
            cmbKategori = ComboAlanEkle(topContainer, "Kategori *:", 16, 52, 250);
            cmbSatici = ComboAlanEkle(topContainer, "Satıcı Firma *:", 16, 88, 250);

            txtFiyat = TextAlanEkle(topContainer, "Birim Fiyat *:", 400, 16, 160);
            txtStok = TextAlanEkle(topContainer, "Stok Miktarı *:", 400, 52, 160);
            txtBirim = TextAlanEkle(topContainer, "Birim *:", 400, 88, 160);
            txtBirim.Text = "Adet";

            var btnEkle = UiHelper.CreateButton("Ekle", UiHelper.PrimaryGreen, 105, 34);
            btnEkle.Location = new Point(16, 140);
            btnEkle.Click += BtnEkle_Click;

            var btnGuncelle = UiHelper.CreateButton("Güncelle", UiHelper.AccentBlue, 105, 34);
            btnGuncelle.Location = new Point(130, 140);
            btnGuncelle.Click += BtnGuncelle_Click;

            var btnSil = UiHelper.CreateButton("Sil", UiHelper.DangerRed, 105, 34);
            btnSil.Location = new Point(244, 140);
            btnSil.Click += BtnSil_Click;

            var btnTemizle = UiHelper.CreateButton("Temizle", UiHelper.NeutralGray, 105, 34);
            btnTemizle.Location = new Point(358, 140);
            btnTemizle.Click += (s, e) => FormuTemizle();

            var grpStok = new GroupBox
            {
                Text = "Hızlı Stok Girişi",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = UiHelper.DarkGreen,
                Location = new Point(710, 12),
                Size = new Size(340, 162)
            };

            var lblStokAciklama = new Label
            {
                Text = "Listeden bir ürün seçin ve eklenecek\nmiktarı girip butona basın:",
                Location = new Point(14, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Color.DimGray
            };

            var lblMiktar = new Label
            {
                Text = "Eklenecek Miktar:",
                Location = new Point(14, 76),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.Black
            };

            numStokEkle = new NumericUpDown
            {
                Location = new Point(145, 73),
                Width = 170,
                Minimum = 1,
                Maximum = 100000,
                Value = 10,
                Font = new Font("Segoe UI", 10f)
            };

            var btnStokEkle = UiHelper.CreateButton("+ Stok Girişi Yap", UiHelper.DarkGreen, 300, 36);
            btnStokEkle.Location = new Point(14, 112);
            btnStokEkle.Click += BtnStokEkle_Click;

            grpStok.Controls.AddRange(new Control[] { lblStokAciklama, lblMiktar, numStokEkle, btnStokEkle });
            topContainer.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle, grpStok });

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            dgv = new DataGridView { Dock = DockStyle.Fill };
            UiHelper.StyleGrid(dgv);
            dgv.CellClick += Dgv_CellClick;
            gridPanel.Controls.Add(dgv);

            Controls.Add(gridPanel);
            Controls.Add(topContainer);
        }

        private TextBox TextAlanEkle(Panel panel, string etiket, int x, int y, int width)
        {
            var lbl = new Label { Text = etiket, Location = new Point(x, y + 4), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            var txt = new TextBox { Location = new Point(x + 115, y), Width = width, Font = new Font("Segoe UI", 9.5f) };
            panel.Controls.Add(lbl);
            panel.Controls.Add(txt);
            return txt;
        }

        private ComboBox ComboAlanEkle(Panel panel, string etiket, int x, int y, int width)
        {
            var lbl = new Label { Text = etiket, Location = new Point(x, y + 4), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            var cmb = new ComboBox { Location = new Point(x + 115, y), Width = width, Font = new Font("Segoe UI", 9.5f) };
            panel.Controls.Add(lbl);
            panel.Controls.Add(cmb);
            return cmb;
        }

        public void VerileriYukle()
        {
            try
            {
                UiHelper.BindComboBox(cmbKategori, DbHelper.GetTable("SELECT KategoriID, KategoriAdi FROM Kategoriler ORDER BY KategoriAdi"), "KategoriAdi", "KategoriID");
                UiHelper.BindComboBox(cmbSatici, DbHelper.GetTable("SELECT SaticiID, FirmaAdi FROM Saticilar ORDER BY FirmaAdi"), "FirmaAdi", "SaticiID");

                string sql = @"
                    SELECT u.UrunID, u.KategoriID, u.SaticiID,
                           u.UrunAdi AS [Ürün Adı],
                           k.KategoriAdi AS [Kategori],
                           s.FirmaAdi AS [Satıcı Firma],
                           u.BirimFiyat AS [Birim Fiyat],
                           u.StokMiktari AS [Stok Miktarı],
                           u.Birim AS [Birim]
                    FROM Urunler u
                    INNER JOIN Kategoriler k ON u.KategoriID = k.KategoriID
                    INNER JOIN Saticilar s ON u.SaticiID = s.SaticiID
                    ORDER BY u.UrunAdi";

                dgv.DataSource = DbHelper.GetTable(sql);
                UiHelper.HideIdColumns(dgv);

                if (dgv.Columns.Contains("Birim Fiyat"))
                    dgv.Columns["Birim Fiyat"].DefaultCellStyle.Format = "C2";
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Ürünler listelenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _seciliUrunId = Convert.ToInt32(row.Cells["UrunID"].Value);
            txtUrunAdi.Text = row.Cells["Ürün Adı"].Value?.ToString();
            cmbKategori.SelectedValue = Convert.ToInt32(row.Cells["KategoriID"].Value);
            cmbSatici.SelectedValue = Convert.ToInt32(row.Cells["SaticiID"].Value);
            txtFiyat.Text = Convert.ToDecimal(row.Cells["Birim Fiyat"].Value).ToString("0.00");
            txtStok.Text = row.Cells["Stok Miktarı"].Value?.ToString();
            txtBirim.Text = row.Cells["Birim"].Value?.ToString();
        }

        private bool Dogrula(out decimal fiyat, out int stok)
        {
            fiyat = 0;
            stok = 0;

            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text) ||
                string.IsNullOrWhiteSpace(txtBirim.Text) ||
                cmbKategori.SelectedValue == null ||
                cmbSatici.SelectedValue == null)
            {
                MessageBox.Show("Lütfen zorunlu (*) alanları doldurun ve Kategori/Satıcı seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string fiyatMetin = txtFiyat.Text.Trim().Replace('.', ',');
            if (!decimal.TryParse(fiyatMetin, NumberStyles.Number, new CultureInfo("tr-TR"), out fiyat) || fiyat < 0)
            {
                MessageBox.Show("Birim Fiyat geçerli ve 0'dan büyük/eşit bir sayı olmalıdır.", "Geçersiz Değer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtStok.Text.Trim(), out stok) || stok < 0)
            {
                MessageBox.Show("Stok Miktarı 0 veya pozitif bir tam sayı olmalıdır.", "Geçersiz Değer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula(out decimal fiyat, out int stok)) return;
            try
            {
                string sql = @"INSERT INTO Urunler (UrunAdi, KategoriID, SaticiID, BirimFiyat, StokMiktari, Birim)
                               VALUES (@UrunAdi, @KategoriID, @SaticiID, @BirimFiyat, @StokMiktari, @Birim)";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@UrunAdi", txtUrunAdi.Text.Trim()),
                    new SqlParameter("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue)),
                    new SqlParameter("@SaticiID", Convert.ToInt32(cmbSatici.SelectedValue)),
                    new SqlParameter("@BirimFiyat", fiyat),
                    new SqlParameter("@StokMiktari", stok),
                    new SqlParameter("@Birim", txtBirim.Text.Trim()));

                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Ürün başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Ürün eklenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliUrunId == null)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Dogrula(out decimal fiyat, out int stok)) return;

            try
            {
                string sql = @"UPDATE Urunler
                               SET UrunAdi=@UrunAdi, KategoriID=@KategoriID, SaticiID=@SaticiID,
                                   BirimFiyat=@BirimFiyat, StokMiktari=@StokMiktari, Birim=@Birim
                               WHERE UrunID=@ID";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@UrunAdi", txtUrunAdi.Text.Trim()),
                    new SqlParameter("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue)),
                    new SqlParameter("@SaticiID", Convert.ToInt32(cmbSatici.SelectedValue)),
                    new SqlParameter("@BirimFiyat", fiyat),
                    new SqlParameter("@StokMiktari", stok),
                    new SqlParameter("@Birim", txtBirim.Text.Trim()),
                    new SqlParameter("@ID", _seciliUrunId.Value));

                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Ürün bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Ürün güncellenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliUrunId == null)
            {
                MessageBox.Show("Lütfen silmek için listeden bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili ürünü silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Urunler WHERE UrunID=@ID", new SqlParameter("@ID", _seciliUrunId.Value));
                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Ürün silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Ürün silinirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnStokEkle_Click(object sender, EventArgs e)
        {
            if (_seciliUrunId == null)
            {
                MessageBox.Show("Stok girişi yapmak için önce listeden bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int eklenecekMiktar = (int)numStokEkle.Value;
            try
            {
                DbHelper.ExecuteNonQuery(
                    "UPDATE Urunler SET StokMiktari = StokMiktari + @Miktar WHERE UrunID = @ID",
                    new SqlParameter("@Miktar", eklenecekMiktar),
                    new SqlParameter("@ID", _seciliUrunId.Value));

                VerileriYukle();
                MessageBox.Show($"Seçili ürüne +{eklenecekMiktar} adet stok girişi yapıldı.", "Stok Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Stok girişi yapılırken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void FormuTemizle()
        {
            _seciliUrunId = null;
            txtUrunAdi.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
            txtBirim.Text = "Adet";
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            if (cmbSatici.Items.Count > 0) cmbSatici.SelectedIndex = 0;
            dgv.ClearSelection();
        }
    }
}
