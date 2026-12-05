using System;
using System.Drawing;
using System.Windows.Forms;

namespace GraduatesDatabase
{
    public partial class MainForm : Form
    {
        private DataGridView dataGridView;
        private Button btnAdd, btnEdit, btnDelete, btnSearch, btnRefresh;
        private TextBox txtSearch;

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
            LoadData();
        }

        private void MainForm_Load(object sender, EventArgs e) { }

        private void SetupUI()
        {
            this.Text = "База данных выпускников — МКОУ Зыковская ООШ";
            this.Size = new Size(1050, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            dataGridView = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(1010, 450),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoGenerateColumns = false
            };

            // Настройка колонок
            var colName = new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "ФИО выпускника", DataPropertyName = "FullName" };
            var colYear = new DataGridViewTextBoxColumn { Name = "colYear", HeaderText = "Год выпуска", DataPropertyName = "GraduationYear" };
            var colDest = new DataGridViewTextBoxColumn { Name = "colDest", HeaderText = "Направление", DataPropertyName = "Destination" };
            var colInst = new DataGridViewTextBoxColumn { Name = "colInst", HeaderText = "Учреждение / Работодатель", DataPropertyName = "Institution" };
            var colCom = new DataGridViewTextBoxColumn { Name = "colCom", HeaderText = "Примечание", DataPropertyName = "Comment" };

            // Отладка: настройка режимов автоподбора ширины
            colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colYear.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colYear.Width = 100;
            colDest.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colDest.Width = 120;
            colInst.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells; // Для длинных названий
            colCom.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dataGridView.Columns.Add(colName);
            dataGridView.Columns.Add(colYear);
            dataGridView.Columns.Add(colDest);
            dataGridView.Columns.Add(colInst);
            dataGridView.Columns.Add(colCom);

            // Включение всплывающих подсказок для ячеек с длинным текстом
            dataGridView.ShowCellToolTips = true;

            btnAdd = new Button { Text = "Добавить", Location = new Point(10, 10), Size = new Size(110, 30) };
            btnEdit = new Button { Text = "Редактировать", Location = new Point(130, 10), Size = new Size(120, 30) };
            btnDelete = new Button { Text = "Удалить", Location = new Point(260, 10), Size = new Size(100, 30) };
            btnRefresh = new Button { Text = "Обновить", Location = new Point(370, 10), Size = new Size(100, 30) };

            txtSearch = new TextBox { Location = new Point(480, 13), Size = new Size(350, 20) };
            btnSearch = new Button { Text = "Поиск", Location = new Point(840, 10), Size = new Size(100, 30) };

            // Настройка якорей (Anchor)
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // События
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();
            btnSearch.Click += BtnSearch_Click;

            this.Controls.Add(dataGridView);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
        }

        private void LoadData()
        {
            var records = GraduateLogic.GetAllRecords();
            dataGridView.DataSource = null;
            dataGridView.DataSource = records;

            if (records.Count == 0)
            {
                MessageBox.Show("База пуста. Добавьте первого выпускника, нажав кнопку 'Добавить'.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new RecordEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        GraduateLogic.AddRecord(form.Record);
                        LoadData();
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            int index = dataGridView.CurrentRow.Index;
            var records = GraduateLogic.GetAllRecords();
            if (index < 0 || index >= records.Count) return;

            using (var form = new RecordEditForm(records[index]))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        GraduateLogic.UpdateRecord(index, form.Record);
                        LoadData();
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                GraduateLogic.DeleteRecord(dataGridView.CurrentRow.Index);
                LoadData();
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(query)) { LoadData(); return; }

            dataGridView.DataSource = null;
            dataGridView.DataSource = GraduateLogic.SearchRecords(query);
        }
    }
}