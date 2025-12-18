using System;
using System.Windows.Forms;
using hairdressing_salon.Models;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма для добавления/редактирования мастера
    /// </summary>
    public partial class BarberEditForm : Form
    {
        private TextBox txtName;
        private TextBox txtSpecialization;
        private NumericUpDown numExperience;
        private TextBox txtDescription;
        private Button btnSave;
        private Button btnCancel;

        private Barber _barber;

        public BarberEditForm(Barber barber)
        {
            _barber = barber;
            InitializeComponent();
            if (_barber != null)
            {
                LoadBarberData();
            }
        }

        private void InitializeComponent()
        {
            this.txtName = new TextBox();
            this.txtSpecialization = new TextBox();
            this.numExperience = new NumericUpDown();
            this.txtDescription = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.Text = _barber == null ? "Добавить мастера" : "Редактировать мастера";
            this.Size = new System.Drawing.Size(700, 550);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Имя
            Label lblName = new Label();
            lblName.Text = "Имя:";
            lblName.Location = new System.Drawing.Point(20, 20);
            lblName.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lblName);

            this.txtName.Location = new System.Drawing.Point(20, 45);
            this.txtName.Size = new System.Drawing.Size(650, 25);
            this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.txtName);

            // Специализация
            Label lblSpecialization = new Label();
            lblSpecialization.Text = "Специализация:";
            lblSpecialization.Location = new System.Drawing.Point(20, 80);
            lblSpecialization.Size = new System.Drawing.Size(150, 20);
            lblSpecialization.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(lblSpecialization);

            this.txtSpecialization.Location = new System.Drawing.Point(20, 105);
            this.txtSpecialization.Size = new System.Drawing.Size(650, 25);
            this.txtSpecialization.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.txtSpecialization);

            // Опыт
            Label lblExperience = new Label();
            lblExperience.Text = "Опыт (лет):";
            lblExperience.Location = new System.Drawing.Point(20, 140);
            lblExperience.Size = new System.Drawing.Size(150, 20);
            lblExperience.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(lblExperience);

            this.numExperience.Location = new System.Drawing.Point(20, 165);
            this.numExperience.Size = new System.Drawing.Size(120, 25);
            this.numExperience.Minimum = 0;
            this.numExperience.Maximum = 50;
            this.numExperience.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.numExperience);

            // Описание
            Label lblDescription = new Label();
            lblDescription.Text = "Описание:";
            lblDescription.Location = new System.Drawing.Point(20, 200);
            lblDescription.Size = new System.Drawing.Size(150, 20);
            lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(lblDescription);

            this.txtDescription.Multiline = true;
            this.txtDescription.Location = new System.Drawing.Point(20, 225);
            this.txtDescription.Size = new System.Drawing.Size(650, 200);
            this.txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDescription.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(this.txtDescription);

            // Кнопки
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(480, 480);
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Click += BtnSave_Click;
            this.Controls.Add(this.btnSave);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(590, 480);
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(this.btnCancel);
        }

        private void LoadBarberData()
        {
            txtName.Text = _barber.Name;
            txtSpecialization.Text = _barber.Specialization;
            numExperience.Value = _barber.ExperienceYears;
            txtDescription.Text = _barber.Description;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите имя мастера!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_barber == null)
            {
                _barber = new Barber();
            }

            _barber.Name = txtName.Text.Trim();
            _barber.Specialization = txtSpecialization.Text.Trim();
            _barber.ExperienceYears = (int)numExperience.Value;
            _barber.Description = txtDescription.Text.Trim();

            if (_barber.Id == 0)
            {
                DataStorage.AddBarber(_barber);
            }
            else
            {
                DataStorage.UpdateBarber(_barber);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

