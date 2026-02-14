using System;

// ============================================================
// TASK 7 - OOP in C# - Full Solution
// Based on TypeA.cs and TypeB.cs demos (Access Modifiers)
// ============================================================

namespace Task7Solution
{
    #region PART 01 - Problem 1: Car Class with Multiple Constructors

    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public double Price { get; set; }

        // 1. Default constructor
        public Car()
        {
            Id = 0;
            Brand = "Unknown";
            Price = 0.0;
        }

        // 2. Constructor with one parameter (Id)
        public Car(int id)
        {
            Id = id;
            Brand = "Unknown";
            Price = 0.0;
        }

        // 3. Constructor with two parameters (Id, Brand)
        public Car(int id, string brand)
        {
            Id = id;
            Brand = brand;
            Price = 0.0;
        }

        // 4. Constructor with all three parameters
        public Car(int id, string brand, double price)
        {
            Id = id;
            Brand = brand;
            Price = price;
        }

        public override string ToString()
        {
            return $"Car [ Id={Id}, Brand={Brand}, Price={Price} ]";
        }
    }

    /*
     * QUESTION: Why does defining a custom constructor suppress the default constructor?
     *
     * Answer:
     * In C#, if you do NOT define any constructor, the compiler automatically generates
     * a parameterless default constructor for you. However, the moment you define ANY
     * custom constructor (with parameters), the compiler no longer generates the default
     * one — it assumes you are taking control of initialization yourself.
     * This prevents accidental creation of uninitialized objects when the developer
     * intended to require certain values at construction time.
     * To keep the default constructor alongside custom ones, you must explicitly define it.
     */

    #endregion

    #region PART 01 - Problem 2: Calculator with Overloaded Sum() Methods

    public class Calculator
    {
        // Overload 1: Add two integers
        public int Sum(int a, int b)
        {
            return a + b;
        }

        // Overload 2: Add three integers
        public int Sum(int a, int b, int c)
        {
            return a + b + c;
        }

        // Overload 3: Add two doubles
        public double Sum(double a, double b)
        {
            return a + b;
        }
    }

    /*
     * QUESTION: How does method overloading improve code readability and reusability?
     *
     * Answer:
     * Method overloading allows multiple methods to share the same meaningful name (e.g., Sum)
     * while differing in parameter count or type. This improves:
     *   - Readability: Callers use one intuitive name instead of Sum2Ints, Sum3Ints, SumDoubles.
     *   - Reusability: The logic is grouped under one semantic concept.
     *   - Maintainability: Easier to find and update related logic.
     * The compiler resolves which version to call at compile time based on the argument types
     * — this is called static (compile-time) binding / early binding.
     */

    #endregion

    #region PART 01 - Problem 3 & 4 & 5: Parent / Child with Constructor Chaining & Overriding

    public class Parent
    {
        public int X { get; set; }
        public int Y { get; set; }

        // Base constructor
        public Parent(int x, int y)
        {
            X = x;
            Y = y;
        }

        // Problem 4: Virtual method — can be overridden by child
        public virtual int Product()
        {
            Console.WriteLine("[Parent] Product() called.");
            return X * Y;
        }

        // Problem 5: Override ToString()
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }

    public class Child : Parent
    {
        public int Z { get; set; }

        // Problem 3: Constructor chaining using base()
        public Child(int x, int y, int z) : base(x, y)
        {
            Z = z;
        }

        // Problem 4a: Hiding using 'new' — hides the parent method, does NOT override
        // Uncommenting this would hide Parent.Product() when called via Child reference
        // public new int Product()
        // {
        //     Console.WriteLine("[Child - new] Product() called.");
        //     return X * Y * Z;
        // }

        // Problem 4b: Overriding using 'override' — true polymorphic override
        public override int Product()
        {
            Console.WriteLine("[Child - override] Product() called.");
            return X * Y * Z;
        }

        // Problem 5: Override ToString()
        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }
    }

    /*
     * QUESTION (Problem 3): What is the purpose of constructor chaining?
     *
     * Answer:
     * Constructor chaining (using base() or this()) allows a derived class constructor
     * to reuse the initialization logic of a base class constructor, avoiding code
     * duplication. It ensures that the base class is always properly initialized before
     * the derived class adds its own initialization steps.
     *
     * QUESTION (Problem 4): How does 'new' differ from 'override'?
     *
     * Answer:
     * - 'override': Replaces the base method in the vtable. When a Parent reference
     *   points to a Child object, calling Product() uses the CHILD version (polymorphism).
     *
     * - 'new': Hides the base method. When a Parent reference points to a Child object,
     *   calling Product() still uses the PARENT version. Only a Child reference calls
     *   the Child version. 'new' breaks polymorphism.
     *
     * Example:
     *   Parent p = new Child(1, 2, 3);
     *   p.Product(); // 'override' => Child version | 'new' => Parent version
     *
     * QUESTION (Problem 5): Why is ToString() often overridden?
     *
     * Answer:
     * ToString() is defined in System.Object (the root of all C# classes). By default it
     * returns the fully qualified type name, which is not useful. Overriding it lets you
     * provide a human-readable representation of an object, useful for debugging,
     * logging, and Console.WriteLine(). It also demonstrates polymorphism since
     * Console.WriteLine() calls ToString() internally.
     */

    #endregion

    #region PART 01 - Problem 6 & 7: IShape Interface with Default Implementation

    public interface IShape
    {
        // Problem 6: get-only Area property
        double Area { get; }

        // Problem 6: Draw method
        void Draw();

        // Problem 7: Default implementation (C# 8.0+)
        void PrintDetails()
        {
            Console.WriteLine($"Shape Details => Area: {Area}");
        }
    }

    // Problem 6: Rectangle implementing IShape
    public class Rectangle : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double Area => Width * Height;

        public void Draw()
        {
            Console.WriteLine($"Drawing Rectangle: Width={Width}, Height={Height}");
        }
    }

    // Problem 7: Circle implementing IShape (uses default PrintDetails())
    public class Circle : IShape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public double Area => Math.PI * Radius * Radius;

        public void Draw()
        {
            Console.WriteLine($"Drawing Circle: Radius={Radius}");
        }
    }

    /*
     * QUESTION (Problem 6): Why can't you create an instance of an interface directly?
     *
     * Answer:
     * Interfaces only define a contract (what methods/properties must exist) — they contain
     * no object state or full method implementations (before C# 8.0). Since there is no
     * concrete implementation or memory layout, the runtime cannot instantiate them.
     * You must use a class that implements the interface. The interface reference is simply
     * a typed "view" into an object that fulfills the contract.
     *
     * QUESTION (Problem 7): Benefits of default implementations in interfaces (C# 8.0)?
     *
     * Answer:
     * Default interface methods allow:
     *   1. API Evolution: Add new methods to interfaces without breaking existing implementors.
     *   2. Code Reuse: Share common behavior across all implementors without a base class.
     *   3. Mixin-like behavior: Combine multiple interfaces with shared logic.
     * Classes that want custom behavior can still override the default.
     */

    #endregion

    #region PART 01 - Problem 8: IMovable Interface

    public interface IMovable
    {
        void Move();
    }

    // Car already defined above — creating a separate MovableCar for clarity
    public class MovableCar : IMovable
    {
        public string Brand { get; set; }

        public MovableCar(string brand)
        {
            Brand = brand;
        }

        public void Move()
        {
            Console.WriteLine($"{Brand} is moving!");
        }
    }

    /*
     * QUESTION: Why use an interface reference to access implementing class methods?
     *
     * Answer:
     * Using an interface reference (IMovable car = new MovableCar("Toyota")) achieves:
     *   1. Abstraction: The consumer depends on the contract, not the concrete type.
     *   2. Polymorphism: Any IMovable implementor can be swapped without changing the consumer.
     *   3. Loose Coupling: Components are easier to test, replace, and maintain.
     *   4. Dependency Injection: Enables passing different implementations at runtime.
     */

    #endregion

    #region PART 01 - Problem 9: Multiple Interface Implementation (IReadable, IWritable)

    public interface IReadable
    {
        void Read();
    }

    public interface IWritable
    {
        void Write();
    }

    public class MyFile : IReadable, IWritable
    {
        public string FileName { get; set; }

        public MyFile(string fileName)
        {
            FileName = fileName;
        }

        public void Read()
        {
            Console.WriteLine($"Reading from file: {FileName}");
        }

        public void Write()
        {
            Console.WriteLine($"Writing to file: {FileName}");
        }
    }

    /*
     * QUESTION: How does C# overcome single inheritance limitation with interfaces?
     *
     * Answer:
     * C# only allows a class to inherit from ONE base class (single class inheritance).
     * However, a class can implement MULTIPLE interfaces. This allows a class to fulfill
     * multiple contracts / roles simultaneously (e.g., IReadable + IWritable) without
     * the complexity and ambiguity problems of multiple class inheritance (the "diamond problem").
     * Interfaces define WHAT to do; the class defines HOW — so there is no conflict.
     */

    #endregion

    #region PART 01 - Problem 10: Abstract Base Class Shape with virtual & abstract methods

    public abstract class Shape
    {
        // Virtual method: has a default implementation, can be overridden
        public virtual void Draw()
        {
            Console.WriteLine("Drawing Shape");
        }

        // Abstract method: NO implementation, MUST be overridden in derived class
        public abstract double CalculateArea();
    }

    public class Rect : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rect(double width, double height)
        {
            Width = width;
            Height = height;
        }

        // Override virtual Draw()
        public override void Draw()
        {
            Console.WriteLine($"Drawing Rectangle [{Width} x {Height}]");
        }

        // Implement abstract CalculateArea()
        public override double CalculateArea()
        {
            return Width * Height;
        }
    }

    /*
     * QUESTION: Difference between virtual and abstract method?
     *
     * Answer:
     * - virtual: Provides a default implementation in the base class.
     *            Derived classes CAN override it but are NOT required to.
     *            The base class itself can be instantiated.
     *
     * - abstract: Has NO implementation in the base class.
     *             Derived classes MUST override it.
     *             The class containing abstract methods must itself be abstract
     *             and CANNOT be instantiated directly.
     *
     * Use abstract when every subclass must provide its own version.
     * Use virtual when a sensible default exists but customization is allowed.
     */

    #endregion

    #region PART 02: class vs struct & Class Relations

    /*
     * ============================================================
     * PART 02 - Question 1: Difference between class and struct in C#
     * ============================================================
     *
     * | Feature              | class                        | struct                        |
     * |----------------------|------------------------------|-------------------------------|
     * | Type Category        | Reference type               | Value type                    |
     * | Memory Location      | Stored on the Heap           | Stored on the Stack           |
     * | Default Value        | null                         | Zeroed fields (not null)      |
     * | Inheritance          | Supports inheritance         | Cannot inherit (only interfaces)|
     * | Constructor          | Default constructor free     | Must init all fields          |
     * | Nullability          | Can be null                  | Cannot be null (unless Nullable<T>)|
     * | Assignment           | Copies reference             | Copies entire value           |
     * | Performance          | Heap allocation overhead     | Faster for small, short-lived data|
     * | Use Case             | Complex, large objects       | Small, lightweight data (Point, Color)|
     *
     * Rule of thumb: Use struct for small immutable data (e.g., coordinates).
     *                Use class for objects with identity, behavior, and state.
     *
     * ============================================================
     * PART 02 - Question 2: Relations between classes (beyond inheritance)
     * ============================================================
     *
     * 1. INHERITANCE (IS-A):
     *    A derived class IS-A type of the base class.
     *    Example: Dog IS-A Animal.
     *    Code: class Dog : Animal { }
     *
     * 2. COMPOSITION (HAS-A — strong ownership):
     *    One class contains another as a member. The child cannot exist independently.
     *    Example: Car HAS-A Engine. If Car is destroyed, Engine is too.
     *    Code: class Car { Engine engine = new Engine(); }
     *
     * 3. AGGREGATION (HAS-A — weak ownership):
     *    One class references another, but the referenced object can exist independently.
     *    Example: Department HAS-A Teacher. Teacher exists even if Department is removed.
     *    Code: class Department { Teacher teacher; } // teacher passed from outside
     *
     * 4. ASSOCIATION (USES-A):
     *    A loose relationship where two classes interact but don't own each other.
     *    Example: Student USES-A Library (temporarily).
     *    Code: void Borrow(Library lib) { lib.GetBook(); }
     *
     * 5. DEPENDENCY (USES temporarily):
     *    One class uses another only within a method (parameter or local variable).
     *    Weakest coupling.
     *    Code: void Print(Printer p) { p.Print(); }
     *
     * 6. REALIZATION / IMPLEMENTATION:
     *    A class implements an interface contract.
     *    Example: Circle realizes IShape.
     *    Code: class Circle : IShape { }
     */

    #endregion

    #region PART 03 BONUS: Static vs Dynamic Binding

    /*
     * ============================================================
     * PART 03 BONUS - Static vs Dynamic Binding
     * ============================================================
     *
     * STATIC BINDING (Early Binding / Compile-Time Binding):
     * --------------------------------------------------------
     * The method call is resolved at COMPILE TIME by the compiler.
     * The compiler knows exactly which method to invoke based on the
     * declared type and method signature.
     *
     * Applies to:
     *   - Method overloading (same name, different parameters)
     *   - Non-virtual methods
     *   - Methods called on value types (structs)
     *   - Static methods
     *
     * Example:
     *   Calculator c = new Calculator();
     *   c.Sum(1, 2);       // Compiler binds to Sum(int, int) at compile time
     *   c.Sum(1.0, 2.0);   // Compiler binds to Sum(double, double) at compile time
     *
     * DYNAMIC BINDING (Late Binding / Runtime Binding):
     * --------------------------------------------------
     * The method call is resolved at RUNTIME based on the actual
     * type of the object (not the declared reference type).
     * Enabled by virtual/override and the vtable (virtual dispatch table).
     *
     * Applies to:
     *   - virtual + override methods
     *   - abstract method implementations
     *   - Interface method calls through interface references
     *   - The 'dynamic' keyword
     *
     * Example:
     *   Parent p = new Child(2, 3, 4);
     *   p.Product();
     *   // At RUNTIME, CLR checks actual type (Child) and calls Child.Product()
     *   // This is dynamic binding — resolved at runtime, not compile time.
     *
     * Key difference in relation to TypeA / TypeB demo:
     *   The access modifiers in TypeA/TypeB demonstrate visibility (static concept).
     *   Dynamic binding is about WHICH version of a method executes at runtime
     *   when virtual dispatch is involved.
     *
     * Summary Table:
     * | Aspect          | Static Binding          | Dynamic Binding              |
     * |-----------------|-------------------------|------------------------------|
     * | Resolved at     | Compile time            | Runtime                      |
     * | Performance     | Faster                  | Slight overhead (vtable)     |
     * | Flexibility     | Less flexible           | Highly flexible              |
     * | Mechanism       | Overloading, static     | virtual/override, interfaces |
     * | Polymorphism    | No                      | Yes (runtime polymorphism)   |
     */

    #endregion

    // ============================================================
    // MAIN PROGRAM — Demonstrating everything
    // ============================================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============ PROBLEM 1: Car Constructors ============");
            Car c1 = new Car();
            Car c2 = new Car(1);
            Car c3 = new Car(2, "Toyota");
            Car c4 = new Car(3, "BMW", 75000.99);
            Console.WriteLine(c1);
            Console.WriteLine(c2);
            Console.WriteLine(c3);
            Console.WriteLine(c4);

            Console.WriteLine("\n============ PROBLEM 2: Calculator Overloads ============");
            Calculator calc = new Calculator();
            Console.WriteLine($"Sum(3, 4)          = {calc.Sum(3, 4)}");
            Console.WriteLine($"Sum(1, 2, 3)       = {calc.Sum(1, 2, 3)}");
            Console.WriteLine($"Sum(2.5, 3.7)      = {calc.Sum(2.5, 3.7)}");

            Console.WriteLine("\n============ PROBLEM 3: Constructor Chaining ============");
            Child child = new Child(2, 3, 4);
            Console.WriteLine($"Child created with X={child.X}, Y={child.Y}, Z={child.Z}");

            Console.WriteLine("\n============ PROBLEM 4: override vs new ============");
            // Dynamic binding — Parent reference, Child object
            Parent pRef = new Child(2, 3, 4);
            Console.WriteLine("Calling Product() via Parent reference (Child object):");
            Console.WriteLine($"Result = {pRef.Product()}");
            // (Switch the Child class between 'new' and 'override' to see the difference)

            Console.WriteLine("\n============ PROBLEM 5: ToString() Polymorphism ============");
            Parent parent = new Parent(5, 6);
            Child childObj = new Child(5, 6, 7);
            Console.WriteLine($"Parent.ToString() = {parent}");
            Console.WriteLine($"Child.ToString()  = {childObj}");

            Console.WriteLine("\n============ PROBLEM 6: IShape - Rectangle ============");
            Rectangle rect = new Rectangle(4, 5);
            rect.Draw();
            Console.WriteLine($"Area = {rect.Area}");

            Console.WriteLine("\n============ PROBLEM 7: Default Interface Method - Circle ============");
            Circle circle = new Circle(3);
            circle.Draw();
            ((IShape)circle).PrintDetails(); // Call default interface method

            Console.WriteLine("\n============ PROBLEM 8: IMovable ============");
            IMovable movable = new MovableCar("Tesla");
            movable.Move();

            Console.WriteLine("\n============ PROBLEM 9: Multiple Interfaces ============");
            MyFile file = new MyFile("data.txt");
            file.Read();
            file.Write();

            Console.WriteLine("\n============ PROBLEM 10: Abstract Class Shape ============");
            Shape shape = new Rect(6, 7);
            shape.Draw();
            Console.WriteLine($"CalculateArea() = {shape.CalculateArea()}");

            Console.WriteLine("\n============ END OF SOLUTION ============");
        }
    }
}
