using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма входа в систему
    /// </summary>
    public partial class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Button btnCancel;
        private LinkLabel linkRegister;

        public bool IsLoggedIn { get; private set; } = false;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnRegister = new Button();
            this.btnCancel = new Button();
            this.linkRegister = new LinkLabel();

            this.Text = "Вход в систему";
            this.Size = new System.Drawing.Size(550, 400);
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
            lblTitle.Text = "🔐 Вход в систему";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(150, 25);
            lblTitle.AutoSize = true;
            headerPanel.Controls.Add(lblTitle);

            // Панель формы
            Panel formPanel = new Panel();
            formPanel.BackColor = Color.White;
            formPanel.Location = new Point(50, 120);
            formPanel.Size = new Size(450, 200);
            ModernStyles.StylePanel(formPanel, true);
            this.Controls.Add(formPanel);

            // Логин
            Label lblUsername = new Label();
            lblUsername.Text = "Логин:";
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.Location = new System.Drawing.Point(20, 30);
            lblUsername.Size = new System.Drawing.Size(100, 20);
            formPanel.Controls.Add(lblUsername);

            this.txtUsername.Location = new System.Drawing.Point(20, 55);
            this.txtUsername.Size = new System.Drawing.Size(410, 30);
            this.txtUsername.Font = new Font("Segoe UI", 9F);
            this.txtUsername.BorderStyle = BorderStyle.FixedSingle;
            formPanel.Controls.Add(this.txtUsername);

            // Пароль
            Label lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.Location = new System.Drawing.Point(20, 100);
            lblPassword.Size = new System.Drawing.Size(100, 20);
            formPanel.Controls.Add(lblPassword);

            this.txtPassword.Location = new System.Drawing.Point(20, 125);
            this.txtPassword.Size = new System.Drawing.Size(410, 30);
            this.txtPassword.Font = new Font("Segoe UI", 9F);
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtPassword.PasswordChar = '*';
            formPanel.Controls.Add(this.txtPassword);

            // Кнопка входа
            this.btnLogin.Text = "Войти";
            this.btnLogin.Location = new System.Drawing.Point(20, 170);
            this.btnLogin.Size = new System.Drawing.Size(130, 40);
            ModernStyles.StyleButton(this.btnLogin, true);
            this.btnLogin.Click += BtnLogin_Click;
            formPanel.Controls.Add(this.btnLogin);

            // Кнопка регистрации
            this.btnRegister.Text = "Регистрация";
            this.btnRegister.Location = new System.Drawing.Point(160, 170);
            this.btnRegister.Size = new System.Drawing.Size(130, 40);
            ModernStyles.StyleButton(this.btnRegister, false);
            this.btnRegister.Click += BtnRegister_Click;
            formPanel.Controls.Add(this.btnRegister);

            // Кнопка отмены
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(300, 170);
            this.btnCancel.Size = new System.Drawing.Size(130, 40);
            ModernStyles.StyleButtonSecondary(this.btnCancel);
            this.btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            formPanel.Controls.Add(this.btnCancel);

            // Тестовые данные
            Label lblTest = new Label();
            lblTest.Text = "Тест: admin/admin или user/user";
            lblTest.Font = new Font("Segoe UI", 8F);
            lblTest.ForeColor = ModernStyles.TextSecondary;
            lblTest.Location = new System.Drawing.Point(60, 330);
            lblTest.Size = new System.Drawing.Size(420, 15);
            this.Controls.Add(lblTest);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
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

            if (AuthService.Login(txtUsername.Text.Trim(), txtPassword.Text))
            {
                IsLoggedIn = true;
                MessageBox.Show($"Добро пожаловать, {AuthService.CurrentUser.Name}!", 
                    "Успешный вход", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            using (var registerForm = new RegisterForm())
            {
                if (registerForm.ShowDialog() == DialogResult.OK)
                {
                    // После регистрации автоматически входим
                    IsLoggedIn = true;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}

