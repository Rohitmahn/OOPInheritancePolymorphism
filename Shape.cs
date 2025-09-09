public class Shape
{
    private readonly int _width;
    private readonly int _height;
    public Shape(int w,int h)
    {
        w = _width;
        h = _height;
        Console.WriteLine("Shape ctor",w,h);
    }
    public int Width { get; set; }
    public int Height { get; set; }
    public virtual void Draw() {

    }
}
public class Circle : Shape
{
    public Circle(int width,int height)
        : base(width,height)
    {
        Console.WriteLine("Circle ctor",width,height);
    }
    public override void Draw()
    {
        Console.WriteLine("Drawing a Circle with", Width);
    }
}

public class Rectangle : Shape
{
    public Rectangle(int width,int height)
        :base(width,height)
    {
        Console.WriteLine("Rectangle ctor", width, height);
    }
    public override void Draw() => Console.WriteLine("Drawing Rectangle");
}