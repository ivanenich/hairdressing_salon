using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using hairdressing_salon.Models;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма для записи клиента на услугу
    /// </summary>
    public partial class BookingForm : Form
    {
        private ComboBox comboBarber;
        private ComboBox comboService;
        private DateTimePicker dateTimePicker;
        private ComboBox comboTimeSlots;
        private TextBox txtClientName;
        private TextBox txtClientContact;
        private Label lblBarberInfo;
        private Label lblServiceInfo;
        private Label lblRecommendedProducts;
        private ListBox listRecommendedProducts;
        private Button btnCreateBooking;
        private Button btnCancel;

        public BookingForm()
        {
            InitializeComponent();
            LoadData();
            LoadUserData();
        }

        private void LoadUserData()
        {
            // Если пользователь авторизован, заполняем его данные
            if (AuthService.IsLoggedIn)
            {
                var user = AuthService.CurrentUser;
                txtClientName.Text = user.Name;
                txtClientContact.Text = !string.IsNullOrWhiteSpace(user.Phone) ? user.Phone : user.Email;
            }
        }

        private void InitializeComponent()
        {
            this.comboBarber = new ComboBox();
            this.comboService = new ComboBox();
            this.dateTimePicker = new DateTimePicker();
            this.comboTimeSlots = new ComboBox();
            this.txtClientName = new TextBox();
            this.txtClientContact = new TextBox();
            this.lblBarberInfo = new Label();
            this.lblServiceInfo = new Label();
            this.lblRecommendedProducts = new Label();
            this.listRecommendedProducts = new ListBox();
            this.btnCreateBooking = new Button();
            this.btnCancel = new Button();

            // Настройка формы
            this.Text = "Запись на услугу";
            this.Size = new System.Drawing.Size(900, 700);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ModernStyles.BackgroundColor;

            // Заголовок
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 80;
            headerPanel.BackColor = ModernStyles.PrimaryColor;
            headerPanel.Paint += (s, e) =>
            {
                Panel p = s as Panel;
                if (p != null)
                {
                    using (LinearGradientBrush brush = ModernStyles.GetPrimaryGradient(p.ClientRectangle))
                    {
                        e.Graphics.FillRectangle(brush, p.ClientRectangle);
                    }
                }
            };
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "📅 Запись на услугу";
            lblHeader.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(20, 20);
            lblHeader.AutoSize = true;
            headerPanel.Controls.Add(lblHeader);

            // Мастер
            Label lblBarber = new Label();
            lblBarber.Text = "Выберите мастера:";
            lblBarber.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBarber.Location = new System.Drawing.Point(40, 110);
            lblBarber.Size = new System.Drawing.Size(150, 20);
            this.Controls.Add(lblBarber);

            this.comboBarber.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBarber.Location = new System.Drawing.Point(40, 135);
            this.comboBarber.Size = new System.Drawing.Size(300, 30);
            this.comboBarber.Font = new Font("Segoe UI", 9F);
            ModernStyles.StyleComboBox(this.comboBarber);
            this.comboBarber.SelectedIndexChanged += ComboBarber_SelectedIndexChanged;
            this.Controls.Add(this.comboBarber);

            this.lblBarberInfo.Location = new System.Drawing.Point(360, 135);
            this.lblBarberInfo.Size = new System.Drawing.Size(480, 60);
            this.lblBarberInfo.AutoSize = false;
            this.lblBarberInfo.Font = new Font("Segoe UI", 9F);
            this.Controls.Add(this.lblBarberInfo);

            // Услуга
            Label lblService = new Label();
            lblService.Text = "Выберите услугу:";
            lblService.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblService.Location = new System.Drawing.Point(40, 210);
            lblService.Size = new System.Drawing.Size(150, 20);
            this.Controls.Add(lblService);

            this.comboService.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboService.Location = new System.Drawing.Point(40, 235);
            this.comboService.Size = new System.Drawing.Size(300, 30);
            this.comboService.Font = new Font("Segoe UI", 9F);
            ModernStyles.StyleComboBox(this.comboService);
            this.comboService.SelectedIndexChanged += ComboService_SelectedIndexChanged;
            this.Controls.Add(this.comboService);

            this.lblServiceInfo.Location = new System.Drawing.Point(360, 235);
            this.lblServiceInfo.Size = new System.Drawing.Size(480, 50);
            this.lblServiceInfo.AutoSize = false;
            this.lblServiceInfo.Font = new Font("Segoe UI", 9F);
            this.Controls.Add(this.lblServiceInfo);

            // Дата
            Label lblDate = new Label();
            lblDate.Text = "Выберите дату:";
            lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDate.Location = new System.Drawing.Point(40, 310);
            lblDate.Size = new System.Drawing.Size(150, 20);
            this.Controls.Add(lblDate);

            this.dateTimePicker.Format = DateTimePickerFormat.Short;
            this.dateTimePicker.Location = new System.Drawing.Point(40, 335);
            this.dateTimePicker.Size = new System.Drawing.Size(250, 30);
            this.dateTimePicker.Font = new Font("Segoe UI", 9F);
            this.dateTimePicker.MinDate = DateTime.Today;
            this.dateTimePicker.ValueChanged += DateTimePicker_ValueChanged;
            this.Controls.Add(this.dateTimePicker);

            // Время
            Label lblTime = new Label();
            lblTime.Text = "Выберите время:";
            lblTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTime.Location = new System.Drawing.Point(40, 385);
            lblTime.Size = new System.Drawing.Size(150, 20);
            this.Controls.Add(lblTime);

            this.comboTimeSlots.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboTimeSlots.Location = new System.Drawing.Point(40, 410);
            this.comboTimeSlots.Size = new System.Drawing.Size(250, 30);
            this.comboTimeSlots.Font = new Font("Segoe UI", 9F);
            ModernStyles.StyleComboBox(this.comboTimeSlots);
            this.Controls.Add(this.comboTimeSlots);

            // Имя клиента
            Label lblClientName = new Label();
            lblClientName.Text = "Ваше имя:";
            lblClientName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblClientName.Location = new System.Drawing.Point(40, 460);
            lblClientName.Size = new System.Drawing.Size(150, 20);
            this.Controls.Add(lblClientName);

            this.txtClientName.Location = new System.Drawing.Point(40, 485);
            this.txtClientName.Size = new System.Drawing.Size(300, 30);
            this.txtClientName.Font = new Font("Segoe UI", 9F);
            this.txtClientName.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(this.txtClientName);

            // Контакт
            Label lblContact = new Label();
            lblContact.Text = "Телефон или email:";
            lblContact.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblContact.Location = new System.Drawing.Point(40, 535);
            lblContact.Size = new System.Drawing.Size(150, 20);
            this.Controls.Add(lblContact);

            this.txtClientContact.Location = new System.Drawing.Point(40, 560);
            this.txtClientContact.Size = new System.Drawing.Size(300, 30);
            this.txtClientContact.Font = new Font("Segoe UI", 9F);
            this.txtClientContact.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(this.txtClientContact);

            // Рекомендуемые товары (изюминка!)
            this.lblRecommendedProducts.Text = "Рекомендуемые товары:";
            this.lblRecommendedProducts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblRecommendedProducts.Location = new System.Drawing.Point(360, 310);
            this.lblRecommendedProducts.Size = new System.Drawing.Size(250, 20);
            this.Controls.Add(this.lblRecommendedProducts);

            this.listRecommendedProducts.Location = new System.Drawing.Point(360, 335);
            this.listRecommendedProducts.Size = new System.Drawing.Size(480, 255);
            this.listRecommendedProducts.Font = new Font("Segoe UI", 9F);
            this.listRecommendedProducts.Enabled = false;
            this.Controls.Add(this.listRecommendedProducts);

            // Кнопки
            this.btnCreateBooking.Text = "✅ Записаться";
            this.btnCreateBooking.Location = new System.Drawing.Point(600, 610);
            this.btnCreateBooking.Size = new System.Drawing.Size(150, 45);
            ModernStyles.StyleButton(this.btnCreateBooking, true);
            this.btnCreateBooking.Click += BtnCreateBooking_Click;
            this.Controls.Add(this.btnCreateBooking);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(760, 610);
            this.btnCancel.Size = new System.Drawing.Size(120, 45);
            ModernStyles.StyleButtonSecondary(this.btnCancel);
            this.btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(this.btnCancel);
        }

        private void LoadData()
        {
            // Загружаем мастеров
            comboBarber.Items.Clear();
            foreach (var barber in DataStorage.GetAllBarbers())
            {
                comboBarber.Items.Add(barber);
            }

            // Загружаем услуги
            comboService.Items.Clear();
            foreach (var service in DataStorage.GetAllServices())
            {
                comboService.Items.Add(service);
            }

            // Устанавливаем сегодняшнюю дату
            dateTimePicker.Value = DateTime.Today;
        }

        private void ComboBarber_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBarber.SelectedItem is Barber barber)
            {
                lblBarberInfo.Text = $"Опыт: {barber.ExperienceYears} лет\n{barber.Description}";
                UpdateTimeSlots();
            }
        }

        private void ComboService_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboService.SelectedItem is Service service)
            {
                lblServiceInfo.Text = $"Цена: {service.Price}₽\nДлительность: {service.DurationMinutes} мин.";
                UpdateTimeSlots();
                UpdateRecommendedProducts();
            }
        }

        private void DateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            UpdateTimeSlots();
        }

        private void UpdateTimeSlots()
        {
            comboTimeSlots.Items.Clear();

            if (comboBarber.SelectedItem is Barber barber && 
                comboService.SelectedItem is Service service)
            {
                var slots = BookingService.GetAvailableTimeSlots(
                    barber.Id, 
                    dateTimePicker.Value.Date, 
                    service.DurationMinutes);

                foreach (var slot in slots)
                {
                    comboTimeSlots.Items.Add(slot.ToString("HH:mm"));
                }

                if (slots.Count == 0)
                {
                    MessageBox.Show("На выбранную дату нет свободных слотов для этого мастера.", 
                        "Нет свободного времени", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void UpdateRecommendedProducts()
        {
            listRecommendedProducts.Items.Clear();

            if (comboService.SelectedItem is Service service)
            {
                var recommendations = BookingService.GetRecommendedProducts(service.Id);
                foreach (var product in recommendations)
                {
                    listRecommendedProducts.Items.Add($"{product.Name} - {product.Price}₽");
                }
            }
        }

        private void BtnCreateBooking_Click(object sender, EventArgs e)
        {
            // Валидация
            if (comboBarber.SelectedItem == null)
            {
                MessageBox.Show("Выберите мастера!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboService.SelectedItem == null)
            {
                MessageBox.Show("Выберите услугу!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboTimeSlots.SelectedItem == null)
            {
                MessageBox.Show("Выберите время!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                MessageBox.Show("Введите ваше имя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClientContact.Text))
            {
                MessageBox.Show("Введите контакт (телефон или email)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Создаём запись
            var barber = (Barber)comboBarber.SelectedItem;
            var service = (Service)comboService.SelectedItem;
            var timeSlot = comboTimeSlots.SelectedItem.ToString();
            var dateTime = dateTimePicker.Value.Date;
            var time = TimeSpan.Parse(timeSlot);
            dateTime = dateTime.Add(time);

            var booking = BookingService.CreateBooking(
                txtClientName.Text.Trim(),
                txtClientContact.Text.Trim(),
                barber.Id,
                service.Id,
                dateTime);

            if (booking == null)
            {
                MessageBox.Show("К сожалению, мастер занят в это время. Выберите другое время.", 
                    "Мастер занят", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                UpdateTimeSlots();
                return;
            }

            MessageBox.Show($"Запись успешно создана!\n\n" +
                          $"Мастер: {barber.Name}\n" +
                          $"Услуга: {service.Name}\n" +
                          $"Дата и время: {dateTime:dd.MM.yyyy HH:mm}\n" +
                          $"Цена: {service.Price}₽",
                "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }
    }
}

