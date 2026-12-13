using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BahceIsleriOtomasyon.Data;
using BahceIsleriOtomasyon.Helpers;
using Microsoft.Data.SqlClient;

namespace BahceIsleriOtomasyon.Controls
{
    public class DashboardControl : UserControl
    {
        private TextBox txtMusteriAra;
        private Button btnYenile;
        private Label lblOzet;
        private DataGridView dgvDashboard;
        private DataTable _dtDashboard;

        public DashboardControl()
        {
            InitializeLayout();
            VerileriYukle();
        }

        private void InitializeLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = UiHelper.LightBg;
            Padding = new Padding(12);

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            var lblAra = new Label
            {
                Text = "Müşteri Adına Göre Ara:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = UiHelper.DarkGreen,
                Location = new Point(15, 22)
            };

            txtMusteriAra = new TextBox
            {
                Location = new Point(195, 19),
                Width = 260,
                Font = new Font("Segoe UI", 10.5f)
            };
            txtMusteriAra.TextChanged += TxtMusteriAra_TextChanged;

            btnYenile = UiHelper.CreateButton("Yenile", UiHelper.PrimaryGreen, 95, 32);
            btnYenile.Location = new Point(470, 17);
            btnYenile.Click += (s, e) => VerileriYukle();

            lblOzet = new Label
            {
                Text = "Toplam Kayıt: 0 | Genel Ciro: 0,00 ₺",
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = UiHelper.DarkGreen,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(620, 22)
            };

            topPanel.Controls.Add(lblAra);
            topPanel.Controls.Add(txtMusteriAra);
            topPanel.Controls.Add(btnYenile);
            topPanel.Controls.Add(lblOzet);

            var gridPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 0, 0)
            };

            dgvDashboard = new DataGridView { Dock = DockStyle.Fill };
            UiHelper.StyleGrid(dgvDashboard);
            gridPanel.Controls.Add(dgvDashboard);

            Controls.Add(gridPanel);
            Controls.Add(topPanel);
        }

        public void VerileriYukle()
        {
            try
            {
                string sql = "SELECT * FROM vw_GenisletilmisSatisTablosu ORDER BY [Sipariş No] DESC";
                _dtDashboard = DbHelper.GetTable(sql);
                dgvDashboard.DataSource = _dtDashboard;

                UiHelper.HideIdColumns(dgvDashboard);

                if (dgvDashboard.Columns.Contains("Birim Fiyat"))
                    dgvDashboard.Columns["Birim Fiyat"].DefaultCellStyle.Format = "C2";

                if (dgvDashboard.Columns.Contains("Toplam Tutar"))
                    dgvDashboard.Columns["Toplam Tutar"].DefaultCellStyle.Format = "C2";

                Filtrele();
            }
            catch (SqlException ex)
            {
                DbHelper.HandleSqlException(ex, "Dashboard verileri yüklenirken");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtMusteriAra_TextChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void Filtrele()
        {
            if (_dtDashboard == null) return;

            string aranan = txtMusteriAra.Text.Trim().Replace("'", "''");
            _dtDashboard.DefaultView.RowFilter = string.IsNullOrEmpty(aranan)
                ? string.Empty
                : $"[Müşteri Adı] LIKE '%{aranan}%'";

            OzetiGuncelle();
        }

        private void OzetiGuncelle()
        {
            if (_dtDashboard == null) return;

            DataView view = _dtDashboard.DefaultView;
            decimal toplamCiro = 0;

            foreach (DataRowView row in view)
            {
                if (row["Toplam Tutar"] != DBNull.Value)
                    toplamCiro += Convert.ToDecimal(row["Toplam Tutar"]);
            }

            lblOzet.Text = $"Gösterilen Kalem: {view.Count}   |   Toplam Ciro: {toplamCiro:C2}";
        }
    }
}
