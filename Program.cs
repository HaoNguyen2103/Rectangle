using System;
public class Rectangle
{
    public double Width;
    public double Height;
    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }


    public double Area()
    {
        return Width * Height;
    }
    public double Perimeter()
    {
        return (Width + Height) * 2;
    }
    public void Display()
    {
        Console.WriteLine($"width: {Width} , height: {Height}");
    }
}
public class Program
{
    public static void Main(string[] args)
    {
       
        Console.WriteLine("Nhap gia tri chieu rong: ");
        double width = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Nhap gia tri chieu cao: ");
        double height = Convert.ToDouble(Console.ReadLine());
         Rectangle rectangle = new Rectangle(width, height);
        Console.WriteLine("\nHinh chu nhat cua ban: " );
        rectangle.Display();
        Console.WriteLine("Chu vi hinh chu nhat la: " + rectangle.Perimeter());
        Console.WriteLine("Dien tich hinh chu nhat la: " + rectangle.Area());
    }
}
