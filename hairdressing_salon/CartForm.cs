using System;
using System.Linq;
using System.Windows.Forms;
using hairdressing_salon.Models;
using hairdressing_salon.Services;

namespace hairdressing_salon
{
    /// <summary>
    /// Форма корзины товаров
    /// </summary>
    public partial class CartForm : Form
    {
        private ListBox listCartItems;
        private Label lblTotal;
        private Button btnRemove;
        private Button btnClear;
        private Button btnClose;
        private Button btnDelivery;
        private NumericUpDown numQuantity;

        public CartForm()
        {
            InitializeComponent();
            LoadCart();
        }

        private void InitializeComponent()
        {
            this.listCartItems = new ListBox();
            this.lblTotal = new Label();
            this.btnRemove = new Button();
            this.btnClear = new Button();
            this.btnClose = new Button();
            this.btnDelivery = new Button();
            this.numQuantity = new NumericUpDown();

            this.Text = "Корзина";
            this.Size = new System.Drawing.Size(1000, 750);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "Ваша корзина";
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 20);
            lblTitle.Size = new System.Drawing.Size(250, 30);
            this.Controls.Add(lblTitle);

            // Список товаров
            Label lblItems = new Label();
            lblItems.Text = "Товары в корзине:";
            lblItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            lblItems.Location = new System.Drawing.Point(20, 60);
            lblItems.Size = new System.Drawing.Size(200, 20);
            this.Controls.Add(lblItems);

            this.listCartItems.Location = new System.Drawing.Point(20, 85);
            this.listCartItems.Size = new System.Drawing.Size(950, 400);
            this.listCartItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.listCartItems.SelectedIndexChanged += ListCartItems_SelectedIndexChanged;
            this.Controls.Add(this.listCartItems);

            // Количество
            Label lblQuantity = new Label();
            lblQuantity.Text = "Количество:";
            lblQuantity.Location = new System.Drawing.Point(20, 500);
            lblQuantity.Size = new System.Drawing.Size(100, 20);
            lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.Controls.Add(lblQuantity);

            this.numQuantity.Location = new System.Drawing.Point(20, 525);
            this.numQuantity.Size = new System.Drawing.Size(100, 25);
            this.numQuantity.Minimum = 1;
            this.numQuantity.Maximum = 99;
            this.numQuantity.Value = 1;
            this.numQuantity.ValueChanged += NumQuantity_ValueChanged;
            this.Controls.Add(this.numQuantity);

            // Кнопка удалить
            this.btnRemove.Text = "Удалить из корзины";
            this.btnRemove.Location = new System.Drawing.Point(140, 520);
            this.btnRemove.Size = new System.Drawing.Size(160, 35);
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnRemove.Click += BtnRemove_Click;
            this.Controls.Add(this.btnRemove);

            // Кнопка очистить
            this.btnClear.Text = "Очистить корзину";
            this.btnClear.Location = new System.Drawing.Point(310, 520);
            this.btnClear.Size = new System.Drawing.Size(160, 35);
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClear.Click += BtnClear_Click;
            this.Controls.Add(this.btnClear);

            // Итого
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(500, 500);
            this.lblTotal.Size = new System.Drawing.Size(450, 30);
            this.lblTotal.ForeColor = System.Drawing.Color.DarkGreen;
            this.Controls.Add(this.lblTotal);

            // Кнопка доставка
            this.btnDelivery.Text = "Оформить доставку";
            this.btnDelivery.Location = new System.Drawing.Point(500, 540);
            this.btnDelivery.Size = new System.Drawing.Size(180, 40);
            this.btnDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelivery.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnDelivery.ForeColor = System.Drawing.Color.White;
            this.btnDelivery.Click += BtnDelivery_Click;
            this.Controls.Add(this.btnDelivery);

            // Кнопка закрыть
            this.btnClose.Text = "Закрыть";
            this.btnClose.Location = new System.Drawing.Point(850, 680);
            this.btnClose.Size = new System.Drawing.Size(120, 35);
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(this.btnClose);
        }

        private void LoadCart()
        {
            listCartItems.Items.Clear();
            
            if (!AuthService.IsLoggedIn)
            {
                MessageBox.Show("Необходимо войти в систему!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            var cartItems = DataStorage.GetCartItems(AuthService.CurrentUser.Id);
            
            foreach (var item in cartItems)
            {
                var product = DataStorage.GetProduct(item.ProductId);
                if (product != null)
                {
                    listCartItems.Items.Add(new CartItemDisplay 
                    { 
                        CartItem = item, 
                        Product = product 
                    });
                }
            }

            UpdateTotal();
        }

        private void ListCartItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listCartItems.SelectedItem is CartItemDisplay display)
            {
                numQuantity.Value = display.CartItem.Quantity;
            }
        }

        private void NumQuantity_ValueChanged(object sender, EventArgs e)
        {
            if (listCartItems.SelectedItem is CartItemDisplay display)
            {
                display.CartItem.Quantity = (int)numQuantity.Value;
                DataStorage.UpdateCartItem(display.CartItem);
                LoadCart();
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (listCartItems.SelectedItem is CartItemDisplay display)
            {
                DataStorage.RemoveFromCart(display.CartItem.UserId, display.CartItem.ProductId);
                LoadCart();
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Очистить всю корзину?", "Подтверждение", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataStorage.ClearCart(AuthService.CurrentUser.Id);
                LoadCart();
            }
        }

        private void UpdateTotal()
        {
            if (AuthService.IsLoggedIn)
            {
                decimal total = DataStorage.GetCartTotal(AuthService.CurrentUser.Id);
                lblTotal.Text = $"Итого: {total}₽";
                
                // Включаем/выключаем кнопку доставки в зависимости от наличия товаров
                var cartItems = DataStorage.GetCartItems(AuthService.CurrentUser.Id);
                btnDelivery.Enabled = cartItems.Count > 0;
            }
        }

        private void BtnDelivery_Click(object sender, EventArgs e)
        {
            var cartItems = DataStorage.GetCartItems(AuthService.CurrentUser.Id);
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста! Добавьте товары перед оформлением доставки.", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var deliveryForm = new DeliveryForm())
            {
                if (deliveryForm.ShowDialog() == DialogResult.OK)
                {
                    decimal total = DataStorage.GetCartTotal(AuthService.CurrentUser.Id);
                    string address = deliveryForm.DeliveryAddress;
                    
                    MessageBox.Show($"Заказ оформлен!\n\n" +
                                  $"Адрес доставки: {address}\n" +
                                  $"Сумма заказа: {total}₽\n\n" +
                                  $"Спасибо за заказ! Товары будут доставлены в ближайшее время.",
                        "Заказ оформлен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Очищаем корзину после оформления заказа
                    DataStorage.ClearCart(AuthService.CurrentUser.Id);
                    LoadCart();
                }
            }
        }

        // Вспомогательный класс для отображения товаров в корзине
        private class CartItemDisplay
        {
            public CartItem CartItem { get; set; }
            public Product Product { get; set; }

            public override string ToString()
            {
                return $"{Product.Name} - {Product.Price}₽ x {CartItem.Quantity} = {Product.Price * CartItem.Quantity}₽";
            }
        }
    }
}

