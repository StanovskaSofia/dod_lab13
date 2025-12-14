using lab13;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace lab13
{
    public partial class Form1 : Form
    {
        private Dictionary<string, TSklad> Sklads;
        private TSklad MySklad;
        public static string GlStringParameter;
        private PrintDocument printDocument;
        private DataGridView gridToPrint;

        public Form1()
        {
            InitializeComponent();
            InitializeSklads();
            InitializePrinting();
        }

        private void InitializeSklads()
        {
            Sklads = new Dictionary<string, TSklad>();
            Sklads["Основний склад"] = new TSklad() { SkladName = "Основний склад" };
            Sklads["Допоміжний склад"] = new TSklad() { SkladName = "Допоміжний склад" };
            Sklads["Архівний склад"] = new TSklad() { SkladName = "Архівний склад" };
            MySklad = Sklads["Основний склад"];
        }

        private void InitializePrinting()
        {
            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadTreeView();
            InitializeCurrentSklad();
            MySklad.ReadTabFile(DGSkladSum);
        }

        private void LoadTreeView()
        {
            treeViewSklads.Nodes.Clear();

            foreach (var sklad in Sklads)
            {
                TreeNode skladNode = new TreeNode(sklad.Key);
                skladNode.Tag = sklad.Key;

                TreeNode groupsNode = new TreeNode("Групи товарів");
                skladNode.Nodes.Add(groupsNode);

                treeViewSklads.Nodes.Add(skladNode);
            }

            treeViewSklads.ExpandAll();
        }

        private void InitializeCurrentSklad()
        {
            DGSklad.DataSource = MySklad.SkladView;

            MySklad.CreateDovGrupa();
            MySklad.CreateDovPostach();
            MySklad.CreateDovOdVym();

            MySklad.AddComboGrupa(DGSklad);
            MySklad.AddComboPostach(DGSklad);
            MySklad.AddComboOdVym(DGSklad);

            CBGrupa.Items.Clear();
            foreach (DataRow r in MySklad.DovGrupa.Rows)
            {
                CBGrupa.Items.Add(r["Група"]);
            }

            CBPostach.Items.Clear();
            foreach (DataRow r in MySklad.DovPostach.Rows)
            {
                CBPostach.Items.Add(r["Постачальник"]);
            }

            CBOdVym.Items.Clear();
            foreach (DataRow r in MySklad.DovOdVym.Rows)
            {
                CBOdVym.Items.Add(r["Од_виміру"]);
            }

            this.Text = "Склад - " + MySklad.SkladName;
        }

        private void BAddRowToTable_Click(object sender, EventArgs e)
        {
            try
            {
                decimal pKilkist = Convert.ToDecimal(TBKilkist.Text);
                decimal pPcina = Convert.ToDecimal(TBCina.Text);

                MySklad.TSkladAddRow(CBGrupa.Text, TBNazva.Text, TBVyrobnyk.Text,
                                    CBPostach.Text, CBOdVym.Text, pKilkist, pPcina);
                MySklad.SetSumy(DGSkladSum);

                CBGrupa.Text = "";
                TBNazva.Text = "";
                TBVyrobnyk.Text = "";
                CBPostach.Text = "";
                CBOdVym.Text = "";
                TBKilkist.Text = "";
                TBCina.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка введення даних: " + ex.Message);
            }
        }

        private void DGSklad_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            int i, j;
            decimal vart, kilk, cin;
            i = e.RowIndex;
            j = e.ColumnIndex;
            if (i < 0) return;
            if (j < 0) return;

            if ((DGSklad.Columns[j].Name == "Кількість") || (DGSklad.Columns[j].Name == "Ціна"))
            {
                try
                {
                    cin = (decimal)DGSklad.Rows[i].Cells["Ціна"].Value;
                    kilk = (decimal)DGSklad.Rows[i].Cells["Кількість"].Value;
                    vart = kilk * cin;
                    DGSklad.Rows[i].Cells["Вартість"].Value = vart;
                }
                catch { }
            }
            MySklad.SetSumy(DGSkladSum);
        }

        private void DGSklad_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            decimal cin;

            if (DGSklad.Columns[e.ColumnIndex].Name == "Ціна")
            {
                if (DGSklad.Rows[e.RowIndex].IsNewRow)
                {
                    return;
                }

                if (!decimal.TryParse(e.FormattedValue.ToString(), out cin))
                {
                    MessageBox.Show("Введіть, будь ласка, числове значення у поле ціни.");
                    e.Cancel = true;
                }
            }

            if (DGSklad.Columns[e.ColumnIndex].Name == "Кількість")
            {
                if (DGSklad.Rows[e.RowIndex].IsNewRow) { return; }

                if (!decimal.TryParse(e.FormattedValue.ToString(), out cin))
                {
                    MessageBox.Show("Введіть, будь ласка, числове значення у поле кількості.");
                    e.Cancel = true;
                }
            }
        }

        private void treeViewSklads_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag != null)
            {
                string skladName = e.Node.Tag.ToString();
                if (Sklads.ContainsKey(skladName))
                {
                    MySklad = Sklads[skladName];
                    DGSklad.DataSource = null;
                    InitializeCurrentSklad();
                }
            }
        }
        private void записатиТаблицюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MySklad.ZapTabFile();
            MessageBox.Show("Таблиця записана");
        }

        private void зчитатиТаблицюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MySklad.ReadTabFile(DGSkladSum);
        }
        private void встановитиФільтрToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FiltrDialog = new FServ();
            FiltrDialog.Text = "Введіть критерій фільтрування - наприклад: Група = 'Книги' AND Ціна < 70";
            GlStringParameter = MySklad.FiltrCriteria;
            FiltrDialog.ShowDialog();
            MySklad.TSkladValFiltr(GlStringParameter, DGSklad);
        }

        private void знятиФільтрToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlStringParameter = "";
            MySklad.TSkladValFiltr(GlStringParameter, DGSklad);
        }

        private void встановитиКритерійСортуванняToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form SortDialog = new FServ();
            SortDialog.Text = "Введіть критерій сортування - наприклад: Виробник, Ціна DESC";
            GlStringParameter = MySklad.SortCriteria;
            SortDialog.ShowDialog();
            MySklad.TSkladValSort(GlStringParameter, DGSklad, DGSkladSum);
        }

        private void сортуватиПоГрупіToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlStringParameter = "Група, Назва";
            MySklad.TSkladValSort(GlStringParameter, DGSklad, DGSkladSum);
        }
        private void пошукПоНазвіToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form SeekDialog = new FServ();
            SeekDialog.Text = "Введіть назву:";
            GlStringParameter = "";
            SeekDialog.ShowDialog();
            MySklad.SeekNazva(GlStringParameter, DGSklad);
        }
        private void редагуватиГрупиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditDictionary(MySklad.DovGrupa, "Редагування довідника груп", "Група");
        }

        private void редагуватиПостачальниківToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditDictionary(MySklad.DovPostach, "Редагування довідника постачальників", "Постачальник");
        }

        private void редагуватиОдиниціВимируToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditDictionary(MySklad.DovOdVym, "Редагування довідника одиниць виміру", "Од_виміру");
        }

        private void EditDictionary(DataTable table, string title, string columnName)
        {
            Form editForm = new Form();
            editForm.Text = title;
            editForm.Width = 400;
            editForm.Height = 400;
            editForm.StartPosition = FormStartPosition.CenterParent;

            DataGridView dgv = new DataGridView();
            dgv.Dock = DockStyle.Fill;
            dgv.DataSource = table;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Panel panel = new Panel();
            panel.Dock = DockStyle.Bottom;
            panel.Height = 50;

            Button btnClose = new Button();
            btnClose.Text = "Закрити";
            btnClose.Width = 100;
            btnClose.Location = new Point(140, 10);
            btnClose.Click += (s, ev) =>
            {
                editForm.Close();
                RefreshComboBoxes();
                DGSklad.DataSource = null;
                InitializeCurrentSklad();
            };

            panel.Controls.Add(btnClose);
            editForm.Controls.Add(dgv);
            editForm.Controls.Add(panel);

            editForm.ShowDialog();
        }

        private void RefreshComboBoxes()
        {
            CBGrupa.Items.Clear();
            foreach (DataRow r in MySklad.DovGrupa.Rows)
            {
                CBGrupa.Items.Add(r["Група"]);
            }

            CBPostach.Items.Clear();
            foreach (DataRow r in MySklad.DovPostach.Rows)
            {
                CBPostach.Items.Add(r["Постачальник"]);
            }

            CBOdVym.Items.Clear();
            foreach (DataRow r in MySklad.DovOdVym.Rows)
            {
                CBOdVym.Items.Add(r["Од_виміру"]);
            }
        }
        private void друкToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gridToPrint = DGSklad;
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDocument;
            preview.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font normalFont = new Font("Arial", 10);
            Brush brush = Brushes.Black;

            int y = 50;
            e.Graphics.DrawString("Звіт по складу: " + MySklad.SkladName,
                                headerFont, brush, 50, y);
            y += 50;

            e.Graphics.DrawString("Дата: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                                normalFont, brush, 50, y);
            y += 40;

            foreach (DataGridViewRow row in gridToPrint.Rows)
            {
                if (!row.IsNewRow)
                {
                    string line = "";
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value != null)
                            line += cell.Value.ToString() + " | ";
                    }
                    e.Graphics.DrawString(line, normalFont, brush, 50, y);
                    y += 20;

                    if (y > e.PageBounds.Height - 100)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }
            }
            e.HasMorePages = false;
        }

        private void статистикаПоГрупамToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowStatistics(MySklad.GetStatisticsByGroup(), "Статистика по групам товарів");
        }

        private void статистикаПоПостачальникамToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowStatistics(MySklad.GetStatisticsBySupplier(), "Статистика по постачальникам");
        }

        private void ShowStatistics(DataTable stat, string title)
        {
            Form statForm = new Form();
            statForm.Text = title;
            statForm.Width = 700;
            statForm.Height = 400;
            statForm.StartPosition = FormStartPosition.CenterParent;

            DataGridView dgv = new DataGridView();
            dgv.Dock = DockStyle.Fill;
            dgv.DataSource = stat;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ReadOnly = true;

            statForm.Controls.Add(dgv);
            statForm.ShowDialog();
        }
        private void toolStripButtonSave_Click(object sender, EventArgs e)
        {
            записатиТаблицюToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonOpen_Click(object sender, EventArgs e)
        {
            зчитатиТаблицюToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonPrint_Click(object sender, EventArgs e)
        {
            друкToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonFilter_Click(object sender, EventArgs e)
        {
            встановитиФільтрToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonSearch_Click(object sender, EventArgs e)
        {
            пошукПоНазвіToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonStats_Click(object sender, EventArgs e)
        {
            статистикаПоГрупамToolStripMenuItem_Click(sender, e);
        }

    }
}