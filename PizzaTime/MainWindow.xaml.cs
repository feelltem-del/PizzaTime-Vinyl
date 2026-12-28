using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace PizzaTime
{
    public partial class MainWindow : Window
    {
        private readonly Pizzeria shop = new Pizzeria();
        private readonly List<Pizza> cart = new List<Pizza>();
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private bool showHistory;
        private Recipe left;
        private Recipe right;

        public MainWindow()
        {
            InitializeComponent();
            Width = Math.Min(Width, SystemParameters.WorkArea.Width);
            Height = Math.Min(Height, SystemParameters.WorkArea.Height);
            CookingTime.Text = "ПРИГОТОВЛЕНИЕ  /  " + Pizzeria.CookingSeconds + " СЕК";
            left = shop.Menu[0];
            right = shop.Menu[1];
            Recipes.ItemsSource = shop.Menu.Select(recipe => new
            {
                Recipe = recipe,
                StartsLeft = recipe == left,
                StartsRight = recipe == right
            }).ToList();
            ShowPizza();
            RefreshCart();
            RefreshBoard();

            shop.OrderReady += OnOrderReady;
            timer.Interval = TimeSpan.FromMilliseconds(250);
            timer.Tick += (sender, e) => shop.CheckOrders(DateTime.UtcNow);
            timer.Start();
        }

        private void ChooseSide(object sender, RoutedEventArgs e)
        {
            var key = (RadioButton)sender;
            if (key.GroupName == "A")
                left = (Recipe)key.Tag;
            else
                right = (Recipe)key.Tag;

            ShowPizza();
        }

        private void ShowPizza()
        {
            var pizza = new Pizza(left, right);
            Deck.Content = pizza;
            AddButton.Content = "В корзину  ·  " + pizza.Price + " ₽";
        }

        private void AddPizza(object sender, RoutedEventArgs e)
        {
            cart.Add((Pizza)Deck.Content);
            RefreshCart();
            CartScroll.ScrollToBottom();
        }

        private void RemovePizza(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            cart.Remove((Pizza)button.DataContext);
            RefreshCart();
        }

        private void RefreshCart()
        {
            CartItems.ItemsSource = cart.ToList();
            EmptyCart.Visibility = cart.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            CartInfo.Text = cart.Count == 0 ? "" : "ПИЦЦ  /  " + cart.Count;
            int total = cart.Sum(pizza => pizza.Price);
            SubmitButton.IsEnabled = cart.Count > 0;
            SubmitButton.Content = total == 0 ? "Заказать" : "Заказать  ·  " + total + " ₽";
        }

        private void SubmitOrder(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameInput.Text))
            {
                Notice.Text = "Укажите имя для табло";
                NameInput.Focus();
                return;
            }

            var customer = new Customer(NameInput.Text);
            Order order = customer.PlaceOrder(shop, cart);
            Notice.Text = "Заказ №" + order.Number + " принят";
            cart.Clear();
            NameInput.Clear();
            RefreshCart();
            showHistory = false;
            RefreshBoard();
            OrderScroll.ScrollToBottom();
            if (SystemParameters.ClientAreaAnimation)
                SpinRecord();
        }

        private void PlayRecord(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            SpinRecord();
        }

        private void SpinRecord()
        {
            // При скорости 33⅓ об/мин один оборот занимает 1,8 секунды.
            var rotation = (RotateTransform)Deck.ContentTemplate.FindName("Rotation", Deck);
            var turn = new DoubleAnimation(0, 360, TimeSpan.FromSeconds(1.8));
            rotation.BeginAnimation(RotateTransform.AngleProperty, turn);
        }

        private void NameChanged(object sender, TextChangedEventArgs e)
        {
            if (NameInput.Text.Length > 0)
                Notice.Text = "";
        }

        private void OnOrderReady(Order order)
        {
            Notice.Text = order.Customer.Name + ", заказ №" + order.Number + " готов!";
            SystemSounds.Asterisk.Play();
            RefreshBoard();
        }

        private void CollectOrder(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var order = (Order)button.DataContext;
            order.Customer.Collect(order);
            Notice.Text = "Заказ №" + order.Number + " выдан. Приятного аппетита!";
            RefreshBoard();
        }

        private void ToggleHistory(object sender, RoutedEventArgs e)
        {
            showHistory = !showHistory;
            RefreshBoard();
            OrderScroll.ScrollToTop();
        }

        private void RefreshBoard()
        {
            List<Order> orders = shop.GetOrders(showHistory);
            Tickets.ItemsSource = orders;
            TicketCount.Text = orders.Count.ToString("00");
            BoardTitle.Text = showHistory ? "Выдано" : "Табло заказов";
            HistoryButton.Content = showHistory ? "К табло" : "История";
            EmptyBoard.Visibility = orders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            EmptyTitle.Text = showHistory ? "История пуста" : "Пока нет заказов";
            EmptyText.Text = showHistory ? "Здесь будут выданные заказы." :
                "Здесь появятся ваше имя и статус заказа.";
        }
    }
}
