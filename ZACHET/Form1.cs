using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ZACHET
{
    public partial class Form1 : Form
    {
        private OleDbConnection conn;
        private string printText;

        public Form1()
        {
            InitializeComponent();
            InitializeDatabaseConnection();
            LoadClients();
        }

        private void InitializeDatabaseConnection()
        {
            string dbPath = Path.Combine(Application.StartupPath, "ZACHET.accdb");
            conn = new OleDbConnection($@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;");
        }

        private void LoadClients()
        {
            try
            {
                string query = "SELECT ID, ClientName FROM Client";
                OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                listBoxClients.DataSource = dt;
                listBoxClients.DisplayMember = "ClientName";
                listBoxClients.ValueMember = "ID";
                listBoxClients.SelectedIndexChanged += listBoxClients_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке клиентов: " + ex.Message);
            }
        }

        private void listBoxClients_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxClients.SelectedValue == null) return;
            int clientId = Convert.ToInt32(listBoxClients.SelectedValue);
            LoadOrders(clientId);
        }

        private void LoadOrders(int clientId)
        {
            try
            {
                string query = $"SELECT ID, Name FROM OrderDetails WHERE ClientID={clientId}";
                OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                listBoxOrders.DataSource = dt;
                listBoxOrders.DisplayMember = "Name";
                listBoxOrders.ValueMember = "ID";

                listBoxOrders.SelectedIndexChanged -= listBoxOrders_SelectedIndexChanged;
                listBoxOrders.SelectedIndexChanged += listBoxOrders_SelectedIndexChanged;

                dataGridViewOrders.DataSource = null;
                listBoxStatus.Items.Clear();
                UpdatePriceOrder();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке заказов: " + ex.Message);
            }
        }

        private void listBoxOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxOrders.SelectedValue == null) return;
            int orderId = Convert.ToInt32(listBoxOrders.SelectedValue);
            LoadOrderDetails(orderId);
        }

        private void LoadOrderDetails(int orderId)
        {
            try
            {
                string query = $"SELECT Name, Count, Zena, Itog, Status FROM OrderDetails WHERE ID={orderId}";
                OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewOrders.Columns.Clear();
                dataGridViewOrders.AutoGenerateColumns = false;
                dataGridViewOrders.Columns.Add("Name", "Название");
                dataGridViewOrders.Columns.Add("Count", "Количество");
                dataGridViewOrders.Columns.Add("Zena", "Цена");
                dataGridViewOrders.Columns.Add("Itog", "Итог");

                dataGridViewOrders.Rows.Clear();
                listBoxStatus.Items.Clear();

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    dataGridViewOrders.Rows.Add(
                        row["Name"]?.ToString() ?? "",
                        row["Count"]?.ToString() ?? "0",
                        row["Zena"]?.ToString() ?? "0",
                        row["Itog"]?.ToString() ?? "0"
                    );

                    string status = row["Status"]?.ToString() ?? "Не готов";
                    listBoxStatus.Items.Add(status);
                }
                else
                {
                    listBoxStatus.Items.Add("Не готов");
                }

                UpdatePriceOrder();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке деталей заказа: " + ex.Message);
            }
        }

        private void UpdatePriceOrder()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dataGridViewOrders.Rows)
            {
                if (!row.IsNewRow && decimal.TryParse(row.Cells["Itog"].Value?.ToString(), out decimal itog))
                {
                    total += itog;
                }
            }

            labelPriceOrder.Text = $"Стоимость заказа: {total} ₽";
            labelPriceOrder.ForeColor = total > 0 ? Color.Green : Color.Red;
        }

        private void NewClient_Click(object sender, EventArgs e)
        {
            NewClientForm form = new NewClientForm(conn, LoadClients);
            form.ShowDialog();
        }

        private void EditClient_Click(object sender, EventArgs e)
        {
            if (listBoxClients.SelectedValue == null) return;
            int id = Convert.ToInt32(listBoxClients.SelectedValue);
            string name = listBoxClients.Text;
            EditClientForm form = new EditClientForm(conn, id, name, LoadClients);
            form.ShowDialog();
        }

        private void DeleteClient_Click(object sender, EventArgs e)
        {
            if (listBoxClients.SelectedValue == null) return;

            int clientId = Convert.ToInt32(listBoxClients.SelectedValue);
            string clientName = listBoxClients.Text;

            if (MessageBox.Show($"Удалить клиента {clientName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                conn.Open();
                var cmdOrders = new OleDbCommand("DELETE FROM OrderDetails WHERE ClientID=@id", conn);
                cmdOrders.Parameters.AddWithValue("@id", clientId);
                cmdOrders.ExecuteNonQuery();

                var cmdClient = new OleDbCommand("DELETE FROM Client WHERE ID=@id", conn);
                cmdClient.Parameters.AddWithValue("@id", clientId);
                cmdClient.ExecuteNonQuery();
                conn.Close();

                LoadClients();
                listBoxOrders.DataSource = null;
                dataGridViewOrders.DataSource = null;
                listBoxStatus.Items.Clear();
                UpdatePriceOrder();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void SaveListClients_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBoxClients.Items.Count == 0) return;
                SaveFileDialog sfd = new SaveFileDialog { Filter = "Текстовый файл|*.txt", Title = "Сохранить список клиентов" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                {
                    sw.WriteLine("Список клиентов:");
                    sw.WriteLine("----------------------");
                    foreach (DataRowView row in listBoxClients.Items)
                    {
                        sw.WriteLine(row["ClientName"]);
                    }
                }
                MessageBox.Show("Список клиентов сохранён!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void NewOrder_Click(object sender, EventArgs e)
        {
            if (listBoxClients.SelectedValue == null) return;
            int clientId = Convert.ToInt32(listBoxClients.SelectedValue);
            FormNewOrder newOrderForm = new FormNewOrder(clientId, conn, () => LoadOrders(clientId));
            newOrderForm.ShowDialog();
        }

        private void DeleteOrder_Click(object sender, EventArgs e)
        {
            if (listBoxOrders.SelectedValue == null) return;

            int orderId = Convert.ToInt32(listBoxOrders.SelectedValue);
            if (MessageBox.Show("Удалить этот заказ?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                var cmd = new OleDbCommand("DELETE FROM OrderDetails WHERE ID=@ID", conn);
                cmd.Parameters.AddWithValue("@ID", orderId);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                if (listBoxClients.SelectedValue != null) LoadOrders(Convert.ToInt32(listBoxClients.SelectedValue));
                dataGridViewOrders.DataSource = null;
                listBoxStatus.Items.Clear();
                UpdatePriceOrder();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении заказа: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void SaveAllListOrders_Click(object sender, EventArgs e)
        {
            if (listBoxClients.SelectedValue == null) return;

            int clientId = Convert.ToInt32(listBoxClients.SelectedValue);
            try
            {
                string query = "SELECT Name, Count, Zena, Itog, Status FROM OrderDetails WHERE ClientID=@ClientID";
                OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@ClientID", clientId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count == 0) { MessageBox.Show("Нет заказов."); return; }

                SaveFileDialog sfd = new SaveFileDialog { Filter = "Текстовый файл|*.txt", Title = "Сохранить список заказов" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                {
                    sw.WriteLine($"Заказы клиента: {listBoxClients.Text}");
                    sw.WriteLine("---------------------------------------------------");
                    foreach (DataRow row in dt.Rows)
                    {
                        sw.WriteLine($"Название: {row["Name"]}");
                        sw.WriteLine($"Количество: {row["Count"]}");
                        sw.WriteLine($"Цена: {row["Zena"]}");
                        sw.WriteLine($"Итог: {row["Itog"]}");
                        sw.WriteLine($"Статус: {row["Status"]}");
                        sw.WriteLine("---------------------------------------------------");
                    }
                }
                MessageBox.Show("Список заказов сохранён!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void ListReadyOrders_Click(object sender, EventArgs e)
        {
            if (listBoxClients.SelectedValue == null) return;
            int clientId = Convert.ToInt32(listBoxClients.SelectedValue);

            try
            {
                string query = "SELECT ID, Name FROM OrderDetails WHERE ClientID=@ClientID AND Status='Готов'";
                OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@ClientID", clientId);
                DataTable dt = new DataTable();
                da.Fill(dt);

                listBoxOrders.DataSource = dt;
                listBoxOrders.DisplayMember = "Name";
                listBoxOrders.ValueMember = "ID";
                dataGridViewOrders.DataSource = null;
                listBoxStatus.Items.Clear();
                UpdatePriceOrder();

                if (dt.Rows.Count == 0) MessageBox.Show("Нет готовых заказов.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void zzz_Click(object sender, EventArgs e)
        {
            if (listBoxOrders.SelectedValue == null) { MessageBox.Show("Выберите заказ для печати!"); return; }

            printText = "=== Заказ ===\n\n";
            foreach (DataGridViewRow row in dataGridViewOrders.Rows)
            {
                if (!row.IsNewRow)
                {
                    printText += $"Название: {row.Cells["Name"].Value}\n";
                    printText += $"Количество: {row.Cells["Count"].Value}\n";
                    printText += $"Цена: {row.Cells["Zena"].Value}\n";
                    printText += $"Итог: {row.Cells["Itog"].Value}\n";
                    printText += "------------------------\n";
                }
            }

            if (listBoxStatus.Items.Count > 0) printText += $"\nСтатус: {listBoxStatus.Items[0]}";

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += Pd_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog { Document = pd, Width = 800, Height = 600 };
            preview.ShowDialog();
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Arial", 12);
            e.Graphics.DrawString(printText, font, Brushes.Black, new PointF(50, 50));
        }
    }
}
