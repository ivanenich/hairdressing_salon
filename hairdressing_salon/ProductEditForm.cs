using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using hairdressing_salon.Models;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма для добавления/редактирования товара
    /// </summary>
    public partial class ProductEditForm : Form
    {
        private TextBox txtName;
        private TextBox txtDescription;
        private NumericUpDown numPrice;
        private ComboBox comboCategory;
        private Button btnSave;
        private Button btnCancel;
        private PictureBox pictureBoxImage;
        private Button btnSelectImage;
        private TextBox txtImagePath;
        private Label lblImagePath;

        private Product _product;

        public ProductEditForm(Product product)
        {
            _product = product;
            InitializeComponent();
            if (_product != null)
            {
                LoadProductData();
            }
        }

        private void InitializeComponent()
        {
            this.txtName = new TextBox();
            this.txtDescription = new TextBox();
            this.numPrice = new NumericUpDown();
            this.comboCategory = new ComboBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.Text = _product == null ? "Добавить товар" : "Редактировать товар";
            this.Size = new System.Drawing.Size(750, 700);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Заголовок
            Label lblHeader = new Label();
            lblHeader.Text = _product == null ? "Добавление нового товара" : "Редактирование товара";
            lblHeader.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblHeader.Location = new System.Drawing.Point(20, 10);
            lblHeader.Size = new System.Drawing.Size(700, 25);
            this.Controls.Add(lblHeader);

            // Название
            Label lblName = new Label();
            lblName.Text = "Название товара:";
            lblName.Location = new System.Drawing.Point(20, 45);
            lblName.Size = new System.Drawing.Size(150, 20);
            lblName.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.Controls.Add(lblName);

            this.txtName.Location = new System.Drawing.Point(20, 70);
            this.txtName.Size = new System.Drawing.Size(700, 25);
            this.txtName.Font = new Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.txtName);

            // Категория
            Label lblCategory = new Label();
            lblCategory.Text = "Категория:";
            lblCategory.Location = new System.Drawing.Point(20, 105);
            lblCategory.Size = new System.Drawing.Size(150, 20);
            lblCategory.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.Controls.Add(lblCategory);

            this.comboCategory.Location = new System.Drawing.Point(20, 130);
            this.comboCategory.Size = new System.Drawing.Size(700, 25);
            this.comboCategory.Items.AddRange(new string[] { "Шампуни", "Уход", "Кожа головы", "Средства для укладки" });
            this.comboCategory.DropDownStyle = ComboBoxStyle.DropDown; // Можно вводить новую категорию
            this.comboCategory.Font = new Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.comboCategory);

            // Цена
            Label lblPrice = new Label();
            lblPrice.Text = "Цена (₽):";
            lblPrice.Location = new System.Drawing.Point(20, 165);
            lblPrice.Size = new System.Drawing.Size(150, 20);
            lblPrice.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.Controls.Add(lblPrice);

            this.numPrice.Location = new System.Drawing.Point(20, 190);
            this.numPrice.Size = new System.Drawing.Size(200, 25);
            this.numPrice.Minimum = 0;
            this.numPrice.Maximum = 100000;
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Font = new Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(this.numPrice);

            // Описание
            Label lblDescription = new Label();
            lblDescription.Text = "Описание товара:";
            lblDescription.Location = new System.Drawing.Point(20, 230);
            lblDescription.Size = new System.Drawing.Size(150, 20);
            lblDescription.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.Controls.Add(lblDescription);

            this.txtDescription.Multiline = true;
            this.txtDescription.Location = new System.Drawing.Point(20, 255);
            this.txtDescription.Size = new System.Drawing.Size(700, 80);
            this.txtDescription.Font = new Font("Microsoft Sans Serif", 9F);
            this.txtDescription.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(this.txtDescription);

            // Изображение
            Label lblImage = new Label();
            lblImage.Text = "Изображение товара:";
            lblImage.Location = new System.Drawing.Point(20, 350);
            lblImage.Size = new System.Drawing.Size(200, 20);
            lblImage.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.Controls.Add(lblImage);

            this.pictureBoxImage = new PictureBox();
            this.pictureBoxImage.SizeMode = PictureBoxSizeMode.Zoom;
            this.pictureBoxImage.Location = new System.Drawing.Point(20, 375);
            this.pictureBoxImage.Size = new System.Drawing.Size(250, 180);
            this.pictureBoxImage.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBoxImage.BackColor = Color.LightGray;
            this.Controls.Add(this.pictureBoxImage);

            this.btnSelectImage = new Button();
            this.btnSelectImage.Text = "Выбрать изображение";
            this.btnSelectImage.Location = new System.Drawing.Point(290, 375);
            this.btnSelectImage.Size = new System.Drawing.Size(160, 35);
            this.btnSelectImage.Font = new Font("Microsoft Sans Serif", 9F);
            this.btnSelectImage.Click += BtnSelectImage_Click;
            this.Controls.Add(this.btnSelectImage);

            this.lblImagePath = new Label();
            this.lblImagePath.Text = "Путь к файлу:";
            this.lblImagePath.Location = new System.Drawing.Point(290, 420);
            this.lblImagePath.Size = new System.Drawing.Size(100, 20);
            this.lblImagePath.Font = new Font("Microsoft Sans Serif", 8F);
            this.Controls.Add(this.lblImagePath);

            this.txtImagePath = new TextBox();
            this.txtImagePath.Location = new System.Drawing.Point(290, 445);
            this.txtImagePath.Size = new System.Drawing.Size(430, 25);
            this.txtImagePath.ReadOnly = true;
            this.txtImagePath.Font = new Font("Microsoft Sans Serif", 8F);
            this.Controls.Add(this.txtImagePath);

            Button btnClearImage = new Button();
            btnClearImage.Text = "Очистить изображение";
            btnClearImage.Location = new System.Drawing.Point(290, 480);
            btnClearImage.Size = new System.Drawing.Size(160, 35);
            btnClearImage.Font = new Font("Microsoft Sans Serif", 9F);
            btnClearImage.Click += (s, e) => 
            {
                if (MessageBox.Show("Удалить изображение товара?", "Подтверждение", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    pictureBoxImage.Image = null;
                    txtImagePath.Text = "";
                    if (_product != null)
                    {
                        _product.ImageUrl = "";
                    }
                }
            };
            this.Controls.Add(btnClearImage);

            // Кнопки
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(520, 640);
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.btnSave.Click += BtnSave_Click;
            this.Controls.Add(this.btnSave);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(630, 640);
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.Font = new Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(this.btnCancel);
        }

        private void LoadProductData()
        {
            txtName.Text = _product.Name;
            txtDescription.Text = _product.Description;
            numPrice.Value = _product.Price;
            comboCategory.Text = _product.Category;
            txtImagePath.Text = _product.ImageUrl;
            
            // Загружаем изображение
            LoadProductImage();
        }

        private void LoadProductImage()
        {
            try
            {
                if (!string.IsNullOrEmpty(_product.ImageUrl) && File.Exists(_product.ImageUrl))
                {
                    pictureBoxImage.Image = Image.FromFile(_product.ImageUrl);
                }
                else
                {
                    pictureBoxImage.Image = null;
                }
            }
            catch
            {
                pictureBoxImage.Image = null;
            }
        }

        private void BtnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы (*.*)|*.*";
                dialog.FilterIndex = 1;
                dialog.RestoreDirectory = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        pictureBoxImage.Image = Image.FromFile(dialog.FileName);
                        txtImagePath.Text = dialog.FileName;
                        if (_product != null)
                        {
                            _product.ImageUrl = dialog.FileName;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", 
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название товара!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(comboCategory.Text))
            {
                MessageBox.Show("Введите категорию!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_product == null)
            {
                _product = new Product();
            }

            _product.Name = txtName.Text.Trim();
            _product.Description = txtDescription.Text.Trim();
            _product.Price = numPrice.Value;
            _product.Category = comboCategory.Text.Trim();
            _product.ImageUrl = txtImagePath.Text.Trim();

            if (_product.Id == 0)
            {
                DataStorage.AddProduct(_product);
            }
            else
            {
                DataStorage.UpdateProduct(_product);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

