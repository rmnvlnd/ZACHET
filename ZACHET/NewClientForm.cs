using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace ZACHET
{
    public partial class NewClientForm : Form
    {
        private OleDbConnection conn;
        private Action reloadClientsCallback; // чтобы обновить список после добавления

        public NewClientForm(OleDbConnection connection, Action reloadClients)
        {
            InitializeComponent();
            conn = connection;
            reloadClientsCallback = reloadClients;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtClientName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя клиента");
                return;
            }

            try
            {
                conn.Open();

                string query = "INSERT INTO Client (ClientName) VALUES (@name)";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Клиент добавлен!");

                reloadClientsCallback?.Invoke(); // обновление списка
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
                if (conn.State == System.Data.ConnectionState.Open)
                    conn.Close();
            }
        }
    }
}
