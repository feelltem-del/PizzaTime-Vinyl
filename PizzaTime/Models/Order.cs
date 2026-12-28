using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace PizzaTime
{
    public enum OrderStatus { Cooking, Ready, Collected }

    public class Order
    {
        public int Number { get; private set; }
        public Customer Customer { get; private set; }
        public OrderStatus Status { get; private set; }
        public DateTime ReadyAt { get; private set; }
        public ReadOnlyCollection<Pizza> Pizzas { get; private set; }
        public int Total { get { return Pizzas.Sum(p => p.Price); } }
        public string Contents
        {
            get
            {
                var groups = Pizzas.GroupBy(p => p.Name);
                return string.Join(", ", groups.Select(g =>
                    g.Count() == 1 ? g.Key : g.Key + " × " + g.Count()));
            }
        }

        public Order(int number, Customer customer, List<Pizza> pizzas, DateTime readyAt)
        {
            if (pizzas.Count == 0)
                throw new ArgumentException("В заказе должна быть хотя бы одна пицца.");

            Number = number;
            Customer = customer;
            ReadyAt = readyAt;
            Status = OrderStatus.Cooking;

            // После оформления корзина очистится, а заказ сохранит свою копию.
            Pizzas = pizzas.ToList().AsReadOnly();
        }

        public bool FinishCooking(DateTime now)
        {
            if (Status != OrderStatus.Cooking || now < ReadyAt)
                return false;

            Status = OrderStatus.Ready;
            return true;
        }

        public void GiveTo(Customer customer)
        {
            if (Customer != customer)
                throw new InvalidOperationException("Это заказ другого покупателя.");
            if (Status != OrderStatus.Ready)
                throw new InvalidOperationException("Сейчас заказ выдать нельзя.");

            Status = OrderStatus.Collected;
        }
    }
}
