using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Npgsql;

namespace FlowersShop
{
    public partial class CreateBouquetForm : Form
    {
        private TextBox txtName;
        private ComboBox cmbFlower;
        private NumericUpDown nudQty;
        private Button btnAddFlower, btnSave, btnClose;
        private DataGridView dgvComposition;
        private DataTable compositionTable;

        public CreateBouquetForm()
        {
            InitializeComponent();
            LoadFlowers();
        }

        private void InitializeComponent()
        {
            this.Text = "Конструктор букета";
            this.Size = new Size(700, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            int y = 20, x = 20;

            // Название букета
            Label lblName = new Label { Text = "Название букета:", Location = new Point(x, y), AutoSize = true };
            txtName = new TextBox { Location = new Point(x + 130, y), Width = 250 };
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            y += 35;

            // Добавление цветка в состав
            Label lblFlower = new Label { Text = "Цветок:", Location = new Point(x, y), AutoSize = true };
            cmbFlower = new ComboBox { Location = new Point(x + 130, y), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(lblFlower);
            this.Controls.Add(cmbFlower);

            Label lblQty = new Label { Text = "Кол-во:", Location = new Point(x + 350, y), AutoSize = true };
            nudQty = new NumericUpDown { Location = new Point(x + 420, y), Width = 60, Minimum = 1, Maximum = 100, Value = 1 };
            this.Controls.Add(lblQty);
            this.Controls.Add(nudQty);

            btnAddFlower = new Button { Text = "Добавить", Location = new Point(x + 500, y), Width = 80 };
            btnAddFlower.Click += BtnAddFlower_Click;
            this.Controls.Add(btnAddFlower);
            y += 40;

            // Таблица состава
            dgvComposition = new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(640, 250),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            this.Controls.Add(dgvComposition);
            y += 270;

            // Инициализация DataTable для состава
            compositionTable = new DataTable();
            compositionTable.Columns.Add("FlowerID", typeof(int));
            compositionTable.Columns.Add("Название", typeof(string));
            compositionTable.Columns.Add("Сорт", typeof(string));
            compositionTable.Columns.Add("Количество", typeof(int));
            dgvComposition.DataSource = compositionTable;

            // Кнопки сохранения и закрытия
            btnSave = new Button { Text = "Сохранить букет", Location = new Point(x, y), Width = 150 };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnClose = new Button { Text = "Закрыть", Location = new Point(x + 170, y), Width = 100 };
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        private void LoadFlowers()
        {
            try
            {
                string query = "SELECT FlowerID, Name, Variety, Quantity FROM Flowers ORDER BY Name, Variety";
                DataTable dt = DBHelper.GetDataTable(query);
                cmbFlower.DataSource = dt;
                cmbFlower.DisplayMember = "Name";
                cmbFlower.ValueMember = "FlowerID";
                cmbFlower.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки цветов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddFlower_Click(object sender, EventArgs e)
        {
            if (cmbFlower.SelectedValue == null)
            {
                MessageBox.Show("Выберите цветок.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int flowerId = (int)cmbFlower.SelectedValue;
            string name = cmbFlower.Text;
            // Получаем сорт из выбранной строки DataRowView
            DataRowView row = (DataRowView)cmbFlower.SelectedItem;
            string variety = row["Variety"].ToString();
            int qty = (int)nudQty.Value;

            // Проверка на дубликат (если уже есть такой цветок, увеличиваем количество)
            var existing = compositionTable.AsEnumerable().FirstOrDefault(r => r.Field<int>("FlowerID") == flowerId);
            if (existing != null)
            {
                existing["Количество"] = existing.Field<int>("Количество") + qty;
            }
            else
            {
                compositionTable.Rows.Add(flowerId, name, variety, qty);
            }
            nudQty.Value = 1;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название букета.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (compositionTable.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один цветок в состав.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Начинаем транзакцию (используем DBHelper, но для простоты выполним запросы последовательно)
                // Сначала вставляем букет
                string insertBouquet = "INSERT INTO Bouquets (Name) VALUES (@name) RETURNING BouquetID";
                NpgsqlParameter[] p = { new NpgsqlParameter("@name", txtName.Text.Trim()) };
                int bouquetId = Convert.ToInt32(DBHelper.ExecuteScalar(insertBouquet, p));

                // Вставляем состав
                foreach (DataRow row in compositionTable.Rows)
                {
                    string insertComp = "INSERT INTO BouquetComposition (BouquetID, FlowerID, Quantity) VALUES (@bid, @fid, @qty)";
                    NpgsqlParameter[] cp = {
                        new NpgsqlParameter("@bid", bouquetId),
                        new NpgsqlParameter("@fid", row.Field<int>("FlowerID")),
                        new NpgsqlParameter("@qty", row.Field<int>("Количество"))
                    };
                    DBHelper.ExecuteNonQuery(insertComp, cp);
                }

                MessageBox.Show($"Букет '{txtName.Text}' успешно создан.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения букета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}