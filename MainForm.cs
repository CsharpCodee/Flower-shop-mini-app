using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlowersShop
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            if (!DBHelper.TestConnection())
            {
                MessageBox.Show(
                    "❌ Нет подключения к базе данных!\n\n" +
                    "Проверьте:\n" +
                    "1. Запущен ли PostgreSQL сервер\n" +
                    "2. Правильный ли пароль в строке подключения\n" +
                    "3. Существует ли база данных FlowersShop",
                    "Ошибка подключения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                Application.Exit();
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Цветочный магазин";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            MenuStrip mainMenu = new MenuStrip();

            ToolStripMenuItem flowersMenu = new ToolStripMenuItem("Цветы");
            flowersMenu.DropDownItems.Add("Остатки цветов", null, ShowFlowersStock_Click);
            flowersMenu.DropDownItems.Add("Добавить/редактировать цветок", null, AddFlower_Click);
            flowersMenu.DropDownItems.Add("Поступление цветов", null, AddStock_Click);

            ToolStripMenuItem bouquetsMenu = new ToolStripMenuItem("Букеты");
            bouquetsMenu.DropDownItems.Add("Популярные букеты", null, ShowPopularBouquets_Click);
            bouquetsMenu.DropDownItems.Add("Создать букет", null, CreateBouquet_Click);

            ToolStripMenuItem ordersMenu = new ToolStripMenuItem("Заказы");
            ordersMenu.DropDownItems.Add("Заказы за период", null, ShowOrdersByDate_Click);
            ordersMenu.DropDownItems.Add("Оформить заказ", null, PlaceOrder_Click);
            ordersMenu.DropDownItems.Add("Отменить заказ", null, CancelOrder_Click);

            // Новый пункт
            ToolStripMenuItem reportsMenu = new ToolStripMenuItem("Отчёты");
            reportsMenu.DropDownItems.Add("Лучшие клиенты по тратам", null, ShowTopClients_Click);

            mainMenu.Items.Add(flowersMenu);
            mainMenu.Items.Add(bouquetsMenu);
            mainMenu.Items.Add(ordersMenu);
            mainMenu.Items.Add(reportsMenu);

            this.Controls.Add(mainMenu);
        }

        // Обработчики событий
        private void ShowFlowersStock_Click(object sender, EventArgs e) => new StockForm().Show();
        private void AddFlower_Click(object sender, EventArgs e) => new AddFlowerForm().ShowDialog();
        private void AddStock_Click(object sender, EventArgs e) => new AddStockForm().ShowDialog();
        private void ShowPopularBouquets_Click(object sender, EventArgs e) => new PopularBouquetsForm().Show();
        private void CreateBouquet_Click(object sender, EventArgs e) => new CreateBouquetForm().ShowDialog();
        private void ShowOrdersByDate_Click(object sender, EventArgs e) => new OrdersByDateForm().Show();
        private void PlaceOrder_Click(object sender, EventArgs e) => new PlaceOrderForm().ShowDialog();
        private void CancelOrder_Click(object sender, EventArgs e) => new CancelOrderForm().ShowDialog();
        private void ShowTopClients_Click(object sender, EventArgs e) => new TopClientsForm().Show();
    }
}