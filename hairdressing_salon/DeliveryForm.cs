using System;
using System.Windows.Forms;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма оформления доставки
    /// </summary>
    public partial class DeliveryForm : Form
    {
        private TextBox txtAddress;
        private TextBox txtPhone;
        private TextBox txtComments;
        private Button btnConfirm;
        private Button btnCancel;

        public string DeliveryAddress { get; private set; }

        public DeliveryForm()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void InitializeComponent()
        {
            this.txtAddress = new TextBox();
            this.txtPhone = new TextBox();
            this.txtComments = new TextBox();
            this.btnConfirm = new Button();
            this.btnCancel = new Button();

            this.Text = "Оформление доставки";
            this.Size = new System.Drawing.Size(900, 700);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "Оформление доставки";
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(30, 20);
            lblTitle.Size = new System.Drawing.Size(500, 30);
            this.Controls.Add(lblTitle);

            // Адрес доставки
            Label lblAddress = new Label();
            lblAddress.Text = "Адрес доставки:";
            lblAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            lblAddress.Location = new System.Drawing.Point(30, 70);
            lblAddress.Size = new System.Drawing.Size(250, 25);
            this.Controls.Add(lblAddress);

            this.txtAddress.Multiline = true;
            this.txtAddress.Location = new System.Drawing.Point(30, 100);
            this.txtAddress.Size = new System.Drawing.Size(830, 100);
            this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtAddress.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(this.txtAddress);

            // Подсказка для адреса
            Label lblAddressHint = new Label();
            lblAddressHint.Text = "Пример: г. Москва, ул. Ленина, д. 10, кв. 25";
            lblAddressHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lblAddressHint.ForeColor = System.Drawing.Color.Gray;
            lblAddressHint.Location = new System.Drawing.Point(30, 205);
            lblAddressHint.Size = new System.Drawing.Size(830, 20);
            this.Controls.Add(lblAddressHint);

            // Телефон для связи
            Label lblPhone = new Label();
            lblPhone.Text = "Телефон для связи:";
            lblPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            lblPhone.Location = new System.Drawing.Point(30, 240);
            lblPhone.Size = new System.Drawing.Size(250, 25);
            this.Controls.Add(lblPhone);

            this.txtPhone.Location = new System.Drawing.Point(30, 270);
            this.txtPhone.Size = new System.Drawing.Size(830, 30);
            this.txtPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Controls.Add(this.txtPhone);

            // Подсказка для телефона
            Label lblPhoneHint = new Label();
            lblPhoneHint.Text = "Пример: +7 (999) 123-45-67";
            lblPhoneHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lblPhoneHint.ForeColor = System.Drawing.Color.Gray;
            lblPhoneHint.Location = new System.Drawing.Point(30, 305);
            lblPhoneHint.Size = new System.Drawing.Size(830, 20);
            this.Controls.Add(lblPhoneHint);

            // Комментарии
            Label lblComments = new Label();
            lblComments.Text = "Комментарии к заказу (необязательно):";
            lblComments.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            lblComments.Location = new System.Drawing.Point(30, 340);
            lblComments.Size = new System.Drawing.Size(400, 25);
            this.Controls.Add(lblComments);

            this.txtComments.Multiline = true;
            this.txtComments.Location = new System.Drawing.Point(30, 370);
            this.txtComments.Size = new System.Drawing.Size(830, 120);
            this.txtComments.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtComments.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(this.txtComments);

            // Подсказка для комментариев
            Label lblCommentsHint = new Label();
            lblCommentsHint.Text = "Укажите удобное время доставки, подъезд, этаж и другую важную информацию";
            lblCommentsHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lblCommentsHint.ForeColor = System.Drawing.Color.Gray;
            lblCommentsHint.Location = new System.Drawing.Point(30, 495);
            lblCommentsHint.Size = new System.Drawing.Size(830, 20);
            this.Controls.Add(lblCommentsHint);

            // Кнопка подтверждения
            this.btnConfirm.Text = "Подтвердить заказ";
            this.btnConfirm.Location = new System.Drawing.Point(500, 630);
            this.btnConfirm.Size = new System.Drawing.Size(180, 45);
            this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Click += BtnConfirm_Click;
            this.Controls.Add(this.btnConfirm);

            // Кнопка отмены
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(700, 630);
            this.btnCancel.Size = new System.Drawing.Size(110, 45);
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(this.btnCancel);
        }

        private void LoadUserData()
        {
            if (AuthService.IsLoggedIn)
            {
                var user = AuthService.CurrentUser;
                if (!string.IsNullOrWhiteSpace(user.Phone))
                {
                    txtPhone.Text = user.Phone;
                }
            }
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Введите адрес доставки!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон для связи!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            DeliveryAddress = txtAddress.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

