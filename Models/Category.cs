


namespace GraphQlProject.Models
{


    public class Category
    {

        public int Id { get; set; }

        public String? Name { get; set; }


        public String? ImageUrl { get; set; }


        public ICollection<Menu>? Menus { get; set; } // Navigation property to represent the one-to-many relationship with Menu


    }

}