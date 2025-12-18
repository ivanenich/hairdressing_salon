using System;
using System.Linq;
using System.Windows.Forms;
using hairdressing_salon.Models;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма администрирования
    /// Упрощённая версия без авторизации (для учебного проекта)
    /// </summary>
    public partial class AdminForm : Form
    {
        private TabControl tabControl;
        private ListBox listBarbers;
        private ListBox listServices;
        private ListBox listProducts;
        private Button btnAddBarber, btnEditBarber, btnDeleteBarber;
        private Button btnAddService, btnEditService, btnDeleteService;
        private Button btnAddProduct, btnEditProduct, btnDeleteProduct;
        private Button btnClose;

        public AdminForm()
        {
            // Проверка прав администратора
            if (!AuthService.IsAdmin)
            {
                MessageBox.Show("Доступ запрещён. Требуются права администратора.", 
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.Cancel;
                return;
            }

            InitializeComponent();
            LoadAllData();
        }

        private void InitializeComponent()
        {
            this.tabControl = new TabControl();
            this.listBarbers = new ListBox();
            this.listServices = new ListBox();
            this.listProducts = new ListBox();

            // Настройка формы
            this.Text = "Администрирование";
            this.Size = new System.Drawing.Size(1100, 750);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Вкладки
            TabPage tabBarbers = new TabPage("Мастера");
            TabPage tabServices = new TabPage("Услуги");
            TabPage tabProducts = new TabPage("Товары");

            // Вкладка Мастера
            this.listBarbers.Location = new System.Drawing.Point(10, 10);
            this.listBarbers.Size = new System.Drawing.Size(1050, 530);
            tabBarbers.Controls.Add(this.listBarbers);

            this.btnAddBarber = new Button();
            this.btnAddBarber.Text = "Добавить";
            this.btnAddBarber.Location = new System.Drawing.Point(10, 550);
            this.btnAddBarber.Size = new System.Drawing.Size(120, 35);
            this.btnAddBarber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAddBarber.Click += BtnAddBarber_Click;
            tabBarbers.Controls.Add(this.btnAddBarber);

            this.btnEditBarber = new Button();
            this.btnEditBarber.Text = "Редактировать";
            this.btnEditBarber.Location = new System.Drawing.Point(140, 550);
            this.btnEditBarber.Size = new System.Drawing.Size(120, 35);
            this.btnEditBarber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditBarber.Click += BtnEditBarber_Click;
            tabBarbers.Controls.Add(this.btnEditBarber);

            this.btnDeleteBarber = new Button();
            this.btnDeleteBarber.Text = "Удалить";
            this.btnDeleteBarber.Location = new System.Drawing.Point(270, 550);
            this.btnDeleteBarber.Size = new System.Drawing.Size(120, 35);
            this.btnDeleteBarber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDeleteBarber.Click += BtnDeleteBarber_Click;
            tabBarbers.Controls.Add(this.btnDeleteBarber);

            // Вкладка Услуги
            this.listServices.Location = new System.Drawing.Point(10, 10);
            this.listServices.Size = new System.Drawing.Size(1050, 530);
            tabServices.Controls.Add(this.listServices);

            this.btnAddService = new Button();
            this.btnAddService.Text = "Добавить";
            this.btnAddService.Location = new System.Drawing.Point(10, 550);
            this.btnAddService.Size = new System.Drawing.Size(120, 35);
            this.btnAddService.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAddService.Click += BtnAddService_Click;
            tabServices.Controls.Add(this.btnAddService);

            this.btnEditService = new Button();
            this.btnEditService.Text = "Редактировать";
            this.btnEditService.Location = new System.Drawing.Point(140, 550);
            this.btnEditService.Size = new System.Drawing.Size(120, 35);
            this.btnEditService.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditService.Click += BtnEditService_Click;
            tabServices.Controls.Add(this.btnEditService);

            this.btnDeleteService = new Button();
            this.btnDeleteService.Text = "Удалить";
            this.btnDeleteService.Location = new System.Drawing.Point(270, 550);
            this.btnDeleteService.Size = new System.Drawing.Size(120, 35);
            this.btnDeleteService.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDeleteService.Click += BtnDeleteService_Click;
            tabServices.Controls.Add(this.btnDeleteService);

            // Вкладка Товары
            this.listProducts.Location = new System.Drawing.Point(10, 10);
            this.listProducts.Size = new System.Drawing.Size(1050, 530);
            tabProducts.Controls.Add(this.listProducts);

            this.btnAddProduct = new Button();
            this.btnAddProduct.Text = "Добавить";
            this.btnAddProduct.Location = new System.Drawing.Point(10, 550);
            this.btnAddProduct.Size = new System.Drawing.Size(120, 35);
            this.btnAddProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAddProduct.Click += BtnAddProduct_Click;
            tabProducts.Controls.Add(this.btnAddProduct);

            this.btnEditProduct = new Button();
            this.btnEditProduct.Text = "Редактировать";
            this.btnEditProduct.Location = new System.Drawing.Point(140, 550);
            this.btnEditProduct.Size = new System.Drawing.Size(120, 35);
            this.btnEditProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnEditProduct.Click += BtnEditProduct_Click;
            tabProducts.Controls.Add(this.btnEditProduct);

            this.btnDeleteProduct = new Button();
            this.btnDeleteProduct.Text = "Удалить";
            this.btnDeleteProduct.Location = new System.Drawing.Point(270, 550);
            this.btnDeleteProduct.Size = new System.Drawing.Size(120, 35);
            this.btnDeleteProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDeleteProduct.Click += BtnDeleteProduct_Click;
            tabProducts.Controls.Add(this.btnDeleteProduct);

            // Добавляем вкладки
            this.tabControl.TabPages.Add(tabBarbers);
            this.tabControl.TabPages.Add(tabServices);
            this.tabControl.TabPages.Add(tabProducts);
            this.tabControl.Location = new System.Drawing.Point(10, 10);
            this.tabControl.Size = new System.Drawing.Size(1070, 600);
            this.Controls.Add(this.tabControl);

            // Кнопка закрытия
            this.btnClose = new Button();
            this.btnClose.Text = "Закрыть";
            this.btnClose.Location = new System.Drawing.Point(950, 630);
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(this.btnClose);
        }

        private void LoadAllData()
        {
            LoadBarbers();
            LoadServices();
            LoadProducts();
        }

        private void LoadBarbers()
        {
            listBarbers.Items.Clear();
            foreach (var barber in DataStorage.GetAllBarbers())
            {
                listBarbers.Items.Add(barber);
            }
        }

        private void LoadServices()
        {
            listServices.Items.Clear();
            foreach (var service in DataStorage.GetAllServices())
            {
                listServices.Items.Add(service);
            }
        }

        private void LoadProducts()
        {
            listProducts.Items.Clear();
            foreach (var product in DataStorage.GetAllProducts())
            {
                listProducts.Items.Add(product);
            }
        }

        #region Мастера

        private void BtnAddBarber_Click(object sender, EventArgs e)
        {
            using (var form = new BarberEditForm(null))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadBarbers();
                }
            }
        }

        private void BtnEditBarber_Click(object sender, EventArgs e)
        {
            if (listBarbers.SelectedItem is Barber barber)
            {
                using (var form = new BarberEditForm(barber))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadBarbers();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите мастера для редактирования.", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeleteBarber_Click(object sender, EventArgs e)
        {
            if (listBarbers.SelectedItem is Barber barber)
            {
                if (MessageBox.Show($"Удалить мастера {barber.Name}?", "Подтверждение", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DataStorage.DeleteBarber(barber.Id);
                    LoadBarbers();
                }
            }
        }

        #endregion

        #region Услуги

        private void BtnAddService_Click(object sender, EventArgs e)
        {
            using (var form = new ServiceEditForm(null))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadServices();
                }
            }
        }

        private void BtnEditService_Click(object sender, EventArgs e)
        {
            if (listServices.SelectedItem is Service service)
            {
                using (var form = new ServiceEditForm(service))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadServices();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите услугу для редактирования.", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeleteService_Click(object sender, EventArgs e)
        {
            if (listServices.SelectedItem is Service service)
            {
                if (MessageBox.Show($"Удалить услугу {service.Name}?", "Подтверждение", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DataStorage.DeleteService(service.Id);
                    LoadServices();
                }
            }
        }

        #endregion

        #region Товары

        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            using (var form = new ProductEditForm(null))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void BtnEditProduct_Click(object sender, EventArgs e)
        {
            if (listProducts.SelectedItem is Product product)
            {
                using (var form = new ProductEditForm(product))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadProducts();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования.", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (listProducts.SelectedItem is Product product)
            {
                if (MessageBox.Show($"Удалить товар {product.Name}?", "Подтверждение", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DataStorage.DeleteProduct(product.Id);
                    LoadProducts();
                }
            }
        }

        #endregion
    }
}

