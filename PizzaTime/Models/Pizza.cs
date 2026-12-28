namespace PizzaTime
{
    public class Pizza
    {
        public string Name { get; private set; }
        public string Ingredients { get; private set; }
        public int Price { get; private set; }
        public string Image { get; private set; }

        public Pizza(string name, string ingredients, int price, string image)
        {
            Name = name;
            Ingredients = ingredients;
            Price = price;
            Image = image;
        }
    }
}
