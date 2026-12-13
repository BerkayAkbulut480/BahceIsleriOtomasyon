using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BahceIsleriOtomasyon.Helpers
{
    public static class UiHelper
    {
        public static readonly Color PrimaryGreen = Color.FromArgb(46, 125, 50);
        public static readonly Color DarkGreen = Color.FromArgb(27, 94, 32);
        public static readonly Color LightBg = Color.FromArgb(245, 248, 245);
        public static readonly Color DangerRed = Color.FromArgb(198, 40, 40);
        public static readonly Color AccentBlue = Color.FromArgb(21, 101, 192);
        public static readonly Color NeutralGray = Color.FromArgb(97, 97, 97);

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowTemplate.Height = 30;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryGreen;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 230, 201);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 248);
        }

        public static void HideIdColumns(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                bool isSiparisNo = col.Name.Equals("SiparisNo", StringComparison.OrdinalIgnoreCase) ||
                                   col.Name.Equals("Sipariş No", StringComparison.OrdinalIgnoreCase);

                if (!isSiparisNo && col.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase))
                {
                    col.Visible = false;
                }
            }
        }

        public static void BindComboBox(ComboBox cmb, DataTable dt, string displayMember, string valueMember)
        {
            cmb.DataSource = null;
            cmb.DisplayMember = displayMember;
            cmb.ValueMember = valueMember;
            cmb.DataSource = dt;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cmb.Items.Count > 0)
                cmb.SelectedIndex = 0;
        }

        public static Button CreateButton(string text, Color backColor, int width = 110, int height = 34)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Width = width,
                Height = height,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
