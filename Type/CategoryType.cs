using GraphQL.Types;
using GraphQlProject.Interfaces;
using GraphQlProject.Models;

namespace GraphQlProject.Type
{


    public class CategoryType : ObjectGraphType<Category>
    {

        public CategoryType(IMenuRepository menuRepository)
        {
            Field(c => c.Id);
            Field(c => c.Name);
            Field(c => c.ImageUrl);
            // here menu is our query name ,ListGraphType is type ofthis field 
            Field<ListGraphType<MenuType>>("Menus").Resolve(context =>
            {
                return menuRepository.GetAllMenu();
            });

        }

    }

}