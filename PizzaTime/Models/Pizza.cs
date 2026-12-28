namespace PizzaTime
{
    public class Pizza
    {
        public Recipe Left { get; private set; }
        public Recipe Right { get; private set; }

        public Pizza(Recipe left, Recipe right)
        {
            Left = left;
            Right = right;
        }

        public int Price
        {
            get { return Left.HalfPrice + Right.HalfPrice; }
        }

        public string Name
        {
            get
            {
                if (Left == Right)
                    return Left.Name;

                return Left.Name + " / " + Right.Name;
            }
        }
    }
}
