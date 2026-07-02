using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FlowersShop
{
    public partial class OrdersByDateForm : Form
    {
        private DateTimePicker dtpFrom, dtpTo;
        private Button btnShow;
        private DataGridView dgvOrders;

        public OrdersByDateForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Заказы за период";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            int y = 20, x = 20;

            Label lblFrom = new Label { Text = "С:", Location = new Point(x, y), AutoSize = true };
            dtpFrom = new DateTimePicker { Location = new Point(x + 30, y), Width = 150, Value = DateTime.Now.AddDays(-30) };
            this.Controls.Add(lblFrom);
            this.Controls.Add(dtpFrom);

            Label lblTo = new Label { Text = "По:", Location = new Point(x + 200, y), AutoSize = true };
            dtpTo = new DateTimePicker { Location = new Point(x + 230, y), Width = 150, Value = DateTime.Now };
            this.Controls.Add(lblTo);
            this.Controls.Add(dtpTo);

            btnShow = new Button { Text = "Показать", Location = new Point(x + 400, y), Width = 100 };
            btnShow.Click += BtnShow_Click;
            this.Controls.Add(btnShow);
            y += 40;

            dgvOrders = new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(650, 380),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            this.Controls.Add(dgvOrders);
        }

        private void BtnShow_Click(object sender, EventArgs e)
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date.AddDays(1).AddSeconds(-1); // включая конец дня

            try
            {
                string query = @"SELECT o.OrderID, o.ClientName, o.OrderDate, b.Name AS BouquetName
                                 FROM Orders o
                                 JOIN Bouquets b ON o.BouquetID = b.BouquetID
                                 WHERE o.OrderDate BETWEEN @from AND @to
                                 ORDER BY o.OrderDate DESC";
                Npgsql.NpgsqlParameter[] p = {
                    new Npgsql.NpgsqlParameter("@from", from),
                    new Npgsql.NpgsqlParameter("@to", to)
                };
                DataTable dt = DBHelper.GetDataTable(query, p);
                dgvOrders.DataSource = dt;

                // Настройка колонок
                if (dgvOrders.Columns.Contains("OrderID"))
                {
                    dgvOrders.Columns["OrderID"].HeaderText = "ID";
                    dgvOrders.Columns["OrderID"].Width = 50;
                }
                if (dgvOrders.Columns.Contains("ClientName"))
                {
                    dgvOrders.Columns["ClientName"].HeaderText = "Клиент";
                }
                if (dgvOrders.Columns.Contains("OrderDate"))
                {
                    dgvOrders.Columns["OrderDate"].HeaderText = "Дата заказа";
                    dgvOrders.Columns["OrderDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
                if (dgvOrders.Columns.Contains("BouquetName"))
                {
                    dgvOrders.Columns["BouquetName"].HeaderText = "Букет";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}