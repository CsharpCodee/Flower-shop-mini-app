using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Drawing;
using Npgsql;

namespace FlowersShop
{

    public partial class AddStockForm : Form
    {
        private ComboBox cmbFlowers;
        private NumericUpDown nudQuantity;
        private Button btnAdd, btnClose;

        public AddStockForm()
        {
            InitializeComponent();
            LoadFlowers();
        }

        private void InitializeComponent()
        {
            this.Text = "Поступление цветов";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            int y = 20, x = 20;

            Label lblFlower = new Label { Text = "Цветок:", Location = new Point(x, y), AutoSize = true };
            cmbFlowers = new ComboBox { Location = new Point(x + 80, y), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(lblFlower);
            this.Controls.Add(cmbFlowers);
            y += 30;

            Label lblQty = new Label { Text = "Количество:", Location = new Point(x, y), AutoSize = true };
            nudQuantity = new NumericUpDown { Location = new Point(x + 80, y), Width = 100, Minimum = 1, Maximum = 10000, Value = 1 };
            this.Controls.Add(lblQty);
            this.Controls.Add(nudQuantity);
            y += 30;

            btnAdd = new Button { Text = "Добавить остаток", Location = new Point(x, y), Width = 150 };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            btnClose = new Button { Text = "Закрыть", Location = new Point(x + 160, y), Width = 100 };
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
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

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbFlowers.SelectedValue == null)
            {
                MessageBox.Show("Выберите цветок.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int flowerId = (int)cmbFlowers.SelectedValue;
            int quantity = (int)nudQuantity.Value;

            try
            {
                string query = "UPDATE Flowers SET Quantity = Quantity + @qty WHERE FlowerID = @id";
                NpgsqlParameter[] p = {
                    new NpgsqlParameter("@qty", quantity),
                    new NpgsqlParameter("@id", flowerId)
                };
                int rows = DBHelper.ExecuteNonQuery(query, p);
                if (rows > 0)
                {
                    MessageBox.Show($"Остаток успешно увеличен на {quantity} шт.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    nudQuantity.Value = 1;
                }
                else
                {
                    MessageBox.Show("Цветок не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поступления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}