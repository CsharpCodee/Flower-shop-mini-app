using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace FlowersShop
{
    public partial class CancelOrderForm : Form
    {
        private ComboBox cmbOrders;
        private Button btnCancel, btnClose;

        public CancelOrderForm()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void InitializeComponent()
        {
            this.Text = "Отменить заказ";
            this.Size = new Size(500, 180);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            int y = 20, x = 20;

            Label lblOrder = new Label { Text = "Выберите заказ:", Location = new Point(x, y), AutoSize = true };
            cmbOrders = new ComboBox { Location = new Point(x + 130, y), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(lblOrder);
            this.Controls.Add(cmbOrders);
            y += 40;

            btnCancel = new Button { Text = "Отменить заказ", Location = new Point(x, y), Width = 150 };
            btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(btnCancel);

            btnClose = new Button { Text = "Закрыть", Location = new Point(x + 170, y), Width = 100 };
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        private void LoadOrders()
        {
            try
            {
                // Выводим заказы с информацией о клиенте и дате
                string query = @"SELECT o.OrderID, o.ClientName, o.OrderDate, b.Name AS BouquetName 
                                 FROM Orders o 
                                 JOIN Bouquets b ON o.BouquetID = b.BouquetID 
                                 ORDER BY o.OrderDate DESC";
                DataTable dt = DBHelper.GetDataTable(query);
                cmbOrders.DataSource = dt;
                cmbOrders.DisplayMember = "Display";
                cmbOrders.ValueMember = "OrderID";
                // Формируем отображаемый текст
                dt.Columns.Add("Display", typeof(string), "OrderID + ' - ' + ClientName + ' (' + OrderDate + ')'");
                cmbOrders.DisplayMember = "Display";
                cmbOrders.ValueMember = "OrderID";
                cmbOrders.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (cmbOrders.SelectedValue == null)
            {
                MessageBox.Show("Выберите заказ для отмены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int orderId = (int)cmbOrders.SelectedValue;

            if (MessageBox.Show($"Отменить заказ #{orderId}? Остатки цветов будут возвращены.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                // Получаем букет заказа
                string getBouquet = "SELECT BouquetID FROM Orders WHERE OrderID = @oid";
                NpgsqlParameter[] p = { new NpgsqlParameter("@oid", orderId) };
                int bouquetId = Convert.ToInt32(DBHelper.ExecuteScalar(getBouquet, p));

                // Получаем состав букета
                string compQuery = "SELECT FlowerID, Quantity FROM BouquetComposition WHERE BouquetID = @bid";
                NpgsqlParameter[] cp = { new NpgsqlParameter("@bid", bouquetId) };
                DataTable comp = DBHelper.GetDataTable(compQuery, cp);

                // Возвращаем остатки
                foreach (DataRow row in comp.Rows)
                {
                    int flowerId = (int)row["FlowerID"];
                    int qty = (int)row["Quantity"]; string updateQty = "UPDATE Flowers SET Quantity = Quantity + @qty WHERE FlowerID = @fid";
                    NpgsqlParameter[] up = {
                        new NpgsqlParameter("@qty", qty),
                        new NpgsqlParameter("@fid", flowerId)
                    };
                    DBHelper.ExecuteNonQuery(updateQty, up);
                }

                // Удаляем заказ (или можно пометить как отменённый, но по условию удаляем)
                string deleteOrder = "DELETE FROM Orders WHERE OrderID = @oid";
                DBHelper.ExecuteNonQuery(deleteOrder, p);

                MessageBox.Show("Заказ отменён. Остатки восстановлены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOrders(); // Обновляем список
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отмены заказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}