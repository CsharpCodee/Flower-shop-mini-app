using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using Npgsql;

namespace FlowersShop
{
    public partial class AddFlowerForm : Form
    {
        private TextBox txtName, txtVariety, txtPrice, txtQuantity;
        private Button btnSave, btnDelete, btnClose;
        private ComboBox cmbFlowers;
        private int flowerId = -1; // -1 = новый

        public AddFlowerForm()
        {
            InitializeComponent();
            LoadFlowers();
        }

        private void InitializeComponent()
        {
            this.Text = "Управление цветами";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterParent;

            int y = 20, x = 20;

            // Выбор существующего цветка
            Label lblSelect = new Label { Text = "Выбрать цветок:", Location = new Point(x, y), AutoSize = true };
            cmbFlowers = new ComboBox { Location = new Point(x + 120, y), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFlowers.SelectedIndexChanged += CmbFlowers_SelectedIndexChanged;
            this.Controls.Add(lblSelect);
            this.Controls.Add(cmbFlowers);
            y += 30;

            // Поля ввода
            CreateInputField("Название:", ref txtName, ref y, x);
            CreateInputField("Сорт:", ref txtVariety, ref y, x);
            CreateInputField("Цена (руб):", ref txtPrice, ref y, x);
            CreateInputField("Остаток (шт):", ref txtQuantity, ref y, x);

            // Кнопки
            btnSave = new Button { Text = "Сохранить", Location = new Point(x, y), Width = 100 };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnDelete = new Button { Text = "Удалить", Location = new Point(x + 110, y), Width = 100 };
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            btnClose = new Button { Text = "Закрыть", Location = new Point(x + 220, y), Width = 100 };
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            // Настройка формы
            this.BackColor = Color.White;
        }

        private void CreateInputField(string label, ref TextBox tb, ref int y, int x)
        {
            var lbl = new Label { Text = label, Location = new Point(x, y), AutoSize = true };
            tb = new TextBox { Location = new Point(x + 120, y), Width = 200 };
            this.Controls.Add(lbl);
            this.Controls.Add(tb);
            y += 30;
        }

        private void LoadFlowers()
        {
            try
            {
                string query = "SELECT FlowerID, Name || ' (' || Variety || ')' as Display FROM Flowers ORDER BY Name, Variety";
                DataTable dt = DBHelper.GetDataTable(query);
                cmbFlowers.DataSource = dt;
                cmbFlowers.DisplayMember = "Display";
                cmbFlowers.ValueMember = "FlowerID";
                cmbFlowers.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки цветов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbFlowers_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Проверяем, что выбрано значение и оно является числом
            if (cmbFlowers.SelectedValue == null || !int.TryParse(cmbFlowers.SelectedValue.ToString(), out int id))
            {
                flowerId = -1;
                ClearFields();
                return;
            }

            flowerId = id;
            LoadFlowerData(flowerId);
        }

        private void LoadFlowerData(int id)
        {
            try
            {
                string query = "SELECT Name, Variety, Price, Quantity FROM Flowers WHERE FlowerID = @id";
                NpgsqlParameter[] p = { new NpgsqlParameter("@id", id) };
                DataTable dt = DBHelper.GetDataTable(query, p);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtName.Text = row["Name"] != DBNull.Value ? row["Name"].ToString() : "";
                    txtVariety.Text = row["Variety"] != DBNull.Value ? row["Variety"].ToString() : "";
                    txtPrice.Text = row["Price"] != DBNull.Value ? row["Price"].ToString() : "";
                    txtQuantity.Text = row["Quantity"] != DBNull.Value ? row["Quantity"].ToString() : "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных цветка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtVariety.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtVariety.Text) ||
                !decimal.TryParse(txtPrice.Text, out decimal price) || !int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Заполните все поля корректными значениями.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (price < 0 || qty < 0)
            {
                MessageBox.Show("Цена и количество не могут быть отрицательными.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (flowerId == -1) // Добавление нового
                {
                    string query = @"INSERT INTO Flowers (Name, Variety, Price, Quantity) VALUES (@name, @variety, @price, @qty)";
                    NpgsqlParameter[] p = {
                        new NpgsqlParameter("@name", txtName.Text.Trim()),
                        new NpgsqlParameter("@variety", txtVariety.Text.Trim()),
                        new NpgsqlParameter("@price", price),
                        new NpgsqlParameter("@qty", qty)
                    };
                    DBHelper.ExecuteNonQuery(query, p);
                    MessageBox.Show("Цветок добавлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else // Обновление существующего
                {
                    string query = @"UPDATE Flowers SET Name = @name, Variety = @variety, Price = @price, Quantity = @qty WHERE FlowerID = @id";
                    NpgsqlParameter[] p = {
                        new NpgsqlParameter("@name", txtName.Text.Trim()),
                        new NpgsqlParameter("@variety", txtVariety.Text.Trim()),
                        new NpgsqlParameter("@price", price),
                        new NpgsqlParameter("@qty", qty),
                        new NpgsqlParameter("@id", flowerId)
                    };
                    DBHelper.ExecuteNonQuery(query, p);
                    MessageBox.Show("Данные цветка обновлены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                LoadFlowers(); // Обновляем список
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (flowerId == -1)
            {
                MessageBox.Show("Выберите цветок для удаления.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Проверяем, используется ли цветок в букетах
            string checkQuery = "SELECT COUNT(*) FROM BouquetComposition WHERE FlowerID = @id";
            NpgsqlParameter[] p = { new NpgsqlParameter("@id", flowerId) };
            object result = DBHelper.ExecuteScalar(checkQuery, p);
            long count = (result != DBNull.Value) ? Convert.ToInt64(result) : 0;

            if (count > 0)
            {
                MessageBox.Show("Цветок используется в букетах. Удаление невозможно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранный цветок?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string deleteQuery = "DELETE FROM Flowers WHERE FlowerID = @id";
                    DBHelper.ExecuteNonQuery(deleteQuery, p);
                    MessageBox.Show("Цветок удалён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    flowerId = -1;
                    ClearFields();
                    LoadFlowers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}