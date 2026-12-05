using System;

namespace Homework
{
    internal class City
    {
        private string _name;
        private string _country;
        private int _population;
        private string _phoneCode;
        private string[] _districts;

        public void InputData()
        {
            Console.Write("Enter city name: ");
            _name = Console.ReadLine();

            Console.Write("Enter country: ");
            _country = Console.ReadLine();

            Console.Write("Enter population: ");
            _population = int.Parse(Console.ReadLine());

            Console.Write("Enter phone code: ");
            _phoneCode = Console.ReadLine();

            Console.Write("Enter number of districts: ");
            int count = int.Parse(Console.ReadLine());
            _districts = new string[count];

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Enter district {i + 1}: ");
                _districts[i] = Console.ReadLine();
            }
        }

        public void PrintData()
        {
            Console.WriteLine($"City: {_name}");
            Console.WriteLine($"Country: {_country}");
            Console.WriteLine($"Population: {_population}");
            Console.WriteLine($"Phone code: {_phoneCode}");
            Console.Write("Districts: ");
            if (_districts != null)
            {
                for (int i = 0; i < _districts.Length; i++)
                {
                    Console.Write(_districts[i]);
                    if (i < _districts.Length - 1)
                    {
                        Console.Write(", ");
                    }
                }
            }
            Console.WriteLine();
        }

        public string GetName()
        {
            return _name;
        }

        public void SetName(string name)
        {
            _name = name;
        }

        public string GetCountry()
        {
            return _country;
        }

        public void SetCountry(string country)
        {
            _country = country;
        }

        public int GetPopulation()
        {
            return _population;
        }

        public void SetPopulation(int population)
        {
            _population = population;
        }

        public string GetPhoneCode()
        {
            return _phoneCode;
        }

        public void SetPhoneCode(string phoneCode)
        {
            _phoneCode = phoneCode;
        }

        public string[] GetDistricts()
        {
            return _districts;
        }

        public void SetDistricts(string[] districts)
        {
            _districts = districts;
        }
    }

    internal class Employee
    {
        private string _fullName;
        private DateTime _birthDate;
        private string _phone;
        private string _email;
        private string _position;
        private string _duties;

        public void InputData()
        {
            Console.Write("Enter full name: ");
            _fullName = Console.ReadLine();

            Console.Write("Enter birth date: ");
            _birthDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Enter phone: ");
            _phone = Console.ReadLine();

            Console.Write("Enter work email: ");
            _email = Console.ReadLine();

            Console.Write("Enter position: ");
            _position = Console.ReadLine();

            Console.Write("Enter job duties: ");
            _duties = Console.ReadLine();
        }

        public void PrintData()
        {
            Console.WriteLine($"Full name: {_fullName}");
            Console.WriteLine($"Birth date: {_birthDate.ToShortDateString()}");
            Console.WriteLine($"Phone: {_phone}");
            Console.WriteLine($"Email: {_email}");
            Console.WriteLine($"Position: {_position}");
            Console.WriteLine($"Duties: {_duties}");
        }

        public string GetFullName()
        {
            return _fullName;
        }

        public void SetFullName(string fullName)
        {
            _fullName = fullName;
        }

        public DateTime GetBirthDate()
        {
            return _birthDate;
        }

        public void SetBirthDate(DateTime birthDate)
        {
            _birthDate = birthDate;
        }

        public string GetPhone()
        {
            return _phone;
        }

        public void SetPhone(string phone)
        {
            _phone = phone;
        }

        public string GetEmail()
        {
            return _email;
        }

        public void SetEmail(string email)
        {
            _email = email;
        }

        public string GetPosition()
        {
            return _position;
        }

        public void SetPosition(string position)
        {
            _position = position;
        }

        public string GetDuties()
        {
            return _duties;
        }

        public void SetDuties(string duties)
        {
            _duties = duties;
        }
    }

    internal class Airplane
    {
        private string _name;
        private string _manufacturer;
        private int _year;
        private string _type;

        public Airplane()
        {
            _name = "Unknown";
            _manufacturer = "Unknown";
            _year = 2000;
            _type = "Passenger";
        }

        public Airplane(string name, string manufacturer)
        {
            _name = name;
            _manufacturer = manufacturer;
            _year = 2000;
            _type = "Passenger";
        }

        public Airplane(string name, string manufacturer, int year, string type)
        {
            _name = name;
            _manufacturer = manufacturer;
            _year = year;
            _type = type;
        }

        public void InputData()
        {
            Console.Write("Enter airplane name: ");
            _name = Console.ReadLine();

            Console.Write("Enter manufacturer: ");
            _manufacturer = Console.ReadLine();

            Console.Write("Enter year: ");
            _year = int.Parse(Console.ReadLine());

            Console.Write("Enter type: ");
            _type = Console.ReadLine();
        }

        public void InputData(string name, string manufacturer, int year, string type)
        {
            _name = name;
            _manufacturer = manufacturer;
            _year = year;
            _type = type;
        }

        public void PrintData()
        {
            Console.WriteLine($"Name: {_name}, Manufacturer: {_manufacturer}, Year: {_year}, Type: {_type}");
        }

        public void PrintData(bool detailed)
        {
            if (detailed)
            {
                Console.WriteLine($"Name: {_name}");
                Console.WriteLine($"Manufacturer: {_manufacturer}");
                Console.WriteLine($"Year: {_year}");
                Console.WriteLine($"Type: {_type}");
            }
            else
            {
                Console.WriteLine($"{_name} ({_year})");
            }
        }

        public string GetName()
        {
            return _name;
        }

        public void SetName(string name)
        {
            _name = name;
        }

        public string GetManufacturer()
        {
            return _manufacturer;
        }

        public void SetManufacturer(string manufacturer)
        {
            _manufacturer = manufacturer;
        }

        public int GetYear()
        {
            return _year;
        }

        public void SetYear(int year)
        {
            _year = year;
        }

        public string GetTypePlane()
        {
            return _type;
        }

        public void SetTypePlane(string type)
        {
            _type = type;
        }
    }

    internal class Matrix
    {
        private int[,] _data;

        public Matrix()
        {
            _data = new int[2, 2];
        }

        public Matrix(int rows, int cols)
        {
            _data = new int[rows, cols];
        }

        public Matrix(int[,] data)
        {
            _data = data;
        }

        public void InputData()
        {
            for (int i = 0; i < _data.GetLength(0); i++)
            {
                for (int j = 0; j < _data.GetLength(1); j++)
                {
                    Console.Write($"Enter [{i},{j}]: ");
                    _data[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }

        public void InputData(int minVal, int maxVal)
        {
            Random rand = new Random();
            for (int i = 0; i < _data.GetLength(0); i++)
            {
                for (int j = 0; j < _data.GetLength(1); j++)
                {
                    _data[i, j] = rand.Next(minVal, maxVal + 1);
                }
            }
        }

        public void PrintData()
        {
            for (int i = 0; i < _data.GetLength(0); i++)
            {
                for (int j = 0; j < _data.GetLength(1); j++)
                {
                    Console.Write(_data[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        public void PrintData(string title)
        {
            Console.WriteLine(title);
            PrintData();
        }

        public int GetMax()
        {
            int max = _data[0, 0];
            for (int i = 0; i < _data.GetLength(0); i++)
            {
                for (int j = 0; j < _data.GetLength(1); j++)
                {
                    if (_data[i, j] > max)
                    {
                        max = _data[i, j];
                    }
                }
            }
            return max;
        }

        public int GetMax(int row)
        {
            int max = _data[row, 0];
            for (int j = 1; j < _data.GetLength(1); j++)
            {
                if (_data[row, j] > max)
                {
                    max = _data[row, j];
                }
            }
            return max;
        }

        public int GetMin()
        {
            int min = _data[0, 0];
            for (int i = 0; i < _data.GetLength(0); i++)
            {
                for (int j = 0; j < _data.GetLength(1); j++)
                {
                    if (_data[i, j] < min)
                    {
                        min = _data[i, j];
                    }
                }
            }
            return min;
        }

        public int GetMin(int row)
        {
            int min = _data[row, 0];
            for (int j = 1; j < _data.GetLength(1); j++)
            {
                if (_data[row, j] < min)
                {
                    min = _data[row, j];
                }
            }
            return min;
        }
    }

    internal class Vector
    {
        public int[] Add(int[] v1, int[] v2)
        {
            int maxLen = v1.Length;
            if (v2.Length > maxLen)
            {
                maxLen = v2.Length;
            }

            int[] res = new int[maxLen];
            for (int i = 0; i < maxLen; i++)
            {
                int a = i < v1.Length ? v1[i] : 0;
                int b = i < v2.Length ? v2[i] : 0;
                res[i] = a + b;
            }
            return res;
        }

        public int[,] Add(int[,] m1, int[,] m2)
        {
            int rows = m1.GetLength(0);
            if (m2.GetLength(0) > rows) rows = m2.GetLength(0);

            int cols = m1.GetLength(1);
            if (m2.GetLength(1) > cols) cols = m2.GetLength(1);

            int[,] res = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int a = (i < m1.GetLength(0) && j < m1.GetLength(1)) ? m1[i, j] : 0;
                    int b = (i < m2.GetLength(0) && j < m2.GetLength(1)) ? m2[i, j] : 0;
                    res[i, j] = a + b;
                }
            }
            return res;
        }

        public int[] Subtract(int[] v1, int[] v2)
        {
            int maxLen = v1.Length;
            if (v2.Length > maxLen)
            {
                maxLen = v2.Length;
            }

            int[] res = new int[maxLen];
            for (int i = 0; i < maxLen; i++)
            {
                int a = i < v1.Length ? v1[i] : 0;
                int b = i < v2.Length ? v2[i] : 0;
                res[i] = a - b;
            }
            return res;
        }

        public int[,] Subtract(int[,] m1, int[,] m2)
        {
            int rows = m1.GetLength(0);
            if (m2.GetLength(0) > rows) rows = m2.GetLength(0);

            int cols = m1.GetLength(1);
            if (m2.GetLength(1) > cols) cols = m2.GetLength(1);

            int[,] res = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int a = (i < m1.GetLength(0) && j < m1.GetLength(1)) ? m1[i, j] : 0;
                    int b = (i < m2.GetLength(0) && j < m2.GetLength(1)) ? m2[i, j] : 0;
                    res[i, j] = a - b;
                }
            }
            return res;
        }

        public int DotProduct(int[] v1, int[] v2)
        {
            int minLen = v1.Length;
            if (v2.Length < minLen)
            {
                minLen = v2.Length;
            }

            int sum = 0;
            for (int i = 0; i < minLen; i++)
            {
                sum += v1[i] * v2[i];
            }
            return sum;
        }

        public int DotProduct(int[,] m1, int[,] m2)
        {
            int rows = m1.GetLength(0);
            if (m2.GetLength(0) < rows) rows = m2.GetLength(0);

            int cols = m1.GetLength(1);
            if (m2.GetLength(1) < cols) cols = m2.GetLength(1);

            int sum = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sum += m1[i, j] * m2[i, j];
                }
            }
            return sum;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            Console.Write("Enter start: ");
            int start = int.Parse(Console.ReadLine());
            Console.Write("Enter end: ");
            int end = int.Parse(Console.ReadLine());
            Console.WriteLine($"Product: {RangeProduct(start, end)}");

            Console.WriteLine("==========");

            // Task 2
            Console.Write("Enter number: ");
            int fibNum = int.Parse(Console.ReadLine());
            Console.WriteLine(IsFibonacci(fibNum));

            Console.WriteLine("==========");

            // Task 3
            int[] arr3 = { 5, 2, 9, 1, 7, 3 };
            Console.WriteLine("1 - Ascending, 2 - Descending");
            int sortChoice = int.Parse(Console.ReadLine());
            bool asc = sortChoice == 1;
            SortArray(arr3, asc);

            for (int i = 0; i < arr3.Length; i++)
            {
                Console.Write(arr3[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("==========");

            // Task 4
            City city = new City();
            city.InputData();
            city.PrintData();

            Console.WriteLine("==========");

            // Task 5
            Employee emp = new Employee();
            emp.InputData();
            emp.PrintData();

            Console.WriteLine("==========");

            // Task 6
            Airplane plane1 = new Airplane();
            Airplane plane2 = new Airplane("Boeing 737", "Boeing", 2018, "Passenger");
            plane1.PrintData();
            plane2.PrintData(true);

            Console.WriteLine("==========");

            // Task 7
            Matrix mat = new Matrix(2, 3);
            mat.InputData(1, 50);
            mat.PrintData("Matrix:");
            Console.WriteLine($"Max: {mat.GetMax()}, Min: {mat.GetMin()}");

            Console.WriteLine("==========");

            // Task 8
            Vector vec = new Vector();
            int[] v1 = { 1, 2, 3 };
            int[] v2 = { 4, 5 };

            int[] vSum = vec.Add(v1, v2);
            int[] vSub = vec.Subtract(v1, v2);
            int vDot = vec.DotProduct(v1, v2);

            Console.Write("Vector add: ");
            for (int i = 0; i < vSum.Length; i++)
            {
                Console.Write(vSum[i] + " ");
            }
            Console.WriteLine();

            Console.Write("Vector sub: ");
            for (int i = 0; i < vSub.Length; i++)
            {
                Console.Write(vSub[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine($"Vector dot: {vDot}");

            int[,] mv1 = { { 1, 2 }, { 3, 4 } };
            int[,] mv2 = { { 5, 6 }, { 7, 8 } };
            int[,] mvSum = vec.Add(mv1, mv2);
            int[,] mvSub = vec.Subtract(mv1, mv2);
            int mvDot = vec.DotProduct(mv1, mv2);

            Console.WriteLine("2D add:");
            for (int i = 0; i < mvSum.GetLength(0); i++)
            {
                for (int j = 0; j < mvSum.GetLength(1); j++)
                {
                    Console.Write(mvSum[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("2D sub:");
            for (int i = 0; i < mvSub.GetLength(0); i++)
            {
                for (int j = 0; j < mvSub.GetLength(1); j++)
                {
                    Console.Write(mvSub[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"2D dot: {mvDot}");
        }

        static long RangeProduct(int a, int b)
        {
            if (a > b)
            {
                int temp = a;
                a = b;
                b = temp;
            }

            long prod = 1;
            for (int i = a; i <= b; i++)
            {
                prod *= i;
            }
            return prod;
        }

        static bool IsFibonacci(int num)
        {
            if (num < 0)
            {
                return false;
            }
            if (num == 0 || num == 1)
            {
                return true;
            }

            int a = 0;
            int b = 1;
            while (b < num)
            {
                int next = a + b;
                a = b;
                b = next;
            }

            return b == num;
        }

        static void SortArray(int[] arr, bool ascending)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    bool needSwap = false;
                    if (ascending)
                    {
                        if (arr[i] > arr[j]) needSwap = true;
                    }
                    else
                    {
                        if (arr[i] < arr[j]) needSwap = true;
                    }

                    if (needSwap)
                    {
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }
        }
    }
}