using System.Diagnostics.Metrics;
using System.Security.Cryptography.X509Certificates;

namespace OOP_Generic_Collections
{
    internal class Program
    {
        static void Main(string[] args)

        {

           

            // Jag skapar 5 objekt av Employee-klassen med olika värden för deras egenskaper//



            Employee emp1 = new Employee()
            {
                Id = 1,
                Name = "John",
                Age = 25,
                Gender = "Male",
                Address = "Hagvägen 12",
                Salary = 25000,

            };

            Employee emp2 = new Employee()
            {
                Id = 2,
                Name = "Sara",
                Age = 30,
                Gender = "Female",
                Address = "Storgatan 45",
                Salary = 30000,
            };


            Employee emp3 = new Employee()
            {
                Id = 3,
                Name = "Peter",
                Age = 35,
                Gender = "Male",
                Address = "Drottninggatan 67",
                Salary = 35000,
            };


            Employee emp4 = new Employee()
            {
                Id = 4,
                Name = "Eva",
                Age = 28,
                Gender = "Female",
                Address = "Kungsgatan 89",
                Salary = 28000,
            };



            Employee emp5 = new Employee()

            {
                Id = 5,
                Name = " Kalle",
                Age = 40,
                Gender = "Male",
                Address = "Vasagatan 23",
                Salary = 40000,
            };












            Console.WriteLine("=================================== STACK ===================================");



            Stack<Employee> empStack = new Stack<Employee>();

            // Här lägger jag till objekt i stacken genom att använda Push-metoden//



            empStack.Push(emp1);
            empStack.Push(emp2);
            empStack.Push(emp3);
            empStack.Push(emp4);
            empStack.Push(emp5);







            Console.WriteLine("All objects in the stack:");


            // Jag använder foreach för att skriva ut alla objekt i stacken//


            int counter = empStack.Count;

            foreach (Employee emp in empStack)
            {
                Console.WriteLine(emp);
                Console.WriteLine("Items left in stack: " + counter);
                counter--;
            }
            Console.WriteLine("=================================== POP ===================================");

            // Här använder jag pop-metoden för att ta bort objekt från stacken och skriva ut det borttagna objektet//





            while (empStack.Count > 0)
            {
                Employee poppedEmp = empStack.Pop();
                Console.WriteLine("Popped: " + poppedEmp);
                Console.WriteLine("Items left in stack: " + empStack.Count);
            }

            // Här pushar jag tillbaka objekten till stacken för att visa att stacken är tom efter pop-operationerna//
            empStack.Push(emp1);
            empStack.Push(emp2);
            empStack.Push(emp3);
            empStack.Push(emp4);
            empStack.Push(emp5);
            Console.WriteLine("Items in stack after pushing back: " + empStack.Count);











            // Här använder jag peek-metoden för att titta på det översta objektet i stacken utan att ta bort det//


            Console.WriteLine("   Nu tittar jag  på de  översta objekten med Peek():");

            Employee peek1 = empStack.Peek();
            Console.WriteLine("Första Peek: " + peek1);
            Console.WriteLine("Objekt kvar i stacken: " + empStack.Count);

            Employee peek2 = empStack.Peek();
            Console.WriteLine("Andra Peek: " + peek2);
            Console.WriteLine("Objekt kvar i stacken: " + empStack.Count);




            //Här kollar jag om nummer 4 finns i stacken med Contains-metoden// samt if/else sats//


            Console.WriteLine("Tittar på emp4: " + emp4);

            if (empStack.Contains(emp4))
            {
                Console.WriteLine("emp4 finns i stacken.");
            }
            else
            {
                Console.WriteLine("emp4 finns inte i stacken.");


            }



            Console.WriteLine("\n=== Del 2: List ===");

            // Här skapar jag en lista av Employee-objekt//
            List<Employee> empList = new List<Employee>() { emp1, emp2, emp3, emp4, emp5 };
            Console.WriteLine("All objects in the list:");
            foreach (Employee emp in empList)
            {
                Console.WriteLine(emp);



            }


            //Här använder jag contains-metoden för att kolla om viss object  finns i listan// genom  if/else sats//
            if (empList.Contains(emp4))
            {
                Console.WriteLine("emp4 finns i listan." + emp4);
            }
            else
            {
                Console.WriteLine("emp4 finns inte i listan. ");
            }

            
            //Här använder jag mig av Find all -metoden för att hitta en anställd med ett specifikt egenskap  //


            List<Employee> maleEmployees = empList.FindAll(m => m.Gender == "Male");
            Console.WriteLine("\nMale Employees:");
            foreach (Employee emp in maleEmployees)
            {
                Console.WriteLine(emp);
            }






        }



    }
}

    



