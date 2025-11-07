using GraphQlProject.Mutation;
using GraphQlProject.Query;

namespace GraphQlProject.Schema
{


    public class MenuSchema : GraphQL.Types.Schema
    {


        public MenuSchema(MenuQuery menuQuery, MenuMutation menuMutation)
        {
            Query = menuQuery;
            Mutation = menuMutation;
        }// here we will store our mutations 

    }

}