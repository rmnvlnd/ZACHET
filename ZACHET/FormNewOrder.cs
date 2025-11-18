using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace ZACHET
{
    public partial class FormNewOrder : Form
    {
        private OleDbConnection conn;
        private int clientId; // выбранный клиент
        private Action reloadOrdersCallback; // чтобы обновить список заказов на Form1

        public FormNewOrder(int clientId, OleDbConnection connection, Action reloadOrders)
        {
            InitializeComponent();
            this.clientId = clientId;
            this.conn = connection;
            this.reloadOrdersCallback = reloadOrders;
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string countText = txtCount.Text.Trim();
            string zenaText = txtZena.Text.Trim();
            string status = txtStatus.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(countText) ||
                string.IsNullOrWhiteSpace(zenaText) ||
                string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Заполни все поля!");
                return;
            }

            if (!int.TryParse(countText, out int count))
            {
                MessageBox.Show("Количество должно быть числом!");
                return;
            }

            if (!decimal.TryParse(zenaText, out decimal zena))
            {
                MessageBox.Show("Цена должна быть числом!");
                return;
            }

            decimal itog = count * zena;

            try
            {
                string query = "INSERT INTO OrderDetails (ClientID, [Name], [Count], Zena, Itog, Status) " +
                               "VALUES (@ClientID, @Name, @Count, @Zena, @Itog, @Status)";

                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ClientID", clientId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Count", count);
                    cmd.Parameters.AddWithValue("@Zena", zena);
                    cmd.Parameters.AddWithValue("@Itog", itog);
                    cmd.Parameters.AddWithValue("@Status", status);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Заказ успешно добавлен!");
                reloadOrdersCallback?.Invoke();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении заказа: " + ex.Message);
                if (conn.State == System.Data.ConnectionState.Open)
                    conn.Close();
            }
        }
    }
}
