namespace GraphQlProject.Models
{


    public class Menu
    {


        public int Id { get; set; }
        public string? Name { get; set; }

        public string? Description { get; set; }

        public double? Price { get; set; } // ? is iused to mak the value is nullable , means it will must have  avalue 


    }

}