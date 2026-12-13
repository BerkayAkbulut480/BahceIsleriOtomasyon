using System;
using System.Drawing;
using System.Windows.Forms;
using BahceIsleriOtomasyon.Data;
using BahceIsleriOtomasyon.Helpers;
using Microsoft.Data.SqlClient;

namespace BahceIsleriOtomasyon.Controls
{
    public class KategoriControl : UserControl
    {
        private TextBox txtKategoriAdi, txtAciklama;
        private DataGridView dgv;
        private int? _seciliId = null;

        public KategoriControl()
        {
            InitializeLayout();
            VerileriYukle();
        }

        private void InitializeLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = UiHelper.LightBg;
            Padding = new Padding(12);

            var formPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 135,
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            txtKategoriAdi = AlanEkle(formPanel, "Kategori Adı *:", 20, 18, 280);
            txtAciklama = AlanEkle(formPanel, "Açıklama:", 430, 18, 420);

            var btnEkle = UiHelper.CreateButton("Ekle", UiHelper.PrimaryGreen);
            btnEkle.Location = new Point(430, 76);
            btnEkle.Click += BtnEkle_Click;

            var btnGuncelle = UiHelper.CreateButton("Güncelle", UiHelper.AccentBlue);
            btnGuncelle.Location = new Point(550, 76);
            btnGuncelle.Click += BtnGuncelle_Click;

            var btnSil = UiHelper.CreateButton("Sil", UiHelper.DangerRed);
            btnSil.Location = new Point(670, 76);
            btnSil.Click += BtnSil_Click;

            var btnTemizle = UiHelper.CreateButton("Temizle", UiHelper.NeutralGray);
            btnTemizle.Location = new Point(790, 76);
            btnTemizle.Click += (s, e) => FormuTemizle();

            formPanel.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            dgv = new DataGridView { Dock = DockStyle.Fill };
            UiHelper.StyleGrid(dgv);
            dgv.CellClick += Dgv_CellClick;
            gridPanel.Controls.Add(dgv);

            Controls.Add(gridPanel);
            Controls.Add(formPanel);
        }

        private TextBox AlanEkle(Panel panel, string etiket, int x, int y, int width)
        {
            var lbl = new Label { Text = etiket, Location = new Point(x, y + 4), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            var txt = new TextBox { Location = new Point(x + 110, y), Width = width, Font = new Font("Segoe UI", 9.5f) };
            panel.Controls.Add(lbl);
            panel.Controls.Add(txt);
            return txt;
        }

        public void VerileriYukle()
        {
            try
            {
                string sql = "SELECT KategoriID, KategoriAdi AS [Kategori Adı], Aciklama AS [Açıklama] FROM Kategoriler ORDER BY KategoriAdi";
                dgv.DataSource = DbHelper.GetTable(sql);
                UiHelper.HideIdColumns(dgv);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Kategoriler listelenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(row.Cells["KategoriID"].Value);
            txtKategoriAdi.Text = row.Cells["Kategori Adı"].Value?.ToString();
            txtAciklama.Text = row.Cells["Açıklama"].Value?.ToString();
        }

        private bool Dogrula()
        {
            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                MessageBox.Show("Lütfen Kategori Adı alanını doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;
            try
            {
                string sql = "INSERT INTO Kategoriler (KategoriAdi, Aciklama) VALUES (@KategoriAdi, @Aciklama)";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@KategoriAdi", txtKategoriAdi.Text.Trim()),
                    new SqlParameter("@Aciklama", string.IsNullOrWhiteSpace(txtAciklama.Text) ? (object)DBNull.Value : txtAciklama.Text.Trim()));

                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Kategori başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Kategori eklenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliId == null)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir kategori seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Dogrula()) return;

            try
            {
                string sql = "UPDATE Kategoriler SET KategoriAdi=@KategoriAdi, Aciklama=@Aciklama WHERE KategoriID=@ID";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@KategoriAdi", txtKategoriAdi.Text.Trim()),
                    new SqlParameter("@Aciklama", string.IsNullOrWhiteSpace(txtAciklama.Text) ? (object)DBNull.Value : txtAciklama.Text.Trim()),
                    new SqlParameter("@ID", _seciliId.Value));

                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Kategori güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Kategori güncellenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId == null)
            {
                MessageBox.Show("Lütfen silmek için listeden bir kategori seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili kategoriyi silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Kategoriler WHERE KategoriID=@ID", new SqlParameter("@ID", _seciliId.Value));
                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Kategori silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Kategori silinirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void FormuTemizle()
        {
            _seciliId = null;
            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            dgv.ClearSelection();
        }
    }
}
