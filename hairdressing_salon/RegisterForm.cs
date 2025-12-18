using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма регистрации нового пользователя
    /// </summary>
    public partial class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtPasswordConfirm;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private Button btnRegister;
        private Button btnCancel;

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.txtPasswordConfirm = new TextBox();
            this.txtName = new TextBox();
            this.txtEmail = new TextBox();
            this.txtPhone = new TextBox();
            this.btnRegister = new Button();
            this.btnCancel = new Button();

            this.Text = "Регистрация";
            this.Size = new System.Drawing.Size(700, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ModernStyles.BackgroundColor;

            // Заголовок с градиентом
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

            Label lblTitle = new Label();
            lblTitle.Text = "📝 Регистрация нового пользователя";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 25);
            lblTitle.AutoSize = true;
            headerPanel.Controls.Add(lblTitle);

            int yPos = 100;

            // Панель формы
            Panel formPanel = new Panel();
            formPanel.BackColor = Color.White;
            formPanel.Location = new Point(50, 100);
            formPanel.Size = new Size(600, 350);
            ModernStyles.StylePanel(formPanel, true);
            this.Controls.Add(formPanel);

            // Левая колонка
            int leftCol = 20;
            int rightCol = 320;
            int fieldHeight = 50;
            yPos = 20;

            // Логин (левая колонка)
            Label lblUsername = new Label();
            lblUsername.Text = "Логин:";
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.Location = new System.Drawing.Point(leftCol, yPos);
            lblUsername.Size = new System.Drawing.Size(100, 20);
            formPanel.Controls.Add(lblUsername);

            this.txtUsername.Location = new System.Drawing.Point(leftCol, yPos + 20);
            this.txtUsername.Size = new System.Drawing.Size(280, 25);
            this.txtUsername.Font = new Font("Segoe UI", 9F);
            this.txtUsername.BorderStyle = BorderStyle.FixedSingle;
            formPanel.Controls.Add(this.txtUsername);

            // Имя (правая колонка)
            Label lblName = new Label();
            lblName.Text = "Имя:";
            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblName.Location = new System.Drawing.Point(rightCol, yPos);
            lblName.Size = new System.Drawing.Size(100, 20);
            formPanel.Controls.Add(lblName);

            this.txtName.Location = new System.Drawing.Point(rightCol, yPos + 20);
            this.txtName.Size = new System.Drawing.Size(280, 25);
            this.txtName.Font = new Font("Segoe UI", 9F);
            this.txtName.BorderStyle = BorderStyle.FixedSingle;
            formPanel.Controls.Add(this.txtName);
            yPos += fieldHeight;

            // Пароль (левая колонка)
            Label lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.Location = new System.Drawing.Point(leftCol, yPos);
            lblPassword.Size = new System.Drawing.Size(100, 20);
            formPanel.Controls.Add(lblPassword);

            this.txtPassword.Location = new System.Drawing.Point(leftCol, yPos + 20);
            this.txtPassword.Size = new System.Drawing.Size(280, 25);
            this.txtPassword.Font = new Font("Segoe UI", 9F);
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtPassword.PasswordChar = '*';
            formPanel.Controls.Add(this.txtPassword);

            // Email (правая колонка)
            Label lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.Location = new System.Drawing.Point(rightCol, yPos);
            lblEmail.Size = new System.Drawing.Size(100, 20);
            formPanel.Controls.Add(lblEmail);

            this.txtEmail.Location = new System.Drawing.Point(rightCol, yPos + 20);
            this.txtEmail.Size = new System.Drawing.Size(280, 25);
            this.txtEmail.Font = new Font("Segoe UI", 9F);
            this.txtEmail.BorderStyle = BorderStyle.FixedSingle;
            formPanel.Controls.Add(this.txtEmail);
            yPos += fieldHeight;

            // Подтверждение пароля (левая колонка)
            Label lblPasswordConfirm = new Label();
            lblPasswordConfirm.Text = "Подтвердите пароль:";
            lblPasswordConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPasswordConfirm.Location = new System.Drawing.Point(leftCol, yPos);
            lblPasswordConfirm.Size = new System.Drawing.Size(150, 20);
            formPanel.Controls.Add(lblPasswordConfirm);

            this.txtPasswordConfirm.Location = new System.Drawing.Point(leftCol, yPos + 20);
            this.txtPasswordConfirm.Size = new System.Drawing.Size(280, 25);
            this.txtPasswordConfirm.Font = new Font("Segoe UI", 9F);
            this.txtPasswordConfirm.BorderStyle = BorderStyle.FixedSingle;
            this.txtPasswordConfirm.PasswordChar = '*';
            formPanel.Controls.Add(this.txtPasswordConfirm);

            // Телефон (правая колонка)
            Label lblPhone = new Label();
            lblPhone.Text = "Телефон:";
            lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPhone.Location = new System.Drawing.Point(rightCol, yPos);
            lblPhone.Size = new System.Drawing.Size(100, 20);
            formPanel.Controls.Add(lblPhone);

            this.txtPhone.Location = new System.Drawing.Point(rightCol, yPos + 20);
            this.txtPhone.Size = new System.Drawing.Size(280, 25);
            this.txtPhone.Font = new Font("Segoe UI", 9F);
            this.txtPhone.BorderStyle = BorderStyle.FixedSingle;
            formPanel.Controls.Add(this.txtPhone);
            yPos += fieldHeight + 10;

            // Кнопки
            this.btnRegister.Text = "Зарегистрироваться";
            this.btnRegister.Location = new System.Drawing.Point(200, yPos);
            this.btnRegister.Size = new System.Drawing.Size(180, 40);
            ModernStyles.StyleButton(this.btnRegister, true);
            this.btnRegister.Click += BtnRegister_Click;
            formPanel.Controls.Add(this.btnRegister);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(390, yPos);
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            ModernStyles.StyleButtonSecondary(this.btnCancel);
            this.btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            formPanel.Controls.Add(this.btnCancel);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtPasswordConfirm.Text)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите имя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) && string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите email или телефон!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Регистрация
            string contact = !string.IsNullOrWhiteSpace(txtPhone.Text) ? txtPhone.Text.Trim() : txtEmail.Text.Trim();
            
            if (AuthService.Register(txtUsername.Text.Trim(), txtPassword.Text, 
                txtName.Text.Trim(), txtEmail.Text.Trim(), txtPhone.Text.Trim()))
            {
                MessageBox.Show("Регистрация успешна! Вы автоматически вошли в систему.", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

