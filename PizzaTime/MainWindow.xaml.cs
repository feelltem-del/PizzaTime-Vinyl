using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace PizzaTime
{
    public partial class MainWindow : Window
    {
        private readonly Pizzeria shop = new Pizzeria();
        private readonly List<Pizza> cart = new List<Pizza>();
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private bool showHistory;

        public MainWindow()
        {
            InitializeComponent();
            Width = Math.Min(Width, SystemParameters.WorkArea.Width);
            Height = Math.Min(Height, SystemParameters.WorkArea.Height);
            CookingTime.Text = "Готовим за " + Pizzeria.CookingSeconds + " секунд";
            RefreshCart();
            RefreshBoard();

            shop.OrderReady += OnOrderReady;
            timer.Interval = TimeSpan.FromMilliseconds(250);
            timer.Tick += (sender, e) => shop.CheckOrders(DateTime.UtcNow);
            timer.Start();
        }

        private void AddPizza(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            cart.Add((Pizza)button.Tag);
            RefreshCart();
        }

        private void RemovePizza(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            cart.Remove((Pizza)button.Tag);
            RefreshCart();
        }

        private void RefreshCart()
        {
            MenuCards.ItemsSource = shop.Menu.Select(pizza => new
            {
                Pizza = pizza,
                Count = cart.Count(item => item == pizza),
                CanRemove = cart.Contains(pizza)
            }).ToList();

            int total = cart.Sum(pizza => pizza.Price);
            SubmitButton.IsEnabled = cart.Count > 0;
            SubmitButton.Content = total == 0 ? "Заказать" : "Заказать  ·  " + total + " ₽";
            CartInfo.Text = cart.Count == 0 ? "Выберите пиццу" : "В заказе: " + cart.Count + " шт.";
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
            TicketCount.Text = orders.Count.ToString();
            BoardTitle.Text = showHistory ? "Выдано" : "Табло заказов";
            HistoryButton.Content = showHistory ? "К табло" : "История";
            EmptyBoard.Visibility = orders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            EmptyTitle.Text = showHistory ? "История пуста" : "Пока нет заказов";
            EmptyText.Text = showHistory ? "Здесь будут выданные заказы." :
                "После оформления здесь появятся ваше имя и статус заказа.";
        }
    }
}
