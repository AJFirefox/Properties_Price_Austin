namespace Properties_Price_Austin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // First car object
            Car car1 = new Car();
            car1.Make = "Ford";
            car1.Model = "Mustang";

            Console.WriteLine("Car 1: Make = " + car1.Make + ", Model = " + car1.Model);

            // Second car object
            Car car2 = new Car();
            car2.Make = "Honda";
            car2.Model = "Civic";

            // Printing out
            Console.WriteLine("Car 2: Make = " + car2.Make + ", Model = " + car2.Model);
        }
    }
}
