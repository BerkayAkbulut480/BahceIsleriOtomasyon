using System;
using System.Drawing;
using System.Windows.Forms;
using BahceIsleriOtomasyon.Data;
using BahceIsleriOtomasyon.Helpers;
using Microsoft.Data.SqlClient;

namespace BahceIsleriOtomasyon.Controls
{
    public class NakliyeciControl : UserControl
    {
        private TextBox txtFirmaAdi, txtTelefon, txtBolge;
        private DataGridView dgv;
        private int? _seciliId = null;

        public NakliyeciControl()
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
                Height = 145,
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            txtFirmaAdi = AlanEkle(formPanel, "Firma Adı *:", 20, 18, 280);
            txtTelefon = AlanEkle(formPanel, "Telefon *:", 20, 56, 280);
            txtBolge = AlanEkle(formPanel, "Hizmet Bölgesi:", 440, 18, 300);

            var btnEkle = UiHelper.CreateButton("Ekle", UiHelper.PrimaryGreen);
            btnEkle.Location = new Point(440, 88);
            btnEkle.Click += BtnEkle_Click;

            var btnGuncelle = UiHelper.CreateButton("Güncelle", UiHelper.AccentBlue);
            btnGuncelle.Location = new Point(560, 88);
            btnGuncelle.Click += BtnGuncelle_Click;

            var btnSil = UiHelper.CreateButton("Sil", UiHelper.DangerRed);
            btnSil.Location = new Point(680, 88);
            btnSil.Click += BtnSil_Click;

            var btnTemizle = UiHelper.CreateButton("Temizle", UiHelper.NeutralGray);
            btnTemizle.Location = new Point(800, 88);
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
            var txt = new TextBox { Location = new Point(x + 115, y), Width = width, Font = new Font("Segoe UI", 9.5f) };
            panel.Controls.Add(lbl);
            panel.Controls.Add(txt);
            return txt;
        }

        public void VerileriYukle()
        {
            try
            {
                string sql = "SELECT NakliyeciID, FirmaAdi AS [Firma Adı], Telefon, Bolge AS [Hizmet Bölgesi] FROM Nakliyeciler ORDER BY FirmaAdi";
                dgv.DataSource = DbHelper.GetTable(sql);
                UiHelper.HideIdColumns(dgv);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Nakliyeciler listelenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(row.Cells["NakliyeciID"].Value);
            txtFirmaAdi.Text = row.Cells["Firma Adı"].Value?.ToString();
            txtTelefon.Text = row.Cells["Telefon"].Value?.ToString();
            txtBolge.Text = row.Cells["Hizmet Bölgesi"].Value?.ToString();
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
                string sql = "INSERT INTO Nakliyeciler (FirmaAdi, Telefon, Bolge) VALUES (@FirmaAdi, @Telefon, @Bolge)";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@FirmaAdi", txtFirmaAdi.Text.Trim()),
                    new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
                    new SqlParameter("@Bolge", string.IsNullOrWhiteSpace(txtBolge.Text) ? (object)DBNull.Value : txtBolge.Text.Trim()));

                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Nakliyeci başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Nakliyeci eklenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliId == null)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir nakliyeci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Dogrula()) return;

            try
            {
                string sql = "UPDATE Nakliyeciler SET FirmaAdi=@FirmaAdi, Telefon=@Telefon, Bolge=@Bolge WHERE NakliyeciID=@ID";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@FirmaAdi", txtFirmaAdi.Text.Trim()),
                    new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
                    new SqlParameter("@Bolge", string.IsNullOrWhiteSpace(txtBolge.Text) ? (object)DBNull.Value : txtBolge.Text.Trim()),
                    new SqlParameter("@ID", _seciliId.Value));

                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Nakliyeci bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Nakliyeci güncellenirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId == null)
            {
                MessageBox.Show("Lütfen silmek için listeden bir nakliyeci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili nakliyeciyi silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Nakliyeciler WHERE NakliyeciID=@ID", new SqlParameter("@ID", _seciliId.Value));
                VerileriYukle();
                FormuTemizle();
                MessageBox.Show("Nakliyeci silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { DbHelper.HandleSqlException(ex, "Nakliyeci silinirken"); }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void FormuTemizle()
        {
            _seciliId = null;
            txtFirmaAdi.Clear();
            txtTelefon.Clear();
            txtBolge.Clear();
            dgv.ClearSelection();
        }
    }
}
