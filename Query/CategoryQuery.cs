using GraphQL;
using GraphQL.Types;
using GraphQlProject.Interfaces;
using GraphQlProject.Type;

namespace GraphQlProject.Query
{


    public class CategoryQuery : ObjectGraphType
    {

        public CategoryQuery(ICategoryRepository categoryRepository, IMenuRepository menuRepository)
        {
            Field<ListGraphType<CategoryType>>("categories").Resolve(context =>
            {
                return categoryRepository.GetCategories();
            });
        }

    }



}