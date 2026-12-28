using System;
using System.Collections.Generic;
using PizzaTime;

class OrderTests
{
    static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception(name);
        Console.WriteLine("OK  " + name);
    }

    static void Main()
    {
        var shop = new Pizzeria();
        var artem = new Customer("Артём");
        var other = new Customer("Артём");
        int alerts = 0;
        shop.OrderReady += order => alerts++;

        Recipe a = shop.Menu[0];
        Recipe b = shop.Menu[1];
        var whole = new Pizza(a, a);
        var mix = new Pizza(a, b);
        Check(whole.Price == 390 && whole.Name == "Маргарита", "Две одинаковые половины");
        Check(mix.Price == 440 && mix.Name == "Маргарита / Пепперони", "Два разных рецепта");
        Check(new Pizza(b, a).Price == mix.Price, "Цена не зависит от порядка половин");
        var unknown = new Recipe("Другой рецепт", 1, "");
        try { artem.PlaceOrder(shop, new List<Pizza> { new Pizza(a, unknown) }); throw new Exception("Нет в меню"); }
        catch (ArgumentException) { }

        var cart = new List<Pizza> { whole, whole, mix };
        Order first = artem.PlaceOrder(shop, cart);
        Order second = other.PlaceOrder(shop, cart);
        cart.Clear();

        Check(first.Total == 1220 && first.Contents == "Маргарита × 2, Маргарита / Пепперони", "Сумма и состав");
        Check(first.Number != second.Number, "Разные номера");
        shop.CheckOrders(first.ReadyAt.AddSeconds(-1));
        Check(alerts == 0 && first.Status == OrderStatus.Cooking, "Приготовление");

        try { artem.Collect(first); throw new Exception("Преждевременная выдача"); }
        catch (InvalidOperationException) { }

        shop.CheckOrders(second.ReadyAt);
        shop.CheckOrders(second.ReadyAt.AddMinutes(1));
        Check(alerts == 2 && first.Status == OrderStatus.Ready, "По одному оповещению на заказ");

        try { other.Collect(first); throw new Exception("Чужой заказ"); }
        catch (InvalidOperationException) { }

        artem.Collect(first);
        Check(shop.GetOrders(true)[0] == first && shop.GetOrders(false)[0] == second, "Выдача и история");
        try { artem.Collect(first); throw new Exception("Повторная выдача"); }
        catch (InvalidOperationException) { }
        try { artem.PlaceOrder(shop, cart); throw new Exception("Пустой заказ"); }
        catch (ArgumentException) { }
        try { new Customer("   "); throw new Exception("Пустое имя"); }
        catch (ArgumentException) { }

        Console.WriteLine("Все проверки пройдены.");
    }
}
