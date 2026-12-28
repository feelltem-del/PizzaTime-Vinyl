namespace PizzaTime
{
    // В меню указана цена одной половины в рублях.
    public class Recipe
    {
        public string Name { get; private set; }
        public int HalfPrice { get; private set; }
        public string Image { get; private set; }

        public Recipe(string name, int halfPrice, string image)
        {
            Name = name;
            HalfPrice = halfPrice;
            Image = image;
        }
    }
}
