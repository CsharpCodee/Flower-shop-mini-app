using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FlowersShop
{
    public partial class TopClientsForm : Form
    {
        private DataGridView dgvClients;

        public TopClientsForm()
        {
            InitializeComponent();
            LoadTopClients();
        }

        private void InitializeComponent()
        {
            this.Text = "Лучшие клиенты по сумме заказов";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            dgvClients = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(550, 380),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            this.Controls.Add(dgvClients);
        }

        private void LoadTopClients()
        {
            try
            {
                string query = @"
                    SELECT 
                        o.ClientName AS Клиент,
                        SUM(b.Price) AS Общая_сумма
                    FROM Orders o
                    JOIN Bouquets b ON o.BouquetID = b.BouquetID
                    GROUP BY o.ClientName
                    ORDER BY Общая_сумма DESC";
                // Примечание: если в таблице Bouquets нет колонки Price, 
                // можно вычислить стоимость букета как сумму цен цветов * количество.
                // Здесь предполагаем, что есть поле Price в Bouquets.
                DataTable dt = DBHelper.GetDataTable(query);
                dgvClients.DataSource = dt;

                if (dgvClients.Columns.Contains("Клиент"))
                    dgvClients.Columns["Клиент"].HeaderText = "Клиент";
                if (dgvClients.Columns.Contains("Общая_сумма"))
                {
                    dgvClients.Columns["Общая_сумма"].HeaderText = "Общая сумма (руб)";
                    dgvClients.Columns["Общая_сумма"].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}