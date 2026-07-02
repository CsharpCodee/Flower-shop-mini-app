using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace FlowersShop
{
    public partial class PlaceOrderForm : Form
    {
        private ComboBox cmbBouquets;
        private TextBox txtClient;
        private DateTimePicker dtpOrderDate;
        private Button btnPlace, btnClose;

        public PlaceOrderForm()
        {
            InitializeComponent();
            LoadBouquets();
        }

        private void InitializeComponent()
        {
            this.Text = "Оформить заказ";
            this.Size = new Size(450, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            int y = 20, x = 20;

            Label lblBouquet = new Label { Text = "Букет:", Location = new Point(x, y), AutoSize = true };
            cmbBouquets = new ComboBox { Location = new Point(x + 80, y), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(lblBouquet);
            this.Controls.Add(cmbBouquets);
            y += 30;

            Label lblClient = new Label { Text = "Клиент:", Location = new Point(x, y), AutoSize = true };
            txtClient = new TextBox { Location = new Point(x + 80, y), Width = 250 };
            this.Controls.Add(lblClient);
            this.Controls.Add(txtClient);
            y += 30;

            Label lblDate = new Label { Text = "Дата заказа:", Location = new Point(x, y), AutoSize = true };
            dtpOrderDate = new DateTimePicker { Location = new Point(x + 80, y), Width = 150, Value = DateTime.Now };
            this.Controls.Add(lblDate);
            this.Controls.Add(dtpOrderDate);
            y += 40;

            btnPlace = new Button { Text = "Оформить заказ", Location = new Point(x, y), Width = 150 };
            btnPlace.Click += BtnPlace_Click;
            this.Controls.Add(btnPlace);

            btnClose = new Button { Text = "Закрыть", Location = new Point(x + 170, y), Width = 100 };
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        private void LoadBouquets()
        {
            try
            {
                string query = "SELECT BouquetID, Name FROM Bouquets ORDER BY Name";
                DataTable dt = DBHelper.GetDataTable(query);
                cmbBouquets.DataSource = dt;
                cmbBouquets.DisplayMember = "Name";
                cmbBouquets.ValueMember = "BouquetID";
                cmbBouquets.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки букетов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPlace_Click(object sender, EventArgs e)
        {
            if (cmbBouquets.SelectedValue == null)
            {
                MessageBox.Show("Выберите букет.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClient.Text))
            {
                MessageBox.Show("Введите имя клиента.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bouquetId = (int)cmbBouquets.SelectedValue;
            string client = txtClient.Text.Trim();
            DateTime orderDate = dtpOrderDate.Value;

            // Проверяем наличие остатков и списываем
            try
            {
                // Получаем состав букета
                string compositionQuery = "SELECT FlowerID, Quantity FROM BouquetComposition WHERE BouquetID = @bid";
                NpgsqlParameter[] p = { new NpgsqlParameter("@bid", bouquetId) };
                DataTable comp = DBHelper.GetDataTable(compositionQuery, p);

                if (comp.Rows.Count == 0)
                {
                    MessageBox.Show("Букет не содержит цветов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Проверяем, достаточно ли остатков
                foreach (DataRow row in comp.Rows)
                {
                    int flowerId = (int)row["FlowerID"];
                    int needed = (int)row["Quantity"];
                    string checkQty = "SELECT Quantity FROM Flowers WHERE FlowerID = @fid";
                    NpgsqlParameter[] cp = { new NpgsqlParameter("@fid", flowerId) };
                    int available = Convert.ToInt32(DBHelper.ExecuteScalar(checkQty, cp));
                    if (available < needed)
                    {
                        MessageBox.Show($"Недостаточно цветов (ID={flowerId}). Доступно: {available}, требуется: {needed}.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Списание остатков
                foreach (DataRow row in comp.Rows)
                {
                    int flowerId = (int)row["FlowerID"];
                    int needed = (int)row["Quantity"];
                    string updateQty = "UPDATE Flowers SET Quantity = Quantity - @qty WHERE FlowerID = @fid";
                    NpgsqlParameter[] up = {
                        new NpgsqlParameter("@qty", needed),
                        new NpgsqlParameter("@fid", flowerId)
                    };
                    DBHelper.ExecuteNonQuery(updateQty, up);
                }

                // Создаём заказ
                string insertOrder = "INSERT INTO Orders (BouquetID, ClientName, OrderDate) VALUES (@bid, @club226027682 (@client), @date)";
                NpgsqlParameter[] op = {
                    new NpgsqlParameter("@bid", bouquetId),
                    new NpgsqlParameter("@club226027682 (@client)", client),
                    new NpgsqlParameter("@date", orderDate)
                };
                DBHelper.ExecuteNonQuery(insertOrder, op);

                MessageBox.Show("Заказ оформлен успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка оформления заказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}