using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using hairdressing_salon.Models;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма витрины товаров
    /// </summary>
    public partial class ProductsForm : Form
    {
        private FlowLayoutPanel panelProducts;
        private TextBox txtProductDetails;
        private ComboBox comboCategory;
        private Button btnShowAll;
        private Button btnClose;
        private Button btnAddToCart;
        private PictureBox pictureBoxProduct;
        private Product selectedProduct;
        private Panel panelDetails;
        private VScrollBar scrollBar;

        public ProductsForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.panelProducts = new FlowLayoutPanel();
            this.txtProductDetails = new TextBox();
            this.comboCategory = new ComboBox();
            this.btnShowAll = new Button();
            this.btnClose = new Button();
            this.btnAddToCart = new Button();
            this.pictureBoxProduct = new PictureBox();
            this.panelDetails = new Panel();
            this.scrollBar = new VScrollBar();

            // Настройка формы
            this.Text = "Витрина товаров";
            this.Size = new System.Drawing.Size(1200, 850);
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
            lblHeader.Text = "🛍️ Каталог товаров";
            lblHeader.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(20, 20);
            lblHeader.AutoSize = true;
            headerPanel.Controls.Add(lblHeader);

            // Панель фильтров
            Panel filterPanel = new Panel();
            filterPanel.BackColor = Color.White;
            filterPanel.Location = new Point(0, 80);
            filterPanel.Size = new Size(1200, 60);
            filterPanel.Dock = DockStyle.Top;
            this.Controls.Add(filterPanel);

            // Категории
            Label lblCategory = new Label();
            lblCategory.Text = "Категория:";
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.Location = new System.Drawing.Point(20, 20);
            lblCategory.Size = new System.Drawing.Size(100, 20);
            filterPanel.Controls.Add(lblCategory);

            this.comboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboCategory.Location = new System.Drawing.Point(20, 40);
            this.comboCategory.Size = new System.Drawing.Size(200, 25);
            this.comboCategory.Font = new Font("Segoe UI", 9F);
            this.comboCategory.Items.Add("Все категории");
            foreach (var category in DataStorage.GetAllCategories())
            {
                this.comboCategory.Items.Add(category);
            }
            this.comboCategory.SelectedIndex = 0;
            this.comboCategory.SelectedIndexChanged += ComboCategory_SelectedIndexChanged;
            filterPanel.Controls.Add(this.comboCategory);

            this.btnShowAll.Text = "Показать все";
            this.btnShowAll.Location = new System.Drawing.Point(240, 40);
            this.btnShowAll.Size = new System.Drawing.Size(120, 25);
            this.btnShowAll.Font = new Font("Segoe UI", 9F);
            ModernStyles.StyleButtonSecondary(this.btnShowAll);
            this.btnShowAll.Click += BtnShowAll_Click;
            filterPanel.Controls.Add(this.btnShowAll);

            // Панель с товарами (карточки)
            this.panelProducts.Location = new System.Drawing.Point(20, 150);
            this.panelProducts.Size = new System.Drawing.Size(700, 650);
            this.panelProducts.AutoScroll = true;
            this.panelProducts.FlowDirection = FlowDirection.LeftToRight;
            this.panelProducts.WrapContents = true;
            this.panelProducts.BackColor = ModernStyles.BackgroundColor;
            this.Controls.Add(this.panelProducts);

            // Панель деталей товара (справа)
            this.panelDetails.Location = new System.Drawing.Point(740, 150);
            this.panelDetails.Size = new System.Drawing.Size(440, 650);
            ModernStyles.StylePanel(this.panelDetails, true);
            this.Controls.Add(this.panelDetails);

            // Изображение товара
            this.pictureBoxProduct.SizeMode = PictureBoxSizeMode.Zoom;
            this.pictureBoxProduct.Location = new System.Drawing.Point(10, 10);
            this.pictureBoxProduct.Size = new System.Drawing.Size(320, 200);
            this.pictureBoxProduct.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBoxProduct.BackColor = Color.White;
            this.panelDetails.Controls.Add(this.pictureBoxProduct);

            // Детали товара
            Label lblDetails = new Label();
            lblDetails.Text = "Описание:";
            lblDetails.Location = new System.Drawing.Point(10, 220);
            lblDetails.Size = new System.Drawing.Size(100, 20);
            this.panelDetails.Controls.Add(lblDetails);

            this.txtProductDetails.Multiline = true;
            this.txtProductDetails.ReadOnly = true;
            this.txtProductDetails.ScrollBars = ScrollBars.Vertical;
            this.txtProductDetails.Location = new System.Drawing.Point(10, 245);
            this.txtProductDetails.Size = new System.Drawing.Size(320, 180);
            this.panelDetails.Controls.Add(this.txtProductDetails);

            // Кнопка "В корзину"
            this.btnAddToCart.Text = "🛒 Добавить в корзину";
            this.btnAddToCart.Location = new System.Drawing.Point(10, 435);
            this.btnAddToCart.Size = new System.Drawing.Size(420, 40);
            ModernStyles.StyleButtonSuccess(this.btnAddToCart);
            this.btnAddToCart.Click += BtnAddToCart_Click;
            this.panelDetails.Controls.Add(this.btnAddToCart);

            // Кнопка закрытия
            this.btnClose.Text = "Закрыть";
            this.btnClose.Location = new System.Drawing.Point(1050, 780);
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.Font = new Font("Segoe UI", 10F);
            ModernStyles.StyleButtonSecondary(this.btnClose);
            this.btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(this.btnClose);
        }

        private void LoadProducts()
        {
            panelProducts.Controls.Clear();
            var products = DataStorage.GetAllProducts();
            DisplayProducts(products);
        }

        private void DisplayProducts(List<Product> products)
        {
            panelProducts.Controls.Clear();
            
            foreach (var product in products)
            {
                CreateProductCard(product);
            }
        }

        private void CreateProductCard(Product product)
        {
            // Создаём панель для карточки товара с современным дизайном
            Panel card = new Panel();
            card.Size = new Size(200, 320);
            card.BackColor = ModernStyles.CardBackground;
            card.Margin = new Padding(10);
            card.Cursor = Cursors.Hand;

            // Тень и закругление для карточки
            card.Paint += (s, e) =>
            {
                Panel p = s as Panel;
                if (p != null)
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    Rectangle shadowRect = p.ClientRectangle;
                    shadowRect.Offset(2, 2);
                    using (GraphicsPath shadowPath = ModernStyles.GetRoundedRectangle(shadowRect, 8))
                    {
                        using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                        {
                            e.Graphics.FillPath(shadowBrush, shadowPath);
                        }
                    }
                    using (GraphicsPath path = ModernStyles.GetRoundedRectangle(p.ClientRectangle, 8))
                    {
                        using (SolidBrush brush = new SolidBrush(p.BackColor))
                        {
                            e.Graphics.FillPath(brush, path);
                        }
                        using (Pen pen = new Pen(ModernStyles.BorderColor, 1))
                        {
                            e.Graphics.DrawPath(pen, path);
                        }
                    }
                }
            };

            // Изображение товара
            PictureBox pic = new PictureBox();
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.Location = new Point(10, 10);
            pic.Size = new Size(180, 150);
            pic.BackColor = ModernStyles.BackgroundColor;
            pic.BorderStyle = BorderStyle.None;
            
            // Загружаем изображение или создаём placeholder
            LoadProductImage(pic, product);
            card.Controls.Add(pic);

            // Категория (сверху)
            Label lblCategory = new Label();
            lblCategory.Text = product.Category;
            lblCategory.Location = new Point(10, 170);
            lblCategory.Size = new Size(180, 15);
            lblCategory.Font = new Font("Segoe UI", 8F);
            lblCategory.ForeColor = ModernStyles.TextSecondary;
            card.Controls.Add(lblCategory);

            // Название товара
            Label lblName = new Label();
            lblName.Text = product.Name;
            lblName.Location = new Point(10, 190);
            lblName.Size = new Size(180, 35);
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblName.ForeColor = ModernStyles.TextPrimary;
            lblName.AutoEllipsis = true;
            card.Controls.Add(lblName);

            // Цена
            Label lblPrice = new Label();
            lblPrice.Text = $"{product.Price:N0} ₽";
            lblPrice.Location = new Point(10, 230);
            lblPrice.Size = new Size(180, 25);
            lblPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPrice.ForeColor = ModernStyles.PrimaryColor;
            card.Controls.Add(lblPrice);

            // Кнопка "В корзину"
            Button btnAdd = new Button();
            btnAdd.Text = "🛒 В корзину";
            btnAdd.Location = new Point(10, 265);
            btnAdd.Size = new Size(180, 35);
            btnAdd.Tag = product;
            ModernStyles.StyleButtonSuccess(btnAdd);
            btnAdd.Click += (s, e) => 
            {
                ShowProductDetails(product);
                if (AuthService.IsLoggedIn)
                {
                    BtnAddToCart_Click(s, e);
                }
            };
            card.Controls.Add(btnAdd);

            // Обработчик клика по карточке
            card.Click += (s, e) => ShowProductDetails(product);
            pic.Click += (s, e) => ShowProductDetails(product);
            lblName.Click += (s, e) => ShowProductDetails(product);

            panelProducts.Controls.Add(card);
        }

        private void LoadProductImage(PictureBox pictureBox, Product product)
        {
            try
            {
                if (!string.IsNullOrEmpty(product.ImageUrl) && File.Exists(product.ImageUrl))
                {
                    pictureBox.Image = Image.FromFile(product.ImageUrl);
                }
                else
                {
                    // Создаём placeholder изображение
                    Bitmap placeholder = new Bitmap(160, 120);
                    using (Graphics g = Graphics.FromImage(placeholder))
                    {
                        g.Clear(Color.LightGray);
                        using (Font font = new Font("Arial", 10))
                        {
                            string text = product.Category;
                            SizeF textSize = g.MeasureString(text, font);
                            g.DrawString(text, font, Brushes.DarkGray, 
                                (placeholder.Width - textSize.Width) / 2, 
                                (placeholder.Height - textSize.Height) / 2);
                        }
                    }
                    pictureBox.Image = placeholder;
                }
            }
            catch
            {
                // Если ошибка загрузки, создаём placeholder
                Bitmap placeholder = new Bitmap(160, 120);
                using (Graphics g = Graphics.FromImage(placeholder))
                {
                    g.Clear(Color.LightGray);
                }
                pictureBox.Image = placeholder;
            }
        }

        private void ShowProductDetails(Product product)
        {
            selectedProduct = product;
            
            // Загружаем изображение
            LoadProductImage(pictureBoxProduct, product);
            
            // Загружаем детали
            txtProductDetails.Text = $"Название: {product.Name}\n\n" +
                                   $"Категория: {product.Category}\n\n" +
                                   $"Цена: {product.Price}₽\n\n" +
                                   $"Описание:\n{product.Description}";
            
            // Включаем кнопку только если пользователь авторизован
            btnAddToCart.Enabled = AuthService.IsLoggedIn;
        }

        private void ComboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboCategory.SelectedIndex == 0)
            {
                // Все категории
                LoadProducts();
            }
            else
            {
                var category = comboCategory.SelectedItem.ToString();
                var products = DataStorage.GetProductsByCategory(category);
                DisplayProducts(products);
            }
        }

        private void BtnShowAll_Click(object sender, EventArgs e)
        {
            comboCategory.SelectedIndex = 0;
            LoadProducts();
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (!AuthService.IsLoggedIn)
            {
                MessageBox.Show("Необходимо войти в систему для добавления товаров в корзину!", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedProduct != null)
            {
                DataStorage.AddToCart(AuthService.CurrentUser.Id, selectedProduct.Id, 1);
                MessageBox.Show($"Товар \"{selectedProduct.Name}\" добавлен в корзину!", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Выберите товар для добавления в корзину!", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

