using System;
using System.Windows.Forms;
using hairdressing_salon.Models;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма для добавления/редактирования услуги
    /// </summary>
    public partial class ServiceEditForm : Form
    {
        private TextBox txtName;
        private TextBox txtDescription;
        private NumericUpDown numPrice;
        private NumericUpDown numDuration;
        private Button btnSave;
        private Button btnCancel;

        private Service _service;

        public ServiceEditForm(Service service)
        {
            _service = service;
            InitializeComponent();
            if (_service != null)
            {
                LoadServiceData();
            }
        }

        private void InitializeComponent()
        {
            this.txtName = new TextBox();
            this.txtDescription = new TextBox();
            this.numPrice = new NumericUpDown();
            this.numDuration = new NumericUpDown();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.Text = _service == null ? "Добавить услугу" : "Редактировать услугу";
            this.Size = new System.Drawing.Size(700, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Название
            Label lblName = new Label();
            lblName.Text = "Название:";
            lblName.Location = new System.Drawing.Point(20, 20);
            lblName.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lblName);

            this.txtName.Location = new System.Drawing.Point(20, 45);
            this.txtName.Size = new System.Drawing.Size(650, 25);
            this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.txtName);

            // Описание
            Label lblDescription = new Label();
            lblDescription.Text = "Описание:";
            lblDescription.Location = new System.Drawing.Point(20, 80);
            lblDescription.Size = new System.Drawing.Size(150, 20);
            lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(lblDescription);

            this.txtDescription.Location = new System.Drawing.Point(20, 105);
            this.txtDescription.Size = new System.Drawing.Size(650, 25);
            this.txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.txtDescription);

            // Цена
            Label lblPrice = new Label();
            lblPrice.Text = "Цена (₽):";
            lblPrice.Location = new System.Drawing.Point(20, 140);
            lblPrice.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lblPrice);

            this.numPrice.Location = new System.Drawing.Point(20, 165);
            this.numPrice.Size = new System.Drawing.Size(250, 25);
            this.numPrice.Minimum = 0;
            this.numPrice.Maximum = 100000;
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.numPrice);

            // Длительность
            Label lblDuration = new Label();
            lblDuration.Text = "Длительность (мин):";
            lblDuration.Location = new System.Drawing.Point(290, 140);
            lblDuration.Size = new System.Drawing.Size(180, 20);
            lblDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(lblDuration);

            this.numDuration.Location = new System.Drawing.Point(290, 165);
            this.numDuration.Size = new System.Drawing.Size(120, 25);
            this.numDuration.Minimum = 15;
            this.numDuration.Maximum = 300;
            this.numDuration.Increment = 15;
            this.numDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.numDuration);

            // Кнопки
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(480, 430);
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Click += BtnSave_Click;
            this.Controls.Add(this.btnSave);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(590, 430);
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(this.btnCancel);
        }

        private void LoadServiceData()
        {
            txtName.Text = _service.Name;
            txtDescription.Text = _service.Description;
            numPrice.Value = _service.Price;
            numDuration.Value = _service.DurationMinutes;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название услуги!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_service == null)
            {
                _service = new Service();
            }

            _service.Name = txtName.Text.Trim();
            _service.Description = txtDescription.Text.Trim();
            _service.Price = numPrice.Value;
            _service.DurationMinutes = (int)numDuration.Value;

            if (_service.Id == 0)
            {
                DataStorage.AddService(_service);
            }
            else
            {
                DataStorage.UpdateService(_service);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

