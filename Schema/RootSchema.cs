using GraphQL.Types;
using GraphQlProject.Mutation;
using GraphQlProject.Query;

namespace GraphQlProject.Schema
{

    public class RoootSchema : GraphQL.Types.Schema
    {

        public RoootSchema(IServiceProvider serviceProvider) : base(serviceProvider)
        {


            Query = serviceProvider.GetRequiredService<RootQuery>();

            Mutation = serviceProvider.GetRequiredService<RootMutation>();

        }

    }

}