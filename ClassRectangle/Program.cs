/*Написать класс Rectangle, задающий прямоугольник с 
указанными координатами левого верхнего угла, шириной 
и высотой, а также свойствами, позволяющими узнать 
периметр и площадь прямоугольника. Обеспечить нахождение 
объекта в заведомо корректном состоянии (отрицательные
значения недопустимы). Написать программу, 
демонстрирующую использование данного прямоугольника.*/
using System;
using System.Text;

class Rectangle
{
    private double _x;
    private double _y;
    private double _width;
    private double _height;

    // Свойства Width и Height недопускают отрицательные значения
    public double Width
    {
        get => _width;
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Ширина не может быть отрицательной (установлен 0).");
                _width = 0;
                return;
            }
            _width = value;
        }
    }

    public double Height
    {
        get => _height;
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Высота не может быть отрицательной (установлен 0).");
                _height = 0;
                return;
            }
            _height = value;
        }
    }

    public double X
    {
        get => _x;
        set => _x = value;
    }

    public double Y
    {
        get => _y;
        set => _y = value;
    }

    // Конструкторы
    public Rectangle() : this(0, 0, 0, 0) { }

    public Rectangle(double x, double y, double width, double height)
    {
        // Используются свойства недопускающие отрицательные значения
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public double GetPerimetr() => (Height + Width) * 2;
    public double GetSurface() => Height * Width;
}

class Program
{
    static void Main()
    {
        var someRectangle = new Rectangle(1, 1, -2, 4);
        Console.WriteLine($"Ширина прямоугольника при создании с отрицательным значением: {someRectangle.Width}");
        someRectangle.Width = 2;
        Console.WriteLine($"Ширина прямоугольника после установки сеттером: {someRectangle.Width}");
        Console.WriteLine($"Периметр прямоуголника: {someRectangle.GetPerimetr()}");
        Console.WriteLine($"Площадь прямоугольника: {someRectangle.GetSurface()}");
    }
}