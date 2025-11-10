using GraphQL.Types;

namespace graphQlProject.Type
{
    public class CategoryInputType : InputObjectGraphType
    {
        public CategoryInputType()
        {




            Field<IntGraphType>("id");
            Field<StringGraphType>("name");
            Field<StringGraphType>("imageurl");




        }
    }
}