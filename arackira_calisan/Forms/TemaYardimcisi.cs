using System.Drawing;
using System.Windows.Forms;

namespace arackira.Forms
{
    /// <summary>
    /// Tum masaustu formlari icin modern, ferah ve yuksek kontrastli tasarim sistemi.
    /// </summary>
    public static class TemaYardimcisi
    {
        public static readonly Color BgMain = Color.FromArgb(17, 24, 39);
        public static readonly Color BgCard = Color.FromArgb(31, 41, 55);
        public static readonly Color BgCardAlt = Color.FromArgb(24, 34, 48);
        public static readonly Color BgNav = Color.FromArgb(11, 15, 25);
        public static readonly Color Accent = Color.FromArgb(245, 158, 11);
        public static readonly Color TextMain = Color.FromArgb(249, 250, 251);
        public static readonly Color TextMuted = Color.FromArgb(156, 163, 175);
        public static readonly Color BorderColor = Color.FromArgb(55, 65, 81);
        public static readonly Color OkColor = Color.FromArgb(52, 211, 153);
        public static readonly Color ErrColor = Color.FromArgb(248, 113, 113);
        public static readonly Color WarnRowBg = Color.FromArgb(88, 44, 14);
        public static readonly Color BakimRowBg = Color.FromArgb(76, 29, 36);

        public static void FormuTemala(Form form)
        {
            form.BackColor = BgMain;
            form.ForeColor = TextMain;
            form.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            KontrolleriTemala(form.Controls);
        }

        public static void KontrolleriTemala(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is DataGridView dgv)
                {
                    GridTemala(dgv);
                }
                else if (c is Button btn)
                {
                    bool birincil = btn.Tag?.ToString() == "primary";
                    ButonTemala(btn, birincil);
                }
                else if (c is TextBox tb)
                {
                    tb.BackColor = BgNav;
                    tb.ForeColor = TextMain;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox cb)
                {
                    cb.BackColor = BgNav;
                    cb.ForeColor = TextMain;
                    cb.FlatStyle = FlatStyle.Flat;
                }
                else if (c is NumericUpDown nud)
                {
                    nud.BackColor = BgNav;
                    nud.ForeColor = TextMain;
                }
                else if (c is CheckBox chk)
                {
                    chk.ForeColor = TextMain;
                    chk.BackColor = Color.Transparent;
                }
                else if (c is Label lbl)
                {
                    if (lbl.ForeColor == SystemColors.ControlText || lbl.ForeColor == Color.Black)
                        lbl.ForeColor = TextMain;
                }
                else if (c is Panel pnl)
                {
                    if (pnl.BackColor == SystemColors.Control)
                        pnl.BackColor = BgCard;
                }

                if (c.HasChildren)
                    KontrolleriTemala(c.Controls);
            }
        }

        public static void ButonTemala(Button btn, bool birincil = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            if (birincil)
            {
                btn.BackColor = Accent;
                btn.ForeColor = BgNav;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(251, 191, 36);
            }
            else
            {
                btn.BackColor = BgCard;
                btn.ForeColor = TextMain;
                btn.FlatAppearance.BorderColor = BorderColor;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            }
        }

        public static void GridTemala(DataGridView dgv)
        {
            dgv.BackgroundColor = BgNav;
            dgv.GridColor = BorderColor;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.EnableHeadersVisualStyles = false;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = BgCard;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextMain;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = BgCard;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.BackColor = BgMain;
            dgv.DefaultCellStyle.ForeColor = TextMain;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 65, 85);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(251, 191, 36);
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = BgCardAlt;

            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 36;
        }
    }
}
