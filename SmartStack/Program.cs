using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;

public class SmartStack<T> : IEnumerable<T>
{
    private T[] _items;
    private int _topIndex;

    public SmartStack()
    {
        _topIndex = -1;
        _items = new T[4];
    }

    public SmartStack(int size)
    {
        if (size <= 0)
        {
            throw new InvalidOperationException("Нельзя установить размер меньший или равный 0");
        }
        _topIndex = -1;
        _items = new T[size];
    }

    public SmartStack(IEnumerable<T> items)
    {
        if (items == null)
        {
            throw new ArgumentNullException(nameof(items));
        }
        // Подсчет элементов
        int count = 0;
        foreach (var item in items)
            count++;

        // Создание массива
        _items = new T[count];
        _topIndex = count - 1;

        // Заполнение массива
        int index = 0;
        foreach (var item in items)
        {
            _items[index] = item;
            index++;
        }
    }

    public void Push(T item)
    {
        // Проверка переполенения
        if (_topIndex + 1 == _items.Length)
        {
            T[] newArray = new T[_items.Length * 2];
            Array.Copy(_items, newArray, _topIndex + 1);
            _items = newArray;
        }
        _items[++_topIndex] = item;
    }

    public void PushRange(IEnumerable<T> items)
    {
        foreach (var item in items)
        {
            Push(item);
        }
    }

    public T Pop()
    {
        if (_topIndex == -1)
        {
            throw new InvalidOperationException("Стек пуст");
        }
        return _items[_topIndex--];
    }

    public T Peek()
    {
        if (_topIndex == -1)
        {
            throw new InvalidOperationException("Стек пуст");
        }
        return _items[_topIndex];
    }

    public bool Contains(T givenItem)
    {
        var comparer = EqualityComparer<T>.Default;
        foreach (var item in _items)
        {
            if (comparer.Equals(item, givenItem))
                return true;
        }
        return false;
    }

    public int Count
    {
        get
        {
            return _topIndex + 1;
        }
    }

    public int Capacity
    {
        get
        {
            return _items.Length;
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        // Обход от вершины к основанию
        for (int i = _topIndex; i >= 0; i--)
        {
            yield return _items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // Реализация индексатора
    public T this[int depth]
    {
        get
        {
            if (depth < 0 || depth >= Count)
                throw new ArgumentOutOfRangeException(nameof(depth), "Глубина должна быть от 0 до Count-1");
            return _items[_topIndex - depth];
        }
        set
        {
            if (depth < 0 || depth >= Count)
                throw new ArgumentOutOfRangeException(nameof(depth), "Глубина должна быть от 0 до Count-1");
            _items[_topIndex - depth] = value;
        }
    }
}

class Program
{
    static void Main()
    {
        // Конструктор по умолчанию
        var stack1 = new SmartStack<int>();
        Console.WriteLine("Пустой стек по умолчанию");
        Console.WriteLine($"Count: {stack1.Count}, Capacity: {stack1.Capacity}");
        stack1.Push(10);
        stack1.Push(20);
        stack1.Push(30);
        Console.WriteLine("После Push(10), Push(20), Push(30):");
        PrintStack(stack1);

        // Конструктор с указанием емкости
        var stack2 = new SmartStack<string>(3);
        Console.WriteLine("\nСтек с емкостью 3");
        stack2.Push("A");
        stack2.Push("B");
        stack2.PushRange(new[] { "C", "D" }); // Расширение
        Console.WriteLine($"Count: {stack2.Count}, Capacity: {stack2.Capacity}");
        PrintStack(stack2);

        // Конструктор из коллекции
        var initial = new[] { 1, 2, 3, 4, 5 };
        var stack3 = new SmartStack<int>(initial);
        Console.WriteLine("\nСтек из массива {1,2,3,4,5}");
        Console.WriteLine($"Count: {stack3.Count}, Capacity: {stack3.Capacity}");
        PrintStack(stack3);

        // Peek и Pop
        Console.WriteLine($"\nPeek вершины: {stack3.Peek()}");
        Console.WriteLine($"Pop вершины: {stack3.Pop()}");
        Console.WriteLine($"После Pop, Count: {stack3.Count}");
        PrintStack(stack3);

        // Проверка Contains
        Console.WriteLine($"\nContains(3): {stack3.Contains(3)}");
        Console.WriteLine($"Contains(99): {stack3.Contains(99)}");

        // Индексатор
        Console.WriteLine("\nИндексатор");
        Console.WriteLine($"stack3[0] (вершина): {stack3[0]}");
        Console.WriteLine($"stack3[stack3.Count - 1] (основание): {stack3[stack3.Count - 1]}");
        stack3[1] = 777;
        Console.WriteLine("После stack3[1] = 777:");
        PrintStack(stack3);

        // Проверка исключения при выходе за границы
        try
        {
            var x = stack3[stack3.Count];
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"\nИсключение при обращении по индексу: {ex.Message}");
        }

        // Перечисление
        Console.WriteLine("\nПеречисление foreach");
        int index = 0;
        foreach (var item in stack3)
        {
            Console.WriteLine($"Элемент {index++}: {item}");
        }

        // Pop на пустом стеке
        Console.WriteLine("\nПроверка Pop на пустом стеке");
        var emptyStack = new SmartStack<double>();
        try
        {
            emptyStack.Pop();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Исключение: {ex.Message}");
        }

        // PushRange с большим количеством элементов
        Console.WriteLine("\nPushRange с 10 элементами");
        var stack4 = new SmartStack<int>(2);
        stack4.PushRange(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 });
        Console.WriteLine($"Count: {stack4.Count}, Capacity: {stack4.Capacity}");
        PrintStack(stack4);
    }

    // Вспомогательный метод для вывода стека
    static void PrintStack<T>(SmartStack<T> stack)
    {
        if (stack.Count == 0)
        {
            Console.WriteLine("Стек пуст.");
            return;
        }
        Console.Write("Стек сверху вниз: ");
        foreach (var item in stack)
        {
            Console.Write($"{item} ");
        }
        Console.WriteLine();
    }
}