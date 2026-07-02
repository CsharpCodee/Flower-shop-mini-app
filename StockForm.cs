using System;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using FlowersShop;

namespace FlowersShop
{
    public partial class StockForm : Form
    {
        private DataGridView dgvFlowers;
        private Button btnRefresh;
        private Button btnClose;

        public StockForm()
        {
            InitializeComponent();
            btnRefresh.Click += BtnRefresh_Click;
            btnClose.Click += BtnClose_Click;
            LoadFlowersData();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadFlowersData();
        }

        // Обработчик кнопки "Закрыть"
        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadFlowersData()
        {
            string query = @"
                SELECT FlowerID, Name, Variety, Price, Quantity AS Остаток
                FROM Flowers
                ORDER BY Name, Variety";

            try
            {
                DataTable dataTable = DBHelper.GetDataTable(query);
                dgvFlowers.DataSource = dataTable;

                // Настройка колонок ПОСЛЕ того, как DataSource установлен
                // и колонки физически появились в коллекции Columns
                if (dgvFlowers.Columns.Contains("FlowerID"))
                {
                    dgvFlowers.Columns["FlowerID"].HeaderText = "ID";
                    dgvFlowers.Columns["FlowerID"].Width = 50;
                }
                if (dgvFlowers.Columns.Contains("Name"))
                {
                    dgvFlowers.Columns["Name"].HeaderText = "Название";
                    dgvFlowers.Columns["Name"].Width = 200;
                }
                if (dgvFlowers.Columns.Contains("Variety"))
                {
                    dgvFlowers.Columns["Variety"].HeaderText = "Сорт";
                    dgvFlowers.Columns["Variety"].Width = 150;
                }
                if (dgvFlowers.Columns.Contains("Price"))
                    dgvFlowers.Columns["Price"].HeaderText = "Цена";

                if (dgvFlowers.Columns.Contains("Остаток"))
                    dgvFlowers.Columns["Остаток"].HeaderText = "Остаток";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки данных: {ex.Message}",
                    "Ошибка БД",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void InitializeComponent()
        {
            this.dgvFlowers = new DataGridView();
            this.btnRefresh = new Button();
            this.btnClose = new Button();

            // 2. Настраиваем DataGridView
            this.dgvFlowers.Location = new Point(12, 12);
            this.dgvFlowers.Size = new Size(860, 400);
            this.dgvFlowers.AllowUserToAddRows = false;
            this.dgvFlowers.ReadOnly = true;
            this.dgvFlowers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // ВАЖНО: Если вы вручную задаете ширину колонок, отключите авто-заполнение,
            // иначе ваши настройки ширины могут игнорироваться или сбрасываться.
            this.dgvFlowers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            this.dgvFlowers.BackgroundColor = Color.White;
            this.dgvFlowers.Font = new Font("Microsoft Sans Serif", 9F);

            // 3. Настраиваем кнопки
            this.btnRefresh.Text = "🔄 Обновить";
            this.btnRefresh.Location = new Point(660, 420);
            this.btnRefresh.Size = new Size(100, 30);
            this.btnRefresh.BackColor = Color.LightBlue;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;

            this.btnClose.Text = "Закрыть";
            this.btnClose.Location = new Point(770, 420);
            this.btnClose.Size = new Size(100, 30);
            this.btnClose.BackColor = Color.LightCoral;
            this.btnClose.FlatStyle = FlatStyle.Flat;

            // 4. САМОЕ ВАЖНОЕ: Добавляем элементы на форму ДО любых операций с ними
            this.Controls.Add(this.dgvFlowers);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnClose);

            // 5. Настройки самой формы
            this.Text = "Остатки цветов";
            this.Size = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
        }
    }
}
