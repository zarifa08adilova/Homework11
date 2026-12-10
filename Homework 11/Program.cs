class Program
{
    delegate void MyDelegate(int num);

    static void Main(string[] args)
    {
        void IsOdd(int num)
        {
            if (num % 2 != 0)
            {
                Console.WriteLine($"{num} is odd.");
            }
            else
            {
                Console.WriteLine($"{num} is not odd.");
            }
        }

        void IsEven(int num)
        {
            if (num % 2 == 0)
            {
                Console.WriteLine($"{num} is even.");
            }
            else
            {
                Console.WriteLine($"{num} is not even.");
            }
        }

        void IsNegative(int num)
        {
            if (num < 0)
            {
                Console.WriteLine($"{num} is negative.");
            }
            else
            {
                Console.WriteLine($"{num} is not negative.");
            }
        }

        void IsPositive(int num)
        {
            if (num > 0)
            {
                Console.WriteLine($"{num} is positive.");
            }
            else
            {
                Console.WriteLine($"{num} is not positive.");
            }
        }

        //Traditional
        Console.WriteLine("1. Traditional");
        IsOdd(5);
        IsEven(5);
        IsNegative(5);
        IsPositive(5);
        Console.WriteLine("---------------------");

        //Delegate
        Console.WriteLine("2. Delegate");
        MyDelegate myDelegate = IsOdd;
        myDelegate += IsEven;
        myDelegate += IsPositive;
        myDelegate += IsNegative;
        myDelegate(5);
        Console.WriteLine("---------------------");

        //Anonymous function
        Console.WriteLine("3. Anonymous function");
        myDelegate += delegate (int num)
        {
            if (num % 2 == 0)
            {
                Console.WriteLine($"{num} is even.");
            }
            else
            {
                Console.WriteLine($"{num} is not even.");
            }
        };

        myDelegate += delegate (int num)
        {
            if (num < 0)
            {
                Console.WriteLine($"{num} is negative.");
            }
            else
            {
                Console.WriteLine($"{num} is not negative.");
            }
        };

        myDelegate += delegate (int num)
        {
            if (num > 0)
            {
                Console.WriteLine($"{num} is positive.");
            }
            else
            {
                Console.WriteLine($"{num} is not positive.");
            }
        };

        myDelegate(5);
        Console.WriteLine("---------------------");

        //Lambda expression
        Console.WriteLine("4. Lambda Expression");
        myDelegate += (num) =>
        {
            if (num % 2 == 0)
            {
                Console.WriteLine($"{num} is even.");
            }
            else
            {
                Console.WriteLine($"{num} is not even.");
            }
        };

        myDelegate += (num) =>
        {
            if (num < 0)
            {
                Console.WriteLine($"{num} is negative.");
            }
            else
            {
                Console.WriteLine($"{num} is not negative.");
            }
        };

        myDelegate += (num) =>
        {
            if (num > 0)
            {
                Console.WriteLine($"{num} is positive.");
            }
            else
            {
                Console.WriteLine($"{num} is not positive.");
            }
        };

        myDelegate(5);
    }
}