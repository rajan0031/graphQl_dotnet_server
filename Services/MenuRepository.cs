using GraphQlProject.Data;
using GraphQlProject.Interfaces;
using GraphQlProject.Models;

namespace GraphQlProject.Services
{


    public class MenuRepository : IMenuRepository
    {

        // right now we are adding the dummy list here , later on we will add or database also 

        private GraphQLDbContext dbContext;

        public MenuRepository(GraphQLDbContext dbContext) // this is injection of db context
        {
            this.dbContext = dbContext;
        }





        public Menu AddMenu(Menu menu)
        {
            dbContext.Menus.Add(menu);
            dbContext.SaveChanges();
            return menu;
        }


        public void DeleteMenu(int id)
        {
            var menuResult = dbContext.Menus.Find(id);
            if (menuResult == null)
            {
                throw new KeyNotFoundException($"Menu with Id {id} not found.");
            }

            dbContext.Menus.Remove(menuResult);
            dbContext.SaveChanges();
        }

        public List<Menu> GetAllMenu()
        {
            return dbContext.Menus.ToList();
        }

        public Menu GetMenuById(int id)
        {

            var menu = dbContext.Menus.Find(id);
            if (menu == null)
                throw new KeyNotFoundException($"Menu with Id {id} not found.");
            return menu;

        }

        public Menu UpdateMenu(int id, Menu menu)
        {
            var menuResult = dbContext.Menus.Find(id);
            if (menuResult == null)
            {
                throw new KeyNotFoundException($"Menu with Id {id} not found.");
            }
            menuResult.Name = menu.Name;
            menuResult.Description = menu.Description;
            menuResult.Price = menu.Price;
            dbContext.SaveChanges();
            return menu;
        }



    }








}