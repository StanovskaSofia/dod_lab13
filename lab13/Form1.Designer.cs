namespace lab13
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            splitContainer1 = new SplitContainer();
            splitContainer2 = new SplitContainer();
            treeViewSklads = new TreeView();
            DGSklad = new DataGridView();
            panel1 = new Panel();
            CBOdVym = new ComboBox();
            CBPostach = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            BAddRowToTable = new Button();
            TBCina = new TextBox();
            TBKilkist = new TextBox();
            TBVyrobnyk = new TextBox();
            TBNazva = new TextBox();
            CBGrupa = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            DGSkladSum = new DataGridView();
            toolStrip1 = new ToolStrip();
            toolStripButtonSave = new ToolStripButton();
            toolStripButtonOpen = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButtonPrint = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripButtonFilter = new ToolStripButton();
            toolStripButtonSearch = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            toolStripButtonStats = new ToolStripButton();
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            записатиТаблицюToolStripMenuItem = new ToolStripMenuItem();
            зчитатиТаблицюToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            друкToolStripMenuItem = new ToolStripMenuItem();
            фільтруватиToolStripMenuItem = new ToolStripMenuItem();
            встановитиФільтрToolStripMenuItem = new ToolStripMenuItem();
            знятиФільтрToolStripMenuItem = new ToolStripMenuItem();
            сортуватиToolStripMenuItem = new ToolStripMenuItem();
            встановитиКритерійСортуванняToolStripMenuItem = new ToolStripMenuItem();
            сортуватиПоГрупіToolStripMenuItem = new ToolStripMenuItem();
            пошукToolStripMenuItem = new ToolStripMenuItem();
            пошукПоНазвіToolStripMenuItem = new ToolStripMenuItem();
            довідникиToolStripMenuItem = new ToolStripMenuItem();
            редагуватиГрупиToolStripMenuItem = new ToolStripMenuItem();
            редагуватиПостачальниківToolStripMenuItem = new ToolStripMenuItem();
            редагуватиОдиниціВимируToolStripMenuItem = new ToolStripMenuItem();
            статистикаToolStripMenuItem = new ToolStripMenuItem();
            статистикаПоГрупамToolStripMenuItem = new ToolStripMenuItem();
            статистикаПоПостачальникамToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGSklad).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGSkladSum).BeginInit();
            toolStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();

            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 57);
            splitContainer1.Margin = new Padding(4, 5, 4, 5);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;

            splitContainer1.Panel1.Controls.Add(splitContainer2);

            splitContainer1.Panel2.Controls.Add(DGSkladSum);
            splitContainer1.Size = new Size(1789, 960);
            splitContainer1.SplitterDistance = 671;
            splitContainer1.SplitterWidth = 6;
            splitContainer1.TabIndex = 0;

            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Margin = new Padding(4, 5, 4, 5);
            splitContainer2.Name = "splitContainer2";

            splitContainer2.Panel1.Controls.Add(treeViewSklads);

            splitContainer2.Panel2.Controls.Add(DGSklad);
            splitContainer2.Panel2.Controls.Add(panel1);
            splitContainer2.Size = new Size(1789, 671);
            splitContainer2.SplitterDistance = 302;
            splitContainer2.SplitterWidth = 5;
            splitContainer2.TabIndex = 0;

            treeViewSklads.Dock = DockStyle.Fill;
            treeViewSklads.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            treeViewSklads.Location = new Point(0, 0);
            treeViewSklads.Margin = new Padding(4, 5, 4, 5);
            treeViewSklads.Name = "treeViewSklads";
            treeViewSklads.Size = new Size(302, 671);
            treeViewSklads.TabIndex = 0;
            treeViewSklads.AfterSelect += treeViewSklads_AfterSelect;

            DGSklad.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGSklad.Dock = DockStyle.Fill;
            DGSklad.Location = new Point(0, 169);
            DGSklad.Margin = new Padding(4, 5, 4, 5);
            DGSklad.Name = "DGSklad";
            DGSklad.RowHeadersWidth = 51;
            DGSklad.Size = new Size(1482, 502);
            DGSklad.TabIndex = 1;
            DGSklad.CellValidating += DGSklad_CellValidating;
            DGSklad.CellValueChanged += DGSklad_CellValueChanged;

            panel1.BackColor = Color.Pink;
            panel1.Controls.Add(CBOdVym);
            panel1.Controls.Add(CBPostach);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(BAddRowToTable);
            panel1.Controls.Add(TBCina);
            panel1.Controls.Add(TBKilkist);
            panel1.Controls.Add(TBVyrobnyk);
            panel1.Controls.Add(TBNazva);
            panel1.Controls.Add(CBGrupa);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1482, 169);
            panel1.TabIndex = 0;

            CBOdVym.FormattingEnabled = true;
            CBOdVym.Location = new Point(754, 91);
            CBOdVym.Margin = new Padding(4, 5, 4, 5);
            CBOdVym.Name = "CBOdVym";
            CBOdVym.Size = new Size(92, 28);
            CBOdVym.TabIndex = 15;

            CBPostach.FormattingEnabled = true;
            CBPostach.Location = new Point(977, 92);
            CBPostach.Margin = new Padding(4, 5, 4, 5);
            CBPostach.Name = "CBPostach";
            CBPostach.Size = new Size(252, 28);
            CBPostach.TabIndex = 14;

            label8.AutoSize = true;
            label8.Location = new Point(758, 65);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(83, 20);
            label8.TabIndex = 13;
            label8.Text = "Од. виміру";

            label7.AutoSize = true;
            label7.Location = new Point(1041, 67);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(107, 20);
            label7.TabIndex = 12;
            label7.Text = "Постачальник";

            BAddRowToTable.Location = new Point(1267, 65);
            BAddRowToTable.Margin = new Padding(4, 5, 4, 5);
            BAddRowToTable.Name = "BAddRowToTable";
            BAddRowToTable.Size = new Size(193, 62);
            BAddRowToTable.TabIndex = 11;
            BAddRowToTable.Text = "Додати рядок до таблиці";
            BAddRowToTable.UseVisualStyleBackColor = true;
            BAddRowToTable.Click += BAddRowToTable_Click;

            TBCina.Location = new Point(643, 91);
            TBCina.Margin = new Padding(4, 5, 4, 5);
            TBCina.Name = "TBCina";
            TBCina.Size = new Size(92, 27);
            TBCina.TabIndex = 10;

            TBKilkist.Location = new Point(863, 92);
            TBKilkist.Margin = new Padding(4, 5, 4, 5);
            TBKilkist.Name = "TBKilkist";
            TBKilkist.Size = new Size(92, 27);
            TBKilkist.TabIndex = 9;

            TBVyrobnyk.Location = new Point(451, 91);
            TBVyrobnyk.Margin = new Padding(4, 5, 4, 5);
            TBVyrobnyk.Name = "TBVyrobnyk";
            TBVyrobnyk.Size = new Size(172, 27);
            TBVyrobnyk.TabIndex = 8;

            TBNazva.Location = new Point(181, 91);
            TBNazva.Margin = new Padding(4, 5, 4, 5);
            TBNazva.Name = "TBNazva";
            TBNazva.Size = new Size(252, 27);
            TBNazva.TabIndex = 7;

            CBGrupa.FormattingEnabled = true;
            CBGrupa.Location = new Point(4, 90);
            CBGrupa.Margin = new Padding(4, 5, 4, 5);
            CBGrupa.Name = "CBGrupa";
            CBGrupa.Size = new Size(160, 28);
            CBGrupa.TabIndex = 6;
            
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label6.Location = new Point(4, 7);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(282, 18);
            label6.TabIndex = 5;
            label6.Text = "Введіть нові дані у таблицю Склад";

            label5.AutoSize = true;
            label5.Location = new Point(666, 66);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(41, 20);
            label5.TabIndex = 4;
            label5.Text = "Ціна";

            label4.AutoSize = true;
            label4.Location = new Point(873, 65);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 3;
            label4.Text = "Кількість";

            label3.AutoSize = true;
            label3.Location = new Point(501, 65);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 2;
            label3.Text = "Виробник";

            label2.AutoSize = true;
            label2.Location = new Point(275, 66);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 1;
            label2.Text = "Назва";

            label1.AutoSize = true;
            label1.Location = new Point(56, 65);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Група";

            DGSkladSum.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGSkladSum.Dock = DockStyle.Fill;
            DGSkladSum.Location = new Point(0, 0);
            DGSkladSum.Margin = new Padding(4, 5, 4, 5);
            DGSkladSum.Name = "DGSkladSum";
            DGSkladSum.ReadOnly = true;
            DGSkladSum.RowHeadersWidth = 51;
            DGSkladSum.Size = new Size(1789, 283);
            DGSkladSum.TabIndex = 0;

            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButtonSave, toolStripButtonOpen, toolStripSeparator1, toolStripButtonPrint, toolStripSeparator2, toolStripButtonFilter, toolStripButtonSearch, toolStripSeparator3, toolStripButtonStats });
            toolStrip1.Location = new Point(0, 30);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1789, 27);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";

            toolStripButtonSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonSave.Image = (Image)resources.GetObject("toolStripButtonSave.Image");
            toolStripButtonSave.ImageTransparentColor = Color.Magenta;
            toolStripButtonSave.Name = "toolStripButtonSave";
            toolStripButtonSave.Size = new Size(29, 24);
            toolStripButtonSave.Text = "Зберегти";
            toolStripButtonSave.ToolTipText = "Зберегти";
            toolStripButtonSave.Click += toolStripButtonSave_Click;

            toolStripSeparator3.Name = "toolStripSeparator1";
            toolStripSeparator3.Size = new Size(6, 27);

            toolStripButtonOpen.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonOpen.Image = (Image)resources.GetObject("toolStripButtonOpen.Image");
            toolStripButtonOpen.ImageTransparentColor = Color.Magenta;
            toolStripButtonOpen.Name = "toolStripButtonOpen";
            toolStripButtonOpen.Size = new Size(29, 24);
            toolStripButtonOpen.Text = "Відкрити";
            toolStripButtonOpen.ToolTipText = "Відкрити";
            toolStripButtonOpen.Click += toolStripButtonOpen_Click;

            toolStripSeparator1.Name = "toolStripSeparator2";
            toolStripSeparator1.Size = new Size(6, 27);

            toolStripButtonPrint.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonPrint.Image = (Image)resources.GetObject("toolStripButtonPrint.Image");
            toolStripButtonPrint.ImageTransparentColor = Color.Magenta;
            toolStripButtonPrint.Name = "toolStripButtonPrint";
            toolStripButtonPrint.Size = new Size(29, 24);
            toolStripButtonPrint.Text = "Друк";
            toolStripButtonPrint.ToolTipText = "Друк";
            toolStripButtonPrint.Click += toolStripButtonPrint_Click;

            toolStripSeparator2.Name = "toolStripSeparator3";
            toolStripSeparator2.Size = new Size(6, 27);
   
            toolStripButtonFilter.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonFilter.Image = (Image)resources.GetObject("toolStripButtonFilter.Image");
            toolStripButtonFilter.ImageTransparentColor = Color.Magenta;
            toolStripButtonFilter.Name = "toolStripButtonFilter";
            toolStripButtonFilter.Size = new Size(29, 24);
            toolStripButtonFilter.Text = "Фільтр";
            toolStripButtonFilter.ToolTipText = "Фільтр";
            toolStripButtonFilter.Click += toolStripButtonFilter_Click;

            toolStripSeparator3.Name = "toolStripSeparator4";
            toolStripSeparator3.Size = new Size(6, 27);

            toolStripButtonSearch.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonSearch.Image = (Image)resources.GetObject("toolStripButtonSearch.Image");
            toolStripButtonSearch.ImageTransparentColor = Color.Magenta;
            toolStripButtonSearch.Name = "toolStripButtonSearch";
            toolStripButtonSearch.Size = new Size(29, 24);
            toolStripButtonSearch.Text = "Пошук";
            toolStripButtonSearch.ToolTipText = "Пошук";
            toolStripButtonSearch.Click += toolStripButtonSearch_Click;

            toolStripSeparator3.Name = "toolStripSeparator5";
            toolStripSeparator3.Size = new Size(6, 27);
  
            toolStripButtonStats.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonStats.Image = (Image)resources.GetObject("toolStripButtonStats.Image");
            toolStripButtonStats.ImageTransparentColor = Color.Magenta;
            toolStripButtonStats.Name = "toolStripButtonStats";
            toolStripButtonStats.Size = new Size(29, 24);
            toolStripButtonStats.Text = "Статистика";
            toolStripButtonStats.ToolTipText = "Статистика";
            toolStripButtonStats.Click += toolStripButtonStats_Click;

            toolStripSeparator3.Name = "toolStripSeparator6";
            toolStripSeparator3.Size = new Size(6, 27);

            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, фільтруватиToolStripMenuItem, сортуватиToolStripMenuItem, пошукToolStripMenuItem, довідникиToolStripMenuItem, статистикаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(8, 3, 0, 3);
            menuStrip1.Size = new Size(1789, 30);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";

            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { записатиТаблицюToolStripMenuItem, зчитатиТаблицюToolStripMenuItem, toolStripSeparator4, друкToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(59, 24);
            файлToolStripMenuItem.Text = "Файл";

            записатиТаблицюToolStripMenuItem.Name = "записатиТаблицюToolStripMenuItem";
            записатиТаблицюToolStripMenuItem.Size = new Size(221, 26);
            записатиТаблицюToolStripMenuItem.Text = "Записати таблицю";
            записатиТаблицюToolStripMenuItem.Click += записатиТаблицюToolStripMenuItem_Click;
 
            зчитатиТаблицюToolStripMenuItem.Name = "зчитатиТаблицюToolStripMenuItem";
            зчитатиТаблицюToolStripMenuItem.Size = new Size(221, 26);
            зчитатиТаблицюToolStripMenuItem.Text = "Зчитати таблицю";
            зчитатиТаблицюToolStripMenuItem.Click += зчитатиТаблицюToolStripMenuItem_Click;
 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(218, 6);

            друкToolStripMenuItem.Name = "друкToolStripMenuItem";
            друкToolStripMenuItem.Size = new Size(221, 26);
            друкToolStripMenuItem.Text = "Друк";
            друкToolStripMenuItem.Click += друкToolStripMenuItem_Click;
           
            фільтруватиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { встановитиФільтрToolStripMenuItem, знятиФільтрToolStripMenuItem });
            фільтруватиToolStripMenuItem.Name = "фільтруватиToolStripMenuItem";
            фільтруватиToolStripMenuItem.Size = new Size(107, 24);
            фільтруватиToolStripMenuItem.Text = "Фільтрувати";
            
            встановитиФільтрToolStripMenuItem.Name = "встановитиФільтрToolStripMenuItem";
            встановитиФільтрToolStripMenuItem.Size = new Size(221, 26);
            встановитиФільтрToolStripMenuItem.Text = "Встановити фільтр";
            встановитиФільтрToolStripMenuItem.Click += встановитиФільтрToolStripMenuItem_Click;
            
            знятиФільтрToolStripMenuItem.Name = "знятиФільтрToolStripMenuItem";
            знятиФільтрToolStripMenuItem.Size = new Size(221, 26);
            знятиФільтрToolStripMenuItem.Text = "Зняти фільтр";
            знятиФільтрToolStripMenuItem.Click += знятиФільтрToolStripMenuItem_Click;
            
            сортуватиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { встановитиКритерійСортуванняToolStripMenuItem, сортуватиПоГрупіToolStripMenuItem });
            сортуватиToolStripMenuItem.Name = "сортуватиToolStripMenuItem";
            сортуватиToolStripMenuItem.Size = new Size(94, 24);
            сортуватиToolStripMenuItem.Text = "Сортувати";
            
            встановитиКритерійСортуванняToolStripMenuItem.Name = "встановитиКритерійСортуванняToolStripMenuItem";
            встановитиКритерійСортуванняToolStripMenuItem.Size = new Size(321, 26);
            встановитиКритерійСортуванняToolStripMenuItem.Text = "Встановити критерій сортування";
            встановитиКритерійСортуванняToolStripMenuItem.Click += встановитиКритерійСортуванняToolStripMenuItem_Click;
           
            сортуватиПоГрупіToolStripMenuItem.Name = "сортуватиПоГрупіToolStripMenuItem";
            сортуватиПоГрупіToolStripMenuItem.Size = new Size(321, 26);
            сортуватиПоГрупіToolStripMenuItem.Text = "Сортувати по групі";
            сортуватиПоГрупіToolStripMenuItem.Click += сортуватиПоГрупіToolStripMenuItem_Click;
          
            пошукToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { пошукПоНазвіToolStripMenuItem });
            пошукToolStripMenuItem.Name = "пошукToolStripMenuItem";
            пошукToolStripMenuItem.Size = new Size(69, 24);
            пошукToolStripMenuItem.Text = "Пошук";

            пошукПоНазвіToolStripMenuItem.Name = "пошукПоНазвіToolStripMenuItem";
            пошукПоНазвіToolStripMenuItem.Size = new Size(200, 26);
            пошукПоНазвіToolStripMenuItem.Text = "Пошук по назві";
            пошукПоНазвіToolStripMenuItem.Click += пошукПоНазвіToolStripMenuItem_Click;
   
            довідникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { редагуватиГрупиToolStripMenuItem, редагуватиПостачальниківToolStripMenuItem, редагуватиОдиниціВимируToolStripMenuItem });
            довідникиToolStripMenuItem.Name = "довідникиToolStripMenuItem";
            довідникиToolStripMenuItem.Size = new Size(96, 24);
            довідникиToolStripMenuItem.Text = "Довідники";
            
            редагуватиГрупиToolStripMenuItem.Name = "редагуватиГрупиToolStripMenuItem";
            редагуватиГрупиToolStripMenuItem.Size = new Size(281, 26);
            редагуватиГрупиToolStripMenuItem.Text = "Редагувати групи";
            редагуватиГрупиToolStripMenuItem.Click += редагуватиГрупиToolStripMenuItem_Click;
 
            редагуватиПостачальниківToolStripMenuItem.Name = "редагуватиПостачальниківToolStripMenuItem";
            редагуватиПостачальниківToolStripMenuItem.Size = new Size(281, 26);
            редагуватиПостачальниківToolStripMenuItem.Text = "Редагувати постачальників";
            редагуватиПостачальниківToolStripMenuItem.Click += редагуватиПостачальниківToolStripMenuItem_Click;
 
            редагуватиОдиниціВимируToolStripMenuItem.Name = "редагуватиОдиниціВимируToolStripMenuItem";
            редагуватиОдиниціВимируToolStripMenuItem.Size = new Size(281, 26);
            редагуватиОдиниціВимируToolStripMenuItem.Text = "Редагувати одиниці виміру";
            редагуватиОдиниціВимируToolStripMenuItem.Click += редагуватиОдиниціВимируToolStripMenuItem_Click;
 
            статистикаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { статистикаПоГрупамToolStripMenuItem, статистикаПоПостачальникамToolStripMenuItem });
            статистикаToolStripMenuItem.Name = "статистикаToolStripMenuItem";
            статистикаToolStripMenuItem.Size = new Size(98, 24);
            статистикаToolStripMenuItem.Text = "Статистика";

            статистикаПоГрупамToolStripMenuItem.Name = "статистикаПоГрупамToolStripMenuItem";
            статистикаПоГрупамToolStripMenuItem.Size = new Size(308, 26);
            статистикаПоГрупамToolStripMenuItem.Text = "Статистика по групам";
            статистикаПоГрупамToolStripMenuItem.Click += статистикаПоГрупамToolStripMenuItem_Click;
 
            статистикаПоПостачальникамToolStripMenuItem.Name = "статистикаПоПостачальникамToolStripMenuItem";
            статистикаПоПостачальникамToolStripMenuItem.Size = new Size(308, 26);
            статистикаПоПостачальникамToolStripMenuItem.Text = "Статистика по постачальникам";
            статистикаПоПостачальникамToolStripMenuItem.Click += статистикаПоПостачальникамToolStripMenuItem_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1789, 1017);
            Controls.Add(splitContainer1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Склад";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DGSklad).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DGSkladSum).EndInit();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.TreeView treeViewSklads;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView DGSklad;
        private System.Windows.Forms.DataGridView DGSkladSum;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox CBGrupa;
        private System.Windows.Forms.ComboBox CBPostach;
        private System.Windows.Forms.ComboBox CBOdVym;
        private System.Windows.Forms.TextBox TBNazva;
        private System.Windows.Forms.TextBox TBVyrobnyk;
        private System.Windows.Forms.TextBox TBKilkist;
        private System.Windows.Forms.TextBox TBCina;
        private System.Windows.Forms.Button BAddRowToTable;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem записатиТаблицюToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem зчитатиТаблицюToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem друкToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem фільтруватиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem встановитиФільтрToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem знятиФільтрToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сортуватиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem встановитиКритерійСортуванняToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сортуватиПоГрупіToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пошукToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пошукПоНазвіToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem довідникиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem редагуватиГрупиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem редагуватиПостачальниківToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem редагуватиОдиниціВимируToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem статистикаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem статистикаПоГрупамToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem статистикаПоПостачальникамToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButtonSave;
        private System.Windows.Forms.ToolStripButton toolStripButtonOpen;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton toolStripButtonPrint;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton toolStripButtonFilter;
        private System.Windows.Forms.ToolStripButton toolStripButtonSearch;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton toolStripButtonStats;
    }
}