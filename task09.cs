using System;

namespace Task9_All_In_One
{
    class Program
    {
        static void Main(string[] args)
        {
            // ===================== Part 01 =====================

            // Problem 1: Enum Weekdays
            Console.WriteLine("Weekdays Enum:");
            foreach (Weekdays day in Enum.GetValues(typeof(Weekdays)))
            {
                Console.WriteLine($"{day} = {(int)day}");
            }

            // Question:
            // Explicit values prevent errors when enum values are used in databases, files, or APIs.

            // ----------------------------------------------------

            // Problem 2: Grades enum with short
            Console.WriteLine("\nGrades Enum:");
            foreach (Grades g in Enum.GetValues(typeof(Grades)))
            {
                Console.WriteLine($"{g} = {(short)g}");
            }

            // Question:
            // Assigning a value outside the range causes a compilation error or overflow.

            // ----------------------------------------------------

            // Problem 3: Person with Department
            Person p1 = new Person("Ali", "IT");
            Person p2 = new Person("Sara", "HR");
            p1.Print();
            p2.Print();

            // Question:
            // virtual allows derived classes to override the property behavior.

            // ----------------------------------------------------

            // Problem 4: Child class with sealed Salary
            Child child = new Child(5000);
            child.DisplaySalary();

            // Question:
            // sealed prevents further overriding to ensure behavior consistency.

            // ----------------------------------------------------

            // Problem 5: Static Utility Method
            Console.WriteLine("\nPerimeter: " + Utility.RectanglePerimeter(5, 10));

            // Question:
            // Static members belong to the class, object members belong to instances.

            // ----------------------------------------------------

            // Problem 6: Operator Overloading
            ComplexNumber c1 = new ComplexNumber(2, 3);
            ComplexNumber c2 = new ComplexNumber(1, 4);
            ComplexNumber c3 = c1 * c2;
            Console.WriteLine($"\nComplex Multiply: {c3}");

            // Question:
            // Not all operators can be overloaded (e.g., =, ?:).

            // ----------------------------------------------------

            // Problem 7: Gender enum with byte
            Console.WriteLine($"\nGender enum size: {sizeof(byte)} bytes");
            Console.WriteLine($"Default enum size: {sizeof(int)} bytes");

            // Question:
            // Change enum type to save memory or match external systems.

            // ----------------------------------------------------

            // Problem 8: Temperature Conversion
            Console.WriteLine("\nCelsius to Fahrenheit: " + Utility.CelsiusToFahrenheit(25));

            // Question:
            // Static classes cannot be instantiated.

            // ----------------------------------------------------

            // Problem 9: Enum.TryParse
            Console.WriteLine("\nTryParse Grades:");
            if (Enum.TryParse("A", out Grades grade))
                Console.WriteLine($"Parsed: {grade}");
            else
                Console.WriteLine("Invalid Grade");

            // Question:
            // TryParse avoids exceptions and improves safety.

            // ----------------------------------------------------

            // Problem 10: Equals in Employee
            Employee e1 = new Employee(1, "Ali");
            Employee e2 = new Employee(1, "Ali");
            Console.WriteLine("\nEmployee Equals: " + e1.Equals(e2));

            // Question:
            // Equals compares content, == compares references (for classes).

            // Question:
            // Overriding ToString improves readability and debugging.

            // ----------------------------------------------------

            // Problem 11: Generic Max Method
            Console.WriteLine("\nMax Int: " + Helper.Max(5, 10));
            Console.WriteLine("Max Double: " + Helper.Max(5.5, 3.2));
            Console.WriteLine("Max String: " + Helper.Max("Ali", "Sara"));

            // Question:
            // Generics can be constrained using where T : IComparable<T>

            // ----------------------------------------------------

            // Problem 12: ReplaceArray
            int[] nums = { 1, 2, 2, 3 };
            Helper2<int>.ReplaceArray(nums, 2, 9);
            Console.WriteLine("\nReplaced Int Array: " + string.Join(",", nums));

            string[] names = { "Ali", "Sara", "Ali" };
            Helper2<string>.ReplaceArray(names, "Ali", "Omar");
            Console.WriteLine("Replaced String Array: " + string.Join(",", names));

            // Question:
            // Generic methods work independently, generic classes store type info.

            // ----------------------------------------------------

            // Problem 13: Non-generic Swap for Rectangle
            Rectangle r1 = new Rectangle(10, 5);
            Rectangle r2 = new Rectangle(20, 8);
            Rectangle.Swap(ref r1, ref r2);

            // Question:
            // Generic swap avoids duplicate code.

            // ----------------------------------------------------

            // Problem 14: Department search
            Department d1 = new Department("IT");
            Employee emp = new Employee(2, "Mona", d1);

            // Question:
            // Overriding Equals ensures accurate object comparison.

            // ----------------------------------------------------

            // Problem 15: Struct vs Class comparison
            Circle s1 = new Circle(5, "Red");
            Circle s2 = new Circle(5, "Red");
            Console.WriteLine("\nStruct Equals: " + s1.Equals(s2));

            // Question:
            // == is not implemented by default to avoid ambiguity.
        }
    }

    // ===================== Supporting Code =====================

    enum Weekdays { Monday = 1, Tuesday, Wednesday, Thursday, Friday }

    enum Grades : short { F = 1, D, C, B, A }

    enum Gender : byte { Male, Female }

    class Person
    {
        public string Name;
        public virtual string Department { get; set; }

        public Person(string name, string dept)
        {
            Name = name;
            Department = dept;
        }

        public void Print()
        {
            Console.WriteLine($"{Name} - {Department}");
        }
    }

    class Parent
    {
        public virtual int Salary { get; set; }
    }

    class Child : Parent
    {
        public sealed override int Salary { get; set; }

        public Child(int salary)
        {
            Salary = salary;
        }

        public void DisplaySalary()
        {
            Console.WriteLine("\nSalary: " + Salary);
        }
    }

    static class Utility
    {
        public static double RectanglePerimeter(double l, double w)
        {
            return 2 * (l + w);
        }

        public static double CelsiusToFahrenheit(double c)
        {
            return (c * 9 / 5) + 32;
        }
    }

    class ComplexNumber
    {
        public int Real, Imag;

        public ComplexNumber(int r, int i)
        {
            Real = r;
            Imag = i;
        }

        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(
                a.Real * b.Real - a.Imag * b.Imag,
                a.Real * b.Imag + a.Imag * b.Real
            );
        }

        public override string ToString()
        {
            return $"{Real} + {Imag}i";
        }
    }

    class Employee
    {
        public int Id;
        public string Name;
        public Department Department;

        public Employee(int id, string name, Department dept = null)
        {
            Id = id;
            Name = name;
            Department = dept;
        }

        public override bool Equals(object obj)
        {
            Employee e = obj as Employee;
            return e != null && e.Id == Id;
        }

        public override string ToString()
        {
            return $"{Id} - {Name}";
        }
    }

    class Department
    {
        public string Name;

        public Department(string name)
        {
            Name = name;
        }

        public override bool Equals(object obj)
        {
            Department d = obj as Department;
            return d != null && d.Name == Name;
        }
    }

    static class Helper
    {
        public static T Max<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }
    }

    static class Helper2<T>
    {
        public static void ReplaceArray(T[] arr, T oldVal, T newVal)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].Equals(oldVal))
                    arr[i] = newVal;
            }
        }
    }

    struct Rectangle
    {
        public int Length, Width;

        public Rectangle(int l, int w)
        {
            Length = l;
            Width = w;
        }

        public static void Swap(ref Rectangle r1, ref Rectangle r2)
        {
            Rectangle temp = r1;
            r1 = r2;
            r2 = temp;
        }
    }

    struct Circle
    {
        public int Radius;
        public string Color;

        public Circle(int r, string c)
        {
            Radius = r;
            Color = c;
        }
    }
    /*
   ===================== Part 02 (COMMENTS ONLY) =====================

   1- LinkedIn article about class types:
      Discusses reference types, value types, inheritance, polymorphism,
      encapsulation, and real-world usage of classes.

   2- Generalization concept using Generics:
      Writing code once to work with different data types without duplication.

   3- Hierarchy design in real business:
      Designing base and derived classes to represent real business structures
      such as Employee -> Manager -> Director.
   */
}
}