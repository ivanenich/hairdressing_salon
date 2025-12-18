using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Главная форма приложения - меню навигации
    /// </summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            StyleForm();
            UpdateUI();
        }

        private void StyleForm()
        {
            // Стилизация заголовка с градиентом
            panelHeader.Paint += (s, e) =>
            {
                Panel p = s as Panel;
                if (p != null)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        p.ClientRectangle,
                        Color.FromArgb(0, 120, 215),
                        Color.FromArgb(106, 90, 205),
                        90f))
                    {
                        e.Graphics.FillRectangle(brush, p.ClientRectangle);
                    }
                }
            };

            // Закругление кнопок
            StyleButtonRounded(btnBooking);
            StyleButtonRounded(btnProducts);
            StyleButtonRounded(btnMyBookings);
            StyleButtonRounded(btnCart);
            StyleButtonRounded(btnAdmin);
            StyleButtonRounded(btnLogin);
        }

        private void StyleButtonRounded(Button btn)
        {
            btn.Paint += (s, e) =>
            {
                Button button = s as Button;
                if (button != null)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = GetRoundedRectangle(button.ClientRectangle, 8))
                    {
                        button.Region = new Region(path);
                        using (SolidBrush brush = new SolidBrush(button.BackColor))
                        {
                            e.Graphics.FillPath(brush, path);
                        }
                        TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, button.ForeColor,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                }
            };
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(rect.Location, size);

            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();

            return path;
        }

        private void UpdateUI()
        {
            // Обновляем информацию о пользователе
            if (AuthService.IsLoggedIn)
            {
                lblUserInfo.Text = $"Пользователь: {AuthService.CurrentUser.Name}";
                btnLogin.Text = "Выйти";
                btnCart.Enabled = true;
                btnMyBookings.Enabled = true;
                // Показываем кнопку администрирования только администраторам
                btnAdmin.Visible = AuthService.IsAdmin;
                btnAdmin.Enabled = AuthService.IsAdmin;
            }
            else
            {
                lblUserInfo.Text = "Не авторизован";
                btnLogin.Text = "Войти";
                btnCart.Enabled = false;
                btnMyBookings.Enabled = false;
                // Скрываем кнопку администрирования для неавторизованных
                btnAdmin.Visible = false;
                btnAdmin.Enabled = false;
            }
        }

        private void btnBooking_Click(object sender, EventArgs e)
        {
            // Открываем форму записи
            using (var bookingForm = new BookingForm())
            {
                bookingForm.ShowDialog();
            }
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            // Открываем форму витрины товаров
            using (var productsForm = new ProductsForm())
            {
                productsForm.ShowDialog();
            }
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            // Проверяем права администратора
            if (!AuthService.IsAdmin)
            {
                MessageBox.Show("Доступ запрещён. Требуются права администратора.", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Открываем админ-панель
            using (var adminForm = new AdminForm())
            {
                adminForm.ShowDialog();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (AuthService.IsLoggedIn)
            {
                // Выход
                if (MessageBox.Show("Выйти из системы?", "Подтверждение", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AuthService.Logout();
                    UpdateUI();
                }
            }
            else
            {
                // Вход
                using (var loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() == DialogResult.OK)
                    {
                        UpdateUI();
                    }
                }
            }
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            if (!AuthService.IsLoggedIn)
            {
                MessageBox.Show("Необходимо войти в систему!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var cartForm = new CartForm())
            {
                cartForm.ShowDialog();
            }
        }

        private void btnMyBookings_Click(object sender, EventArgs e)
        {
            if (!AuthService.IsLoggedIn)
            {
                MessageBox.Show("Необходимо войти в систему!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var myBookingsForm = new MyBookingsForm())
            {
                myBookingsForm.ShowDialog();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
