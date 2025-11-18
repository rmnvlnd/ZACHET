namespace ZACHET
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewOrders = new System.Windows.Forms.DataGridView();
            this.Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Count = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Zena = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Itog = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.listBoxClients = new System.Windows.Forms.ListBox();
            this.listBoxOrders = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.listBoxStatus = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.gClients = new System.Windows.Forms.GroupBox();
            this.SaveListClients = new System.Windows.Forms.Button();
            this.DeleteClient = new System.Windows.Forms.Button();
            this.EditClient = new System.Windows.Forms.Button();
            this.NewClient = new System.Windows.Forms.Button();
            this.gOrders = new System.Windows.Forms.GroupBox();
            this.ListReadyOrders = new System.Windows.Forms.Button();
            this.SaveAllListOrders = new System.Windows.Forms.Button();
            this.zzz = new System.Windows.Forms.Button();
            this.DeleteOrder = new System.Windows.Forms.Button();
            this.NewOrder = new System.Windows.Forms.Button();
            this.labelPriceOrder = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).BeginInit();
            this.gClients.SuspendLayout();
            this.gOrders.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewOrders
            // 
            this.dataGridViewOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Name,
            this.Count,
            this.Zena,
            this.Itog});
            this.dataGridViewOrders.Location = new System.Drawing.Point(28, 212);
            this.dataGridViewOrders.Name = "dataGridViewOrders";
            this.dataGridViewOrders.Size = new System.Drawing.Size(417, 191);
            this.dataGridViewOrders.TabIndex = 0;
            // 
            // Name
            // 
            this.Name.HeaderText = "Name";
            this.Name.Name = "Name";
            // 
            // Count
            // 
            this.Count.HeaderText = "Count";
            this.Count.Name = "Count";
            // 
            // Zena
            // 
            this.Zena.HeaderText = "Zena";
            this.Zena.Name = "Zena";
            // 
            // Itog
            // 
            this.Itog.HeaderText = "Itog";
            this.Itog.Name = "Itog";
            // 
            // listBoxClients
            // 
            this.listBoxClients.FormattingEnabled = true;
            this.listBoxClients.Location = new System.Drawing.Point(28, 41);
            this.listBoxClients.Name = "listBoxClients";
            this.listBoxClients.Size = new System.Drawing.Size(253, 134);
            this.listBoxClients.TabIndex = 1;
            // 
            // listBoxOrders
            // 
            this.listBoxOrders.FormattingEnabled = true;
            this.listBoxOrders.Location = new System.Drawing.Point(303, 41);
            this.listBoxOrders.Name = "listBoxOrders";
            this.listBoxOrders.Size = new System.Drawing.Size(142, 134);
            this.listBoxOrders.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(23, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 21);
            this.label2.TabIndex = 4;
            this.label2.Text = "Список клиентов\r\n";
            // 
            // listBoxStatus
            // 
            this.listBoxStatus.FormattingEnabled = true;
            this.listBoxStatus.Location = new System.Drawing.Point(489, 41);
            this.listBoxStatus.Name = "listBoxStatus";
            this.listBoxStatus.Size = new System.Drawing.Size(373, 134);
            this.listBoxStatus.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(484, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 21);
            this.label3.TabIndex = 6;
            this.label3.Text = "Статус состояния";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(298, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(133, 21);
            this.label4.TabIndex = 7;
            this.label4.Text = "Список заказов";
            // 
            // gClients
            // 
            this.gClients.Controls.Add(this.SaveListClients);
            this.gClients.Controls.Add(this.DeleteClient);
            this.gClients.Controls.Add(this.EditClient);
            this.gClients.Controls.Add(this.NewClient);
            this.gClients.Location = new System.Drawing.Point(466, 212);
            this.gClients.Name = "gClients";
            this.gClients.Size = new System.Drawing.Size(396, 90);
            this.gClients.TabIndex = 8;
            this.gClients.TabStop = false;
            this.gClients.Text = "Клиенты";
            // 
            // SaveListClients
            // 
            this.SaveListClients.Location = new System.Drawing.Point(7, 49);
            this.SaveListClients.Name = "SaveListClients";
            this.SaveListClients.Size = new System.Drawing.Size(189, 23);
            this.SaveListClients.TabIndex = 3;
            this.SaveListClients.Text = "Сохранить список клиентов";
            this.SaveListClients.UseVisualStyleBackColor = true;
            this.SaveListClients.Click += new System.EventHandler(this.SaveListClients_Click);
            // 
            // DeleteClient
            // 
            this.DeleteClient.Location = new System.Drawing.Point(266, 18);
            this.DeleteClient.Name = "DeleteClient";
            this.DeleteClient.Size = new System.Drawing.Size(124, 23);
            this.DeleteClient.TabIndex = 2;
            this.DeleteClient.Text = "Удалить клиента";
            this.DeleteClient.UseVisualStyleBackColor = true;
            this.DeleteClient.Click += new System.EventHandler(this.DeleteClient_Click);
            // 
            // EditClient
            // 
            this.EditClient.Location = new System.Drawing.Point(119, 19);
            this.EditClient.Name = "EditClient";
            this.EditClient.Size = new System.Drawing.Size(140, 23);
            this.EditClient.TabIndex = 1;
            this.EditClient.Text = "Редактировать клиента";
            this.EditClient.UseVisualStyleBackColor = true;
            this.EditClient.Click += new System.EventHandler(this.EditClient_Click);
            // 
            // NewClient
            // 
            this.NewClient.Location = new System.Drawing.Point(6, 19);
            this.NewClient.Name = "NewClient";
            this.NewClient.Size = new System.Drawing.Size(107, 23);
            this.NewClient.TabIndex = 0;
            this.NewClient.Text = "Новый клиент";
            this.NewClient.UseVisualStyleBackColor = true;
            this.NewClient.Click += new System.EventHandler(this.NewClient_Click);
            // 
            // gOrders
            // 
            this.gOrders.Controls.Add(this.ListReadyOrders);
            this.gOrders.Controls.Add(this.SaveAllListOrders);
            this.gOrders.Controls.Add(this.zzz);
            this.gOrders.Controls.Add(this.DeleteOrder);
            this.gOrders.Controls.Add(this.NewOrder);
            this.gOrders.Location = new System.Drawing.Point(466, 313);
            this.gOrders.Name = "gOrders";
            this.gOrders.Size = new System.Drawing.Size(396, 90);
            this.gOrders.TabIndex = 9;
            this.gOrders.TabStop = false;
            this.gOrders.Text = "Заказы";
            // 
            // ListReadyOrders
            // 
            this.ListReadyOrders.Location = new System.Drawing.Point(211, 50);
            this.ListReadyOrders.Name = "ListReadyOrders";
            this.ListReadyOrders.Size = new System.Drawing.Size(174, 23);
            this.ListReadyOrders.TabIndex = 4;
            this.ListReadyOrders.Text = "Список готовых заказов";
            this.ListReadyOrders.UseVisualStyleBackColor = true;
            this.ListReadyOrders.Click += new System.EventHandler(this.ListReadyOrders_Click);
            // 
            // SaveAllListOrders
            // 
            this.SaveAllListOrders.Location = new System.Drawing.Point(7, 50);
            this.SaveAllListOrders.Name = "SaveAllListOrders";
            this.SaveAllListOrders.Size = new System.Drawing.Size(197, 23);
            this.SaveAllListOrders.TabIndex = 3;
            this.SaveAllListOrders.Text = "Сохранить полный список заказов";
            this.SaveAllListOrders.UseVisualStyleBackColor = true;
            this.SaveAllListOrders.Click += new System.EventHandler(this.SaveAllListOrders_Click);
            // 
            // zzz
            // 
            this.zzz.Location = new System.Drawing.Point(266, 19);
            this.zzz.Name = "zzz";
            this.zzz.Size = new System.Drawing.Size(119, 23);
            this.zzz.TabIndex = 2;
            this.zzz.Text = "Печать заказа";
            this.zzz.UseVisualStyleBackColor = true;
            this.zzz.Click += new System.EventHandler(this.zzz_Click);
            // 
            // DeleteOrder
            // 
            this.DeleteOrder.Location = new System.Drawing.Point(139, 19);
            this.DeleteOrder.Name = "DeleteOrder";
            this.DeleteOrder.Size = new System.Drawing.Size(120, 23);
            this.DeleteOrder.TabIndex = 1;
            this.DeleteOrder.Text = "Удалить заказ";
            this.DeleteOrder.UseVisualStyleBackColor = true;
            this.DeleteOrder.Click += new System.EventHandler(this.DeleteOrder_Click);
            // 
            // NewOrder
            // 
            this.NewOrder.Location = new System.Drawing.Point(7, 20);
            this.NewOrder.Name = "NewOrder";
            this.NewOrder.Size = new System.Drawing.Size(126, 23);
            this.NewOrder.TabIndex = 0;
            this.NewOrder.Text = "Новый заказ";
            this.NewOrder.UseVisualStyleBackColor = true;
            this.NewOrder.Click += new System.EventHandler(this.NewOrder_Click);
            // 
            // labelPriceOrder
            // 
            this.labelPriceOrder.AutoSize = true;
            this.labelPriceOrder.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPriceOrder.ForeColor = System.Drawing.Color.Blue;
            this.labelPriceOrder.Location = new System.Drawing.Point(24, 406);
            this.labelPriceOrder.Name = "labelPriceOrder";
            this.labelPriceOrder.Size = new System.Drawing.Size(153, 21);
            this.labelPriceOrder.TabIndex = 10;
            this.labelPriceOrder.Text = "Стоимость заказа:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(874, 498);
            this.Controls.Add(this.labelPriceOrder);
            this.Controls.Add(this.gOrders);
            this.Controls.Add(this.gClients);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.listBoxStatus);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.listBoxOrders);
            this.Controls.Add(this.listBoxClients);
            this.Controls.Add(this.dataGridViewOrders);
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).EndInit();
            this.gClients.ResumeLayout(false);
            this.gOrders.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.ListBox listBoxClients;
        private System.Windows.Forms.ListBox listBoxOrders;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox listBoxStatus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Count;
        private System.Windows.Forms.DataGridViewTextBoxColumn Zena;
        private System.Windows.Forms.DataGridViewTextBoxColumn Itog;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox gClients;
        private System.Windows.Forms.Button EditClient;
        private System.Windows.Forms.Button NewClient;
        private System.Windows.Forms.GroupBox gOrders;
        private System.Windows.Forms.Button SaveListClients;
        private System.Windows.Forms.Button DeleteClient;
        private System.Windows.Forms.Button SaveAllListOrders;
        private System.Windows.Forms.Button zzz;
        private System.Windows.Forms.Button DeleteOrder;
        private System.Windows.Forms.Button NewOrder;
        private System.Windows.Forms.Button ListReadyOrders;
        private System.Windows.Forms.Label labelPriceOrder;
    }
}

