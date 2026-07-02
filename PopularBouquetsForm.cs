using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FlowersShop
{
    public partial class PopularBouquetsForm : Form
    {
        private DataGridView dgvPopular;

        public PopularBouquetsForm()
        {
            InitializeComponent();
            LoadPopular();
        }

        private void InitializeComponent()
        {
            this.Text = "Популярные букеты";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            dgvPopular = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(550, 380),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            this.Controls.Add(dgvPopular);
        }

        private void LoadPopular()
        {
            try
            {
                string query = @"
                    SELECT b.BouquetID, b.Name AS Букет, COUNT(o.OrderID) AS Количество_заказов
                    FROM Bouquets b
                    LEFT JOIN Orders o ON b.BouquetID = o.BouquetID
                    GROUP BY b.BouquetID, b.Name
                    ORDER BY Количество_заказов DESC";
                DataTable dt = DBHelper.GetDataTable(query);
                dgvPopular.DataSource = dt;

                if (dgvPopular.Columns.Contains("BouquetID"))
                    dgvPopular.Columns["BouquetID"].Visible = false;
                if (dgvPopular.Columns.Contains("Букет"))
                    dgvPopular.Columns["Букет"].HeaderText = "Название букета";
                if (dgvPopular.Columns.Contains("Количество_заказов"))
                    dgvPopular.Columns["Количество_заказов"].HeaderText = "Кол-во заказов";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}