using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using hairdressing_salon.Models;

namespace hairdressing_salon.Services
{
    /// <summary>
    /// Класс для современного стиля приложения
    /// </summary>
    public static class ModernStyles
    {
        // Цветовая палитра
        public static Color PrimaryColor = Color.FromArgb(0, 120, 215);      // Синий
        public static Color SecondaryColor = Color.FromArgb(106, 90, 205);    // Фиолетовый
        public static Color AccentColor = Color.FromArgb(0, 184, 148);       // Зеленый
        public static Color DangerColor = Color.FromArgb(220, 53, 69);        // Красный
        public static Color WarningColor = Color.FromArgb(255, 193, 7);       // Желтый
        public static Color BackgroundColor = Color.FromArgb(248, 249, 250);  // Светло-серый
        public static Color CardBackground = Color.White;
        public static Color TextPrimary = Color.FromArgb(33, 37, 41);
        public static Color TextSecondary = Color.FromArgb(108, 117, 125);
        public static Color BorderColor = Color.FromArgb(222, 226, 230);

        // Градиенты
        public static LinearGradientBrush GetPrimaryGradient(Rectangle rect)
        {
            return new LinearGradientBrush(rect, PrimaryColor, SecondaryColor, 90f);
        }

        public static LinearGradientBrush GetAccentGradient(Rectangle rect)
        {
            return new LinearGradientBrush(rect, AccentColor, Color.FromArgb(0, 150, 120), 90f);
        }

        // Стилизация кнопок
        public static void StyleButton(Button btn, bool isPrimary = true, bool isRounded = true)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = isPrimary ? PrimaryColor : Color.White;
            btn.ForeColor = isPrimary ? Color.White : TextPrimary;
            btn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Padding = new Padding(10, 5, 10, 5);

            if (isRounded)
            {
                btn.Paint += (s, e) =>
                {
                    Button button = s as Button;
                    if (button != null && button.ClientRectangle.Width > 0 && button.ClientRectangle.Height > 0)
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
        }

        public static void StyleButtonSecondary(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = BorderColor;
            btn.BackColor = Color.White;
            btn.ForeColor = TextPrimary;
            btn.Font = new Font("Segoe UI", 9F);
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleButtonSuccess(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = AccentColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleButtonDanger(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = DangerColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9F);
            btn.Cursor = Cursors.Hand;
        }

        // Стилизация панелей
        public static void StylePanel(Panel panel, bool hasShadow = false)
        {
            panel.BackColor = CardBackground;
            panel.BorderStyle = BorderStyle.None;
            
            if (hasShadow)
            {
                panel.Paint += (s, e) =>
                {
                    Panel p = s as Panel;
                    if (p != null)
                    {
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        using (GraphicsPath path = GetRoundedRectangle(p.ClientRectangle, 8))
                        {
                            // Тень
                            Rectangle shadowRect = p.ClientRectangle;
                            shadowRect.Offset(2, 2);
                            using (GraphicsPath shadowPath = GetRoundedRectangle(shadowRect, 8))
                            {
                                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
                                {
                                    e.Graphics.FillPath(shadowBrush, shadowPath);
                                }
                            }
                            // Панель
                            using (SolidBrush brush = new SolidBrush(p.BackColor))
                            {
                                e.Graphics.FillPath(brush, path);
                            }
                            using (Pen pen = new Pen(BorderColor, 1))
                            {
                                e.Graphics.DrawPath(pen, path);
                            }
                        }
                    }
                };
            }
        }

        // Стилизация текстовых полей
        public static void StyleTextBox(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.White;
            txt.ForeColor = TextPrimary;
            txt.Font = new Font("Segoe UI", 9F);
            txt.BorderStyle = BorderStyle.None;
            txt.BackColor = Color.White;
        }

        // Стилизация ComboBox
        public static void StyleComboBox(ComboBox combo)
        {
            combo.FlatStyle = FlatStyle.Flat;
            combo.Font = new Font("Segoe UI", 9F);
            combo.ForeColor = TextPrimary;
        }

        // Создание закругленного прямоугольника
        public static GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(rect.Location, size);

            // Верхний левый угол
            path.AddArc(arc, 180, 90);
            // Верхний правый угол
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);
            // Нижний правый угол
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            // Нижний левый угол
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();

            return path;
        }

        // Создание карточки товара
        public static Panel CreateProductCard(Product product, EventHandler onClick, EventHandler onAddToCart)
        {
            Panel card = new Panel();
            card.Size = new Size(200, 320);
            card.BackColor = CardBackground;
            card.Margin = new Padding(10);
            card.Cursor = Cursors.Hand;

            // Тень и закругление
            card.Paint += (s, e) =>
            {
                Panel p = s as Panel;
                if (p != null)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    Rectangle shadowRect = p.ClientRectangle;
                    shadowRect.Offset(2, 2);
                    using (GraphicsPath shadowPath = GetRoundedRectangle(shadowRect, 8))
                    {
                        using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                        {
                            e.Graphics.FillPath(shadowBrush, shadowPath);
                        }
                    }
                    using (GraphicsPath path = GetRoundedRectangle(p.ClientRectangle, 8))
                    {
                        using (SolidBrush brush = new SolidBrush(p.BackColor))
                        {
                            e.Graphics.FillPath(brush, path);
                        }
                        using (Pen pen = new Pen(BorderColor, 1))
                        {
                            e.Graphics.DrawPath(pen, path);
                        }
                    }
                }
            };

            // Изображение товара
            PictureBox picBox = new PictureBox();
            picBox.Size = new Size(180, 150);
            picBox.Location = new Point(10, 10);
            picBox.SizeMode = PictureBoxSizeMode.Zoom;
            picBox.BackColor = BackgroundColor;
            picBox.BorderStyle = BorderStyle.None;
            if (!string.IsNullOrEmpty(product.ImageUrl) && System.IO.File.Exists(product.ImageUrl))
            {
                try
                {
                    picBox.Image = Image.FromFile(product.ImageUrl);
                }
                catch { }
            }
            card.Controls.Add(picBox);

            // Название товара
            Label lblName = new Label();
            lblName.Text = product.Name;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblName.ForeColor = TextPrimary;
            lblName.Location = new Point(10, 170);
            lblName.Size = new Size(180, 25);
            lblName.AutoEllipsis = true;
            card.Controls.Add(lblName);

            // Категория
            Label lblCategory = new Label();
            lblCategory.Text = product.Category;
            lblCategory.Font = new Font("Segoe UI", 8F);
            lblCategory.ForeColor = TextSecondary;
            lblCategory.Location = new Point(10, 195);
            lblCategory.Size = new Size(180, 15);
            card.Controls.Add(lblCategory);

            // Цена
            Label lblPrice = new Label();
            lblPrice.Text = $"{product.Price:N0} ₽";
            lblPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPrice.ForeColor = PrimaryColor;
            lblPrice.Location = new Point(10, 220);
            lblPrice.Size = new Size(180, 25);
            card.Controls.Add(lblPrice);

            // Кнопка "В корзину"
            Button btnAdd = new Button();
            btnAdd.Text = "В корзину";
            btnAdd.Size = new Size(180, 35);
            btnAdd.Location = new Point(10, 255);
            StyleButtonSuccess(btnAdd);
            btnAdd.Click += onAddToCart;
            btnAdd.Tag = product;
            card.Controls.Add(btnAdd);

            // Клик по карточке
            card.Click += onClick;
            foreach (Control ctrl in card.Controls)
            {
                ctrl.Click += onClick;
                ctrl.Tag = product;
            }

            return card;
        }

        // Стилизация заголовка формы
        public static Panel CreateHeaderPanel(string title, string subtitle = "")
        {
            Panel header = new Panel();
            header.Height = 80;
            header.Dock = DockStyle.Top;
            header.BackColor = PrimaryColor;

            header.Paint += (s, e) =>
            {
                Panel p = s as Panel;
                if (p != null)
                {
                    using (LinearGradientBrush brush = GetPrimaryGradient(p.ClientRectangle))
                    {
                        e.Graphics.FillRectangle(brush, p.ClientRectangle);
                    }
                }
            };

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.AutoSize = true;
            header.Controls.Add(lblTitle);

            if (!string.IsNullOrEmpty(subtitle))
            {
                Label lblSubtitle = new Label();
                lblSubtitle.Text = subtitle;
                lblSubtitle.Font = new Font("Segoe UI", 10F);
                lblSubtitle.ForeColor = Color.FromArgb(200, 255, 255, 255);
                lblSubtitle.Location = new Point(20, 45);
                lblSubtitle.AutoSize = true;
                header.Controls.Add(lblSubtitle);
            }

            return header;
        }
    }
}

