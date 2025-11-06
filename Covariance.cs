using System;
using System.Collections.Generic;

namespace VarianceDemo
{
    // ===== 1️⃣ CÁC LỚP MẪU =====
    class Animal
    {
        public virtual void Speak() => Console.WriteLine("Some animal sound");
    }

    class Dog : Animal
    {
        public override void Speak() => Console.WriteLine("Woof!");
    }

    class Cat : Animal
    {
        public override void Speak() => Console.WriteLine("Meow!");
    }
    // ===== 2️⃣ INTERFACE CÓ TỪ KHÓA out (COVARIANT) =====
    // out => cho phép dùng kiểu con thay cho kiểu cha
    interface ICovariant<out T>
    {
        T GetAnimal();
    }

    class DogProvider : ICovariant<Dog>
    {
        public Dog GetAnimal() => new Dog();
    }

    // ===== 3️⃣ INTERFACE CÓ TỪ KHÓA in (CONTRAVARIANT) =====
    // in => cho phép dùng kiểu cha thay cho kiểu con
    interface IContravariant<in T>
    {
        void Accept(T animal);
    }
    class AnimalProcessor : IContravariant<Animal>
    {
        public void Accept(Animal animal)
        {
            Console.Write("Processing: ");
            animal.Speak();
        }
    }
    // ===== 4️⃣ DELEGATE CÓ COVARIANCE & CONTRAVARIANCE =====
    delegate Animal AnimalCreator();        // Covariance
    delegate void AnimalHandler(Dog dog);   // Contravariance

}