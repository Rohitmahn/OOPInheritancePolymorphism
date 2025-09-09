public class Program
    {
    public static void Main(string[] args)
    {
        var shapes = new Shape[]
        {
            new Circle(10,10),
            new Rectangle(20,20)
        };
        foreach (var shape in shapes)
        {
            shape.Draw();
        }

    }
}       