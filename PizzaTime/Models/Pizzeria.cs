using System;
using System.Collections.Generic;
using System.Linq;

namespace PizzaTime
{
    public class Pizzeria
    {
        public const int CookingSeconds = 10;
        private readonly List<Order> orders = new List<Order>();

        public event Action<Order> OrderReady;

        public List<Pizza> Menu { get; private set; }

        public Pizzeria()
        {
            Menu = new List<Pizza>
            {
                new Pizza("Маргарита", "Моцарелла, томаты, базилик", 390, "Images/margherita.png"),
                new Pizza("Пепперони", "Пепперони, моцарелла, томатный соус", 490, "Images/pepperoni.png"),
                new Pizza("Грибная", "Шампиньоны, моцарелла, сливочный соус", 450, "Images/mushroom.png")
            };
        }

        public Order AcceptOrder(Customer customer, List<Pizza> pizzas)
        {
            if (pizzas.Any(p => !Menu.Contains(p)))
                throw new ArgumentException("Такой пиццы нет в меню.");

            DateTime readyAt = DateTime.UtcNow.AddSeconds(CookingSeconds);
            Order order = new Order(orders.Count + 1, customer, pizzas, readyAt);
            orders.Add(order);
            return order;
        }

        public void CheckOrders(DateTime now)
        {
            foreach (Order order in orders)
            {
                // FinishCooking возвращает true только при переходе в состояние Ready.
                if (order.FinishCooking(now) && OrderReady != null)
                    OrderReady(order);
            }
        }

        public List<Order> GetOrders(bool history)
        {
            if (history)
                return orders.Where(o => o.Status == OrderStatus.Collected).Reverse().ToList();

            return orders.Where(o => o.Status != OrderStatus.Collected).ToList();
        }
    }
}
