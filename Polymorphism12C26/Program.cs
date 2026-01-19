namespace Polymorphism12C26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal a = new Animal();
            a.makeSound();
            Dog dog = new Dog();
            dog.makeSound();
            Test.writeSomething();
            Customer customer = new Customer();
            customer.makeSound();
            customer.walk();

        }
    }

    class Animal
    {
        public virtual void makeSound() // virtual allows method to be overridden
        {
            Console.WriteLine("Generic animal sound!");
        }
    }
    class Dog : Animal
    {
        public override void makeSound() // override changes the base method
        {
            Console.WriteLine("Woof!");
        }
    }
    class Cat : Animal
    {
        public override void makeSound()
        {
            Console.WriteLine("Meow!");
        }
    }
    class JackRussel : Dog
    {
        public override void makeSound()
        {
            Console.WriteLine("Yap!");
        }
    }
    class Test
    {
        public static void writeSomething() // static - no object required
        {
            Console.WriteLine("Something");
        }
    }

    abstract class Person // abstract - Can't create object of Person
    {
        public abstract void makeSound(); // Method is stated but not defined (Abstract)
        public void walk() // Method is stated and defined (not Abstract)
        {
            Console.WriteLine("Walking");
        }
    }
    class Customer : Person
    {
        public override void makeSound() // Has to be defined in subclass
        {
            Console.WriteLine("Complain!");
        }
    }


}
