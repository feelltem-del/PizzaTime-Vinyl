using System;
using System.Collections.Generic;

namespace PizzaTime
{
    public class Customer
    {
        public string Name { get; private set; }

        public Customer(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Введите имя покупателя.");

            Name = name.Trim();
        }

        public Order PlaceOrder(Pizzeria shop, List<Pizza> pizzas)
        {
            return shop.AcceptOrder(this, pizzas);
        }

        public void Collect(Order order)
        {
            order.GiveTo(this);
        }
    }
}
