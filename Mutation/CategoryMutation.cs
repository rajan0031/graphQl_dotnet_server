using GraphQL;
using GraphQL.Types;
using graphQlProject.Type;
using GraphQlProject.Interfaces;
using GraphQlProject.Models;
using GraphQlProject.Type;

namespace GraphQlProject.Mutation
{
    public class CategoryMutation : ObjectGraphType
    {
        public CategoryMutation(ICategoryRepository categoryRepository)
        {
            Field<CategoryType>("CreateCategory")
                .Arguments(new QueryArgument<CategoryInputType> { Name = "category" })
                .Resolve(context =>
                {
                    var category = context.GetArgument<Category>("category");
                    return categoryRepository.AddCategory(category);
                });

            Field<CategoryType>("UpdateCategory")
                .Arguments(
                    new QueryArgument<IntGraphType> { Name = "categoryId" },
                    new QueryArgument<CategoryInputType> { Name = "category" }
                )
                .Resolve(context =>
                {
                    var categoryId = context.GetArgument<int>("categoryId");
                    var category = context.GetArgument<Category>("category");
                    return categoryRepository.UpdateCategory(categoryId, category);
                });

            Field<StringGraphType>("DeleteCategory")
                .Arguments(new QueryArgument<IntGraphType> { Name = "categoryId" })
                .Resolve(context =>
                {
                    var categoryId = context.GetArgument<int>("categoryId");
                    categoryRepository.DeleteCategory(categoryId);
                    return "Category Deleted Successfully for id : " + categoryId;
                });
        }
    }
}
