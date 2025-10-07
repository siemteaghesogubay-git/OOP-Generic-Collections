using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Generic_Collections
{
    public class Employee


    {



        // Detta är klassens egenskaper (properties).//
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public int Salary { get; set; }


        // Vi skriver om (override) ToString() så att utskriften i konsolen blir mer läsbar
        public override string ToString()
        {
            return $"Id = {Id}, " + "" +
                $"Name = {Name}," +
                $" Age = {Age}, " +
                $"Gender =  {Gender}," +
                $" Address = {Address}," +
                $" Salary = {Salary}";




        } }
}
