using VarianceDemo;
class Program
{
  static void Main()
  {
    Console.WriteLine("=== Covariance Example ===");
    ICovariant<Dog> dogProvider = new DogProvider();
    ICovariant<Animal> animalProvider = dogProvider; // ✅ allowed because of 'out T'
    Animal a = animalProvider.GetAnimal();
    a.Speak();

    Console.WriteLine("\n=== Contravariance Example ===");
    IContravariant<Animal> animalProc = new AnimalProcessor();
    IContravariant<Dog> dogProc = animalProc; // ✅ allowed because of 'in T'
    dogProc.Accept(new Dog());

    Console.WriteLine("\n=== Delegate Covariance ===");
    AnimalCreator creator = CreateDog; // returns Dog
    Animal animal = creator(); // ✅ Dog → Animal (covariant return type)
    animal.Speak();

    Console.WriteLine("\n=== Delegate Contravariance ===");
    AnimalHandler handler = HandleAnimal; // takes Animal
    handler(new Dog()); // ✅ Dog → Animal (contravariant parameter)
  }

  static Dog CreateDog() => new Dog();

  static void HandleAnimal(Animal a)
  {
    Console.Write("Handled: ");
    a.Speak();
  }
}