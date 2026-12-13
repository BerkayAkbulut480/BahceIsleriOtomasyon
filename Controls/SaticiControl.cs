using System;
using System.Drawing;
using System.Windows.Forms;
using BahceIsleriOtomasyon.Data;
using BahceIsleriOtomasyon.Helpers;
using Microsoft.Data.SqlClient;

namespace BahceIsleriOtomasyon.Controls
{
    public class SaticiControl : UserControl
    {
        private TextBox txtFirmaAdi, txtYetkili, txtTelefon, txtEmail, txtSehir;
        private DataGridView dgv;
        private int? _seciliId = null;

        public SaticiControl()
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
                Height = 170,
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            txtFirmaAdi = AlanEkle(formPanel, "Firma Adı *:", 20, 16, 260);
            txtYetkili = AlanEkle(formPanel, "Yetkili Kişi:", 20, 52, 260);
            txtTelefon = AlanEkle(formPanel, "Telefon *:", 20, 88, 260);

            txtEmail = AlanEkle(formPanel, "E-Posta:", 430, 16, 260);
            txtSehir = AlanEkle(formPanel, "Şehir:", 430, 52, 260);

            var btnEkle = UiHelper.CreateButton("Ekle", UiHelper.PrimaryGreen);
            btnEkle.Location = new Point(430, 118);
            btnEkle.Click += BtnEkle_Click;

            var btnGuncelle = UiHelper.CreateButton("Güncelle", UiHelper.AccentBlue);
            btnGuncelle.Location = new Point(550, 118);
            btnGuncelle.Click += BtnGuncelle_Click;

            var btnSil = UiHelper.CreateButton("Sil", UiHelper.DangerRed);
            btnSil.Location = new Point(670, 118);
            btnSil.Click += BtnSil_Click;

            var btnTemizle = UiHelper.CreateButton("Temizle", UiHelper.NeutralGray);
            btnTemizle.Location = new Point(790, 118);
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
            var txt = new TextBox { Location = new Point(x + 100, y), Width = width, Font = new Font("Segoe UI", 9.5f) };
            panel.Controls.Add(lbl);
            panel.Controls.Add(txt);
            return txt;
        }

        public void VerileriYukle()
        {
            try
            {
                string sql = "SELECT SaticiID, FirmaAdi AS [Firma Adı], YetkiliKisi AS [Yetkili Kişi], Telefon, Email AS [E-Posta], Sehir AS [Şehir] FROM Saticilar ORDER BY FirmaAdi";
                dgv.DataSource = DbHelper.GetTable(sql);
                UiHelper.HideIdColumns(dgv);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Satıcılar listelenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(row.Cells["SaticiID"].Value);
            txtFirmaAdi.Text = row.Cells["Firma Adı"].Value?.ToString();
            txtYetkili.Text = row.Cells["Yetkili Kişi"].Value?.ToString();
            txtTelefon.Text = row.Cells["Telefon"].Value?.ToString();
            txtEmail.Text = row.Cells["E-Posta"].Value?.ToString();
            txtSehir.Text = row.Cells["Şehir"].Value?.ToString();
        }

        private bool Dogrula()
        {
            if (string.IsNullOrWhiteSpace(txtFirmaAdi.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Lütfen Firma Adı ve Telefon alanlarını doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;
            try
            {
                string sql = "INSERT INTO Saticilar (FirmaAdi, YetkiliKisi, Telefon, Email, Sehir) VALUES (@FirmaAdi, @Yetkili, @Telefon, @Email, @Sehir)";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@FirmaAdi", txtFirmaAdi.Text.Trim()),
                    new SqlParameter("@Yetkili", string.IsNullOrWhiteSpace(txtYetkili.Text) ? (object)DBNull.Value : txtYetkili.Text.Trim()),
                    new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
                    new SqlParameter("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()),
                    new SqlParameter("@Sehir", string.IsNullOrWhiteSpace(txtSehir.Text) ? (object)DBNull.Value : txtSehir.Text.Trim()));

                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Satıcı başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Satıcı eklenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliId == null)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir satıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Dogrula()) return;

            try
            {
                string sql = "UPDATE Saticilar SET FirmaAdi=@FirmaAdi, YetkiliKisi=@Yetkili, Telefon=@Telefon, Email=@Email, Sehir=@Sehir WHERE SaticiID=@ID";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@FirmaAdi", txtFirmaAdi.Text.Trim()),
                    new SqlParameter("@Yetkili", string.IsNullOrWhiteSpace(txtYetkili.Text) ? (object)DBNull.Value : txtYetkili.Text.Trim()),
                    new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
                    new SqlParameter("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()),
                    new SqlParameter("@Sehir", string.IsNullOrWhiteSpace(txtSehir.Text) ? (object)DBNull.Value : txtSehir.Text.Trim()),
                    new SqlParameter("@ID", _seciliId.Value));

                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Satıcı bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Satıcı güncellenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId == null)
            {
                MessageBox.Show("Lütfen silmek için listeden bir satıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili satıcıyı silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Saticilar WHERE SaticiID=@ID", new SqlParameter("@ID", _seciliId.Value));
                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Satıcı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Satıcı silinirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void FormuTemizle()
        {
            _seciliId = null;
            txtFirmaAdi.Clear();
            txtYetkili.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            txtSehir.Clear();
            dgv.ClearSelection();
        }
    }
}
