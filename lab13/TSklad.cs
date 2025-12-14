using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace lab13
{
    public class TSklad
    {
        public DataTable TabSklad = new DataTable();
        public DataView SkladView;
        public string FiltrCriteria = "";
        public string SortCriteria = "";
        public DataGridViewComboBoxColumn cGrupaCB;
        public DataTable DovGrupa = new DataTable();
        public DataTable DovPostach = new DataTable();
        public DataTable DovOdVym = new DataTable();
        public string SkladName = "Основний склад";

        public TSklad()
        {
            DataColumn cNpp = new DataColumn("N_пп");
            DataColumn cNameGroup = new DataColumn("Група");
            DataColumn cNameProduct = new DataColumn("Назва");
            DataColumn cProduser = new DataColumn("Виробник");
            DataColumn cPostach = new DataColumn("Постачальник");
            DataColumn cOdVym = new DataColumn("Од_виміру");
            DataColumn cCount = new DataColumn("Кількість");
            DataColumn cPrise = new DataColumn("Ціна");
            DataColumn cVartist = new DataColumn("Вартість");

            cNpp.DataType = System.Type.GetType("System.Int32");
            cNameGroup.DataType = System.Type.GetType("System.String");
            cNameProduct.DataType = System.Type.GetType("System.String");
            cProduser.DataType = System.Type.GetType("System.String");
            cPostach.DataType = System.Type.GetType("System.String");
            cOdVym.DataType = System.Type.GetType("System.String");
            cCount.DataType = System.Type.GetType("System.Decimal");
            cPrise.DataType = System.Type.GetType("System.Decimal");
            cVartist.DataType = System.Type.GetType("System.Decimal");

            TabSklad.Columns.Add(cNpp);
            TabSklad.Columns.Add(cNameGroup);
            TabSklad.Columns.Add(cNameProduct);
            TabSklad.Columns.Add(cProduser);
            TabSklad.Columns.Add(cPostach);
            TabSklad.Columns.Add(cOdVym);
            TabSklad.Columns.Add(cPrise);
            TabSklad.Columns.Add(cCount);
            TabSklad.Columns.Add(cVartist);

            SkladView = new DataView(TabSklad);
        }

        public void TSkladAddRow(string pNameGroup, string pNameProduct, string pProduser,
                                 string pPostach, string pOdVym, decimal pCount, decimal pPrise)
        {
            DataRow rowSklad = TabSklad.NewRow();
            rowSklad["N_пп"] = TabSklad.Rows.Count + 1;
            rowSklad["Група"] = pNameGroup;
            rowSklad["Назва"] = pNameProduct;
            rowSklad["Виробник"] = pProduser;
            rowSklad["Постачальник"] = pPostach;
            rowSklad["Од_виміру"] = pOdVym;
            rowSklad["Кількість"] = pCount;
            rowSklad["Ціна"] = pPrise;
            rowSklad["Вартість"] = pCount * pPrise;
            TabSklad.Rows.Add(rowSklad);
        }

        public void ColumnPropSet(DataGridView DGV)
        {
            if (DGV.Columns.Contains("N_пп"))
                DGV.Columns["N_пп"].HeaderText = "№ п/п";
            if (DGV.Columns.Contains("Група"))
                DGV.Columns["Група"].HeaderText = "Група";
            if (DGV.Columns.Contains("Назва"))
                DGV.Columns["Назва"].HeaderText = "Назва";
            if (DGV.Columns.Contains("Виробник"))
                DGV.Columns["Виробник"].HeaderText = "Виробник";
            if (DGV.Columns.Contains("Постачальник"))
                DGV.Columns["Постачальник"].HeaderText = "Постачальник";
            if (DGV.Columns.Contains("Од_виміру"))
                DGV.Columns["Од_виміру"].HeaderText = "Од. виміру";
            if (DGV.Columns.Contains("Кількість"))
                DGV.Columns["Кількість"].HeaderText = "Кількість";
            if (DGV.Columns.Contains("Ціна"))
                DGV.Columns["Ціна"].HeaderText = "Ціна";
            if (DGV.Columns.Contains("Вартість"))
                DGV.Columns["Вартість"].HeaderText = "Вартість";
        }

        public void ZapTabFile()
        {
            string sNameFile, textRow;
            string sdir = AppDomain.CurrentDomain.BaseDirectory;
            sNameFile = sdir + @"\FTabSklad_" + SkladName.Replace(" ", "_") + ".txt";

            try
            {
                if (File.Exists(sNameFile))
                {
                    File.Delete(sNameFile);
                }

                using (StreamWriter sw = new StreamWriter(sNameFile))
                {
                    foreach (DataRow rr in TabSklad.Rows)
                    {
                        textRow = rr["Група"] + ";" + rr["Назва"] + ";" + rr["Виробник"] + ";" +
                                rr["Постачальник"] + ";" + rr["Од_виміру"] + ";" +
                                Convert.ToString(rr["Кількість"]) + ";" + Convert.ToString(rr["Ціна"]);
                        sw.WriteLine(textRow);
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Таблиця не записана: " + e.Message);
            }
        }

        public void ReadTabFile(DataGridView DGS)
        {
            string sNameFile, textRow;
            string pGrupa, pNazva, pVyrobnyk, pPostach, pOdVym, sKilkist, sCina;
            decimal pKilkist;
            decimal PCina;
            int i, ip;

            TabSklad.Rows.Clear();
            string sdir = Directory.GetCurrentDirectory();
            sNameFile = sdir + @"\FTabSklad_" + SkladName.Replace(" ", "_") + ".txt";

            if (!File.Exists(sNameFile))
            {
                MessageBox.Show("Файл не знайдено");
                return;
            }

            try
            {
                using (StreamReader sr = new StreamReader(sNameFile))
                {
                    while (sr.Peek() >= 0)
                    {
                        pGrupa = ""; pNazva = ""; pVyrobnyk = ""; pPostach = "";
                        pOdVym = ""; sKilkist = ""; sCina = "";
                        textRow = sr.ReadLine();

                        string[] fields = textRow.Split(';');
                        if (fields.Length >= 7)
                        {
                            pGrupa = fields[0];
                            pNazva = fields[1];
                            pVyrobnyk = fields[2];
                            pPostach = fields[3];
                            pOdVym = fields[4];
                            pKilkist = Convert.ToDecimal(fields[5]);
                            PCina = Convert.ToDecimal(fields[6]);

                            TSkladAddRow(pGrupa, pNazva, pVyrobnyk, pPostach, pOdVym, pKilkist, PCina);
                        }
                    }
                }
                SetSumy(DGS);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка читання файлу: " + ex.Message);
            }
        }

        public void TSkladValFiltr(String PFilter, DataGridView DGV)
        {
            try
            {
                SkladView.RowFilter = PFilter;
                FiltrCriteria = PFilter;
                DGV.DataSource = SkladView;
            }
            catch
            {
                MessageBox.Show("Введений Вами Фільтр не правильний");
                return;
            }
        }

        public void TSkladValSort(String PSort, DataGridView DGV, DataGridView DGVSum)
        {
            try
            {
                SkladView.Sort = PSort;
                SortCriteria = PSort;
                DGV.DataSource = SkladView;
                DGV.Refresh();
            }
            catch
            {
                MessageBox.Show("Введений Вами критерій сортування не правильний");
                return;
            }
        }

        public void SeekNazva(string sNazva, DataGridView DGV)
        {
            int nn = -5;
            for (int i = 0; i < DGV.Rows.Count; i++)
            {
                if (DGV.Rows[i].Cells["Назва"].Value != null &&
                    (string)DGV.Rows[i].Cells["Назва"].Value == sNazva)
                {
                    nn = i;
                    break;
                }
            }

            if (nn >= 0)
            {
                DGV.FirstDisplayedCell = DGV.Rows[nn].Cells["Назва"];
                DGV.Rows[nn].Selected = true;
                DGV.CurrentCell = DGV.Rows[nn].Cells["Назва"];
            }
            else
            {
                MessageBox.Show("Значення не знайдено");
            }
        }

        public void SetSumy(DataGridView DGV)
        {
            string sGrupa, ssort;
            decimal DSuma;
            int i;
            DataTable TabSkladSum = new DataTable();

            DataColumn cNameGroupS = new DataColumn("Група");
            DataColumn cVartistS = new DataColumn("Вартість");

            cNameGroupS.DataType = System.Type.GetType("System.String");
            cVartistS.DataType = System.Type.GetType("System.Decimal");

            TabSkladSum.Columns.Add(cNameGroupS);
            TabSkladSum.Columns.Add(cVartistS);

            ssort = SkladView.Sort;
            SkladView.Sort = "Група";

            i = 0;
            while (i < SkladView.Count)
            {
                sGrupa = (string)SkladView[i]["Група"];
                DSuma = 0.0M;

                while ((i < SkladView.Count) && (sGrupa == (string)SkladView[i]["Група"]))
                {
                    try
                    {
                        DSuma = DSuma + (decimal)SkladView[i]["Вартість"];
                    }
                    catch
                    {
                        SkladView[i]["Вартість"] = 0M;
                    }
                    i = i + 1;
                    if (i == SkladView.Count) { break; }
                }

                DataRow rowSkladSum = TabSkladSum.NewRow();
                rowSkladSum["Група"] = sGrupa;
                rowSkladSum["Вартість"] = DSuma;
                TabSkladSum.Rows.Add(rowSkladSum);
            }

            DGV.DataSource = TabSkladSum;
            SkladView.Sort = SortCriteria;
        }

        public void CreateDovGrupa()
        {
            if (!DovGrupa.Columns.Contains("Група"))
            {
                DataColumn cNameGroup = new DataColumn("Група");
                cNameGroup.DataType = typeof(string);
                DovGrupa.Columns.Add(cNameGroup);
            }

            if (DovGrupa.Rows.Count > 0) return;

            string[] groups = { "Книги", "CD", "DVD", "Мобілки", "Плеєри",
                        "Аксессуари", "Дисплеї", "Корпуси", "Блоки живлення", "Клавіатури" };

            foreach (string group in groups)
            {
                DataRow row = DovGrupa.NewRow();
                row["Група"] = group;
                DovGrupa.Rows.Add(row);
            }
        }

        public void CreateDovPostach()
        {
            if (!DovPostach.Columns.Contains("Постачальник"))
            {
                DataColumn cNamePostach = new DataColumn("Постачальник");
                cNamePostach.DataType = typeof(string);
                DovPostach.Columns.Add(cNamePostach);
            }

            if (DovPostach.Rows.Count > 0) return;

            string[] postach = { "ТОВ 'Електроніка'", "ПП 'Техносвіт'", "ТОВ 'Компютерія'",
                         "ПАТ 'Мегатрейд'", "ТОВ 'Цифровий світ'", "ПП 'Техноплюс'" };

            foreach (string p in postach)
            {
                DataRow row = DovPostach.NewRow();
                row["Постачальник"] = p;
                DovPostach.Rows.Add(row);
            }
        }


        public void CreateDovOdVym()
        {
            if (!DovOdVym.Columns.Contains("Од_виміру"))
            {
                DataColumn cOdVym = new DataColumn("Од_виміру");
                cOdVym.DataType = typeof(string);
                DovOdVym.Columns.Add(cOdVym);
            }

            if (DovOdVym.Rows.Count > 0) return;

            string[] odVym = { "шт", "кг", "г", "л", "м", "компл", "упак", "короб" };

            foreach (string od in odVym)
            {
                DataRow row = DovOdVym.NewRow();
                row["Од_виміру"] = od;
                DovOdVym.Rows.Add(row);
            }
        }
        public void AddComboGrupa(DataGridView DGV)
        {
            DataGridViewComboBoxColumn cGrupaCB = new DataGridViewComboBoxColumn();
            cGrupaCB.DataPropertyName = "Група";
            cGrupaCB.Name = "cNameGroupComb";
            cGrupaCB.HeaderText = "Група";
            cGrupaCB.DropDownWidth = 200;
            cGrupaCB.Width = 120;
            cGrupaCB.MaxDropDownItems = 7;
            cGrupaCB.FlatStyle = FlatStyle.Flat;
            cGrupaCB.ValueType = System.Type.GetType("System.String");

            foreach (DataRow r in DovGrupa.Rows)
            {
                cGrupaCB.Items.Add(r["Група"]);
            }

            DGV.Columns.Add(cGrupaCB);

            foreach (DataGridViewRow rrr in DGV.Rows)
            {
                if (rrr.Cells["Група"].Value != null)
                {
                    rrr.Cells["cNameGroupComb"].Value = rrr.Cells["Група"].Value;
                }
            }

            DGV.Columns.Remove("Група");
            DGV.Columns["cNameGroupComb"].Name = "Група";
            DGV.Columns["Група"].DisplayIndex = 1;
            DGV.Refresh();
        }

        public void AddComboPostach(DataGridView DGV)
        {
            DataGridViewComboBoxColumn cPostachCB = new DataGridViewComboBoxColumn();
            cPostachCB.DataPropertyName = "Постачальник";
            cPostachCB.Name = "cPostachComb";
            cPostachCB.HeaderText = "Постачальник";
            cPostachCB.DropDownWidth = 200;
            cPostachCB.Width = 150;
            cPostachCB.MaxDropDownItems = 7;
            cPostachCB.FlatStyle = FlatStyle.Flat;
            cPostachCB.ValueType = System.Type.GetType("System.String");

            foreach (DataRow r in DovPostach.Rows)
            {
                cPostachCB.Items.Add(r["Постачальник"]);
            }

            DGV.Columns.Add(cPostachCB);

            foreach (DataGridViewRow rrr in DGV.Rows)
            {
                if (rrr.Cells["Постачальник"].Value != null)
                {
                    rrr.Cells["cPostachComb"].Value = rrr.Cells["Постачальник"].Value;
                }
            }

            DGV.Columns.Remove("Постачальник");
            DGV.Columns["cPostachComb"].Name = "Постачальник";
            DGV.Columns["Постачальник"].DisplayIndex = 4;
            DGV.Refresh();
        }

        public void AddComboOdVym(DataGridView DGV)
        {
            DataGridViewComboBoxColumn cOdVymCB = new DataGridViewComboBoxColumn();
            cOdVymCB.DataPropertyName = "Од_виміру";
            cOdVymCB.Name = "cOdVymComb";
            cOdVymCB.HeaderText = "Од. виміру";
            cOdVymCB.DropDownWidth = 100;
            cOdVymCB.Width = 80;
            cOdVymCB.MaxDropDownItems = 10;
            cOdVymCB.FlatStyle = FlatStyle.Flat;
            cOdVymCB.ValueType = System.Type.GetType("System.String");

            foreach (DataRow r in DovOdVym.Rows)
            {
                cOdVymCB.Items.Add(r["Од_виміру"]);
            }

            DGV.Columns.Add(cOdVymCB);

            foreach (DataGridViewRow rrr in DGV.Rows)
            {
                if (rrr.Cells["Од_виміру"].Value != null)
                {
                    rrr.Cells["cOdVymComb"].Value = rrr.Cells["Од_виміру"].Value;
                }
            }

            DGV.Columns.Remove("Од_виміру");
            DGV.Columns["cOdVymComb"].Name = "Од_виміру";
            DGV.Columns["Од_виміру"].DisplayIndex = 5;
            DGV.Refresh();
        }

        public DataTable GetStatisticsByGroup()
        {
            DataTable stat = new DataTable();
            stat.Columns.Add("Група", typeof(string));
            stat.Columns.Add("Кількість_позицій", typeof(int));
            stat.Columns.Add("Загальна_кількість", typeof(decimal));
            stat.Columns.Add("Загальна_вартість", typeof(decimal));
            stat.Columns.Add("Середня_ціна", typeof(decimal));

            var groups = TabSklad.AsEnumerable()
                .GroupBy(r => r.Field<string>("Група"))
                .Select(g => new
                {
                    Група = g.Key,
                    Кількість = g.Count(),
                    ЗагКількість = g.Sum(r => r.Field<decimal>("Кількість")),
                    ЗагВартість = g.Sum(r => r.Field<decimal>("Вартість")),
                    СерЦіна = g.Average(r => r.Field<decimal>("Ціна"))
                });

            foreach (var g in groups)
            {
                stat.Rows.Add(g.Група, g.Кількість, g.ЗагКількість, g.ЗагВартість, g.СерЦіна);
            }

            return stat;
        }

        public DataTable GetStatisticsBySupplier()
        {
            DataTable stat = new DataTable();
            stat.Columns.Add("Постачальник", typeof(string));
            stat.Columns.Add("Кількість_позицій", typeof(int));
            stat.Columns.Add("Загальна_вартість", typeof(decimal));

            var suppliers = TabSklad.AsEnumerable()
                .GroupBy(r => r.Field<string>("Постачальник"))
                .Select(g => new
                {
                    Постачальник = g.Key,
                    Кількість = g.Count(),
                    ЗагВартість = g.Sum(r => r.Field<decimal>("Вартість"))
                });

            foreach (var s in suppliers)
            {
                stat.Rows.Add(s.Постачальник, s.Кількість, s.ЗагВартість);
            }

            return stat;
        }
    }
}