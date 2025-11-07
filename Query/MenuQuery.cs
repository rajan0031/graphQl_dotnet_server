using GraphQL;
using GraphQL.Types;
using GraphQlProject.Interfaces;
using GraphQlProject.Type;

namespace GraphQlProject.Query
{


    public class MenuQuery : ObjectGraphType
    {



        public MenuQuery(IMenuRepository menuRepository)
        {


            // here menu is our query name ,ListGraphType is type ofthis field 
            Field<ListGraphType<MenuType>>("Menus").Resolve(context =>
            {
                return menuRepository.GetAllMenu();
            });


            Field<MenuType>("Menu").Arguments(new QueryArgument<IntGraphType> { Name = "menuId" }).Resolve(context =>
            {
                return menuRepository.GetMenuById(context.GetArgument<int>("menuId"));
            });


        }



    }




}