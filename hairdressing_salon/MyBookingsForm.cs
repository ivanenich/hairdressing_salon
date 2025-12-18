using System;
using System.Linq;
using System.Windows.Forms;
using hairdressing_salon.Models;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма просмотра записей пользователя
    /// </summary>
    public partial class MyBookingsForm : Form
    {
        private ListBox listBookings;
        private TextBox txtBookingDetails;
        private Button btnCancel;
        private Button btnClose;

        public MyBookingsForm()
        {
            InitializeComponent();
            LoadBookings();
        }

        private void InitializeComponent()
        {
            this.listBookings = new ListBox();
            this.txtBookingDetails = new TextBox();
            this.btnCancel = new Button();
            this.btnClose = new Button();

            this.Text = "Мои записи";
            this.Size = new System.Drawing.Size(1000, 700);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "Мои записи";
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 20);
            lblTitle.Size = new System.Drawing.Size(200, 25);
            this.Controls.Add(lblTitle);

            // Список записей
            Label lblBookings = new Label();
            lblBookings.Text = "Записи:";
            lblBookings.Location = new System.Drawing.Point(20, 60);
            lblBookings.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lblBookings);

            this.listBookings.Location = new System.Drawing.Point(20, 85);
            this.listBookings.Size = new System.Drawing.Size(400, 500);
            this.listBookings.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.listBookings.SelectedIndexChanged += ListBookings_SelectedIndexChanged;
            this.Controls.Add(this.listBookings);

            // Детали записи
            Label lblDetails = new Label();
            lblDetails.Text = "Детали записи:";
            lblDetails.Location = new System.Drawing.Point(440, 60);
            lblDetails.Size = new System.Drawing.Size(200, 20);
            lblDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(lblDetails);

            this.txtBookingDetails.Multiline = true;
            this.txtBookingDetails.ReadOnly = true;
            this.txtBookingDetails.ScrollBars = ScrollBars.Vertical;
            this.txtBookingDetails.Location = new System.Drawing.Point(440, 85);
            this.txtBookingDetails.Size = new System.Drawing.Size(530, 500);
            this.txtBookingDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.txtBookingDetails);

            // Кнопка отменить запись
            this.btnCancel.Text = "Отменить запись";
            this.btnCancel.Location = new System.Drawing.Point(440, 600);
            this.btnCancel.Size = new System.Drawing.Size(180, 40);
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(this.btnCancel);

            // Кнопка закрыть
            this.btnClose.Text = "Закрыть";
            this.btnClose.Location = new System.Drawing.Point(850, 630);
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(this.btnClose);
        }

        private void LoadBookings()
        {
            listBookings.Items.Clear();
            txtBookingDetails.Text = "";

            if (!AuthService.IsLoggedIn)
            {
                MessageBox.Show("Необходимо войти в систему!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            var bookings = DataStorage.GetBookingsByUserId(AuthService.CurrentUser.Id);
            
            if (bookings.Count == 0)
            {
                listBookings.Items.Add("У вас пока нет записей");
                btnCancel.Enabled = false;
            }
            else
            {
                foreach (var booking in bookings)
                {
                    listBookings.Items.Add(booking);
                }
                btnCancel.Enabled = true;
            }
        }

        private void ListBookings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBookings.SelectedItem is Booking booking)
            {
                var barber = DataStorage.GetBarber(booking.BarberId);
                var service = DataStorage.GetService(booking.ServiceId);

                txtBookingDetails.Text = $"Запись #{booking.Id}\n\n" +
                                       $"Клиент: {booking.ClientName}\n" +
                                       $"Контакт: {booking.ClientContact}\n\n" +
                                       $"Мастер: {barber?.Name ?? "Не найден"}\n" +
                                       $"Услуга: {service?.Name ?? "Не найдена"}\n" +
                                       $"Цена: {service?.Price ?? 0}₽\n" +
                                       $"Длительность: {service?.DurationMinutes ?? 0} мин.\n\n" +
                                       $"Дата и время: {booking.DateTime:dd.MM.yyyy HH:mm}\n" +
                                       $"Адрес: проспект Маршала Жукова, 54к6\n" +
                                       $"Статус: {booking.Status}";
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (listBookings.SelectedItem is Booking booking)
            {
                if (booking.Status == "Завершено" || booking.Status == "Отменено")
                {
                    MessageBox.Show("Нельзя отменить завершённую или уже отменённую запись!", 
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Отменить запись на {booking.DateTime:dd.MM.yyyy HH:mm}?", 
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    booking.Status = "Отменено";
                    DataStorage.UpdateBooking(booking);
                    LoadBookings();
                    MessageBox.Show("Запись отменена.", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для отмены!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

