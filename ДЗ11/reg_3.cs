using System;

public class MyList<T>
{
    
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList() : this(4)
    {
    }

    
    public MyList(int cap)
    {
        if (cap < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cap));
        }

        _capacity = cap;
        _size = 0;
        _buffer = new T[cap];
    }

    
    public int Size => _size;

    
    public int Capacity
    {
        get
        {
            return _capacity;
        }

        set
        {
            
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            
            if (value < _size)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Capacity не может быть меньше Size"
                );
            }

            
            if (value == _capacity)
            {
                return;
            }

            
            T[] newBuffer = new T[value];

            
            Array.Copy(_buffer, newBuffer, _size);

            
            _buffer = newBuffer;
            _capacity = value;
        }
    }

    
    public void Add(T el)
    {
        
        if (_size == _capacity)
        {
            int newCapacity;

            if (_capacity == 0)
            {
                newCapacity = 4;
            }
            else
            {
                newCapacity = checked(_capacity * 2);
            }

            
            Capacity = newCapacity;
        }

        
        _buffer[_size] = el;

        
        _size++;
    }

    
    public void Erase(int idx)
    {
        
        if (idx < 0 || idx >= _size)
        {
            throw new ArgumentOutOfRangeException(nameof(idx));
        }

        
        for (int i = idx; i < _size - 1; i++)
        {
            _buffer[i] = _buffer[i + 1];
        }

        
        _size--;

        
        _buffer[_size] = default!;
    }

  
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _size)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            return _buffer[index];
        }

        set
        {
            if (index < 0 || index >= _size)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            _buffer[index] = value;
        }
    }
}


public class Program
{
    public static void Main()
    {
        MyList<string> inventory = new MyList<string>();

        
        inventory.Add("Меч");
        inventory.Add("Лук");
        inventory.Add("Посох");
        inventory.Add("Щит");
        inventory.Add("Зелье");

        Console.WriteLine($"Size: {inventory.Size}");
        Console.WriteLine($"Capacity: {inventory.Capacity}");

        Console.WriteLine("\nИнвентарь:");

        for (int i = 0; i < inventory.Size; i++)
        {
            Console.WriteLine(inventory[i]);
        }

        
        inventory.Erase(1);

        Console.WriteLine("\nПосле удаления:");

        for (int i = 0; i < inventory.Size; i++)
        {
            Console.WriteLine(inventory[i]);
        }

        Console.WriteLine($"\nSize: {inventory.Size}");
        Console.WriteLine($"Capacity: {inventory.Capacity}");

        
        inventory.Capacity = 10;

        Console.WriteLine($"\nНовая Capacity: {inventory.Capacity}");
    }
}
