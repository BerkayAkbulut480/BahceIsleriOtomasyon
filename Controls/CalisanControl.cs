using System;
using System.Drawing;
using System.Windows.Forms;
using BahceIsleriOtomasyon.Data;
using BahceIsleriOtomasyon.Helpers;
using Microsoft.Data.SqlClient;

namespace BahceIsleriOtomasyon.Controls
{
    public class CalisanControl : UserControl
    {
        private TextBox txtAdSoyad, txtUnvan, txtTelefon, txtEmail;
        private DateTimePicker dtpIseGiris;
        private DataGridView dgv;
        private int? _seciliId = null;

        public CalisanControl()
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

            txtAdSoyad = AlanEkle(formPanel, "Ad Soyad *:", 20, 16, 260);
            txtUnvan = AlanEkle(formPanel, "Ünvan *:", 20, 52, 260);
            txtTelefon = AlanEkle(formPanel, "Telefon *:", 20, 88, 260);

            txtEmail = AlanEkle(formPanel, "E-Posta:", 430, 16, 260);

            var lblTarih = new Label { Text = "İşe Giriş:", Location = new Point(430, 56), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            dtpIseGiris = new DateTimePicker { Location = new Point(530, 52), Width = 260, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 9.5f) };
            formPanel.Controls.Add(lblTarih);
            formPanel.Controls.Add(dtpIseGiris);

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
                string sql = "SELECT CalisanID, AdSoyad AS [Ad Soyad], Unvan AS [Ünvan], Telefon, Email AS [E-Posta], IseGirisTarihi AS [İşe Giriş Tarihi] FROM Calisanlar ORDER BY AdSoyad";
                dgv.DataSource = DbHelper.GetTable(sql);
                UiHelper.HideIdColumns(dgv);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Çalışanlar listelenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(row.Cells["CalisanID"].Value);
            txtAdSoyad.Text = row.Cells["Ad Soyad"].Value?.ToString();
            txtUnvan.Text = row.Cells["Ünvan"].Value?.ToString();
            txtTelefon.Text = row.Cells["Telefon"].Value?.ToString();
            txtEmail.Text = row.Cells["E-Posta"].Value?.ToString();
            if (row.Cells["İşe Giriş Tarihi"].Value != DBNull.Value)
                dtpIseGiris.Value = Convert.ToDateTime(row.Cells["İşe Giriş Tarihi"].Value);
        }

        private bool Dogrula()
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtUnvan.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Lütfen yıldızlı (*) zorunlu alanları doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;
            try
            {
                string sql = "INSERT INTO Calisanlar (AdSoyad, Unvan, Telefon, Email, IseGirisTarihi) VALUES (@AdSoyad, @Unvan, @Telefon, @Email, @Tarih)";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@AdSoyad", txtAdSoyad.Text.Trim()),
                    new SqlParameter("@Unvan", txtUnvan.Text.Trim()),
                    new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
                    new SqlParameter("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()),
                    new SqlParameter("@Tarih", dtpIseGiris.Value.Date));

                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Çalışan başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Çalışan eklenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliId == null)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir çalışan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Dogrula()) return;

            try
            {
                string sql = "UPDATE Calisanlar SET AdSoyad=@AdSoyad, Unvan=@Unvan, Telefon=@Telefon, Email=@Email, IseGirisTarihi=@Tarih WHERE CalisanID=@ID";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@AdSoyad", txtAdSoyad.Text.Trim()),
                    new SqlParameter("@Unvan", txtUnvan.Text.Trim()),
                    new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
                    new SqlParameter("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()),
                    new SqlParameter("@Tarih", dtpIseGiris.Value.Date),
                    new SqlParameter("@ID", _seciliId.Value));

                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Çalışan bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Çalışan güncellenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId == null)
            {
                MessageBox.Show("Lütfen silmek için listeden bir çalışan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili çalışanı silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Calisanlar WHERE CalisanID=@ID", new SqlParameter("@ID", _seciliId.Value));
                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Çalışan silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Çalışan silinirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void FormuTemizle()
        {
            _seciliId = null;
            txtAdSoyad.Clear();
            txtUnvan.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            dtpIseGiris.Value = DateTime.Today;
            dgv.ClearSelection();
        }
    }
}
