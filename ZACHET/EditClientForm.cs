using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace ZACHET
{
    public partial class EditClientForm : Form
    {
        private OleDbConnection conn;
        private int clientId;
        private Action reloadCallback;

        public EditClientForm(OleDbConnection connection, int id, string name, Action reloadClients)
        {
            InitializeComponent();

            conn = connection;
            clientId = id;
            reloadCallback = reloadClients;

            txtClientName.Text = name;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string newName = txtClientName.Text.Trim();

            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Введите имя клиента");
                return;
            }

            try
            {
                conn.Open();

                string query = "UPDATE Client SET ClientName=@name WHERE ID=@id";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", newName);
                cmd.Parameters.AddWithValue("@id", clientId);
                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Изменения сохранены!");

                reloadCallback?.Invoke();  // обновляем список клиентов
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
