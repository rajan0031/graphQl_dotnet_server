using GraphQL.Types;

namespace GraphQlProject.Query
{
    public class RootQuery : ObjectGraphType
    {
        public RootQuery(CategoryQuery categoryQuery, MenuQuery menuQuery, ReservationQuery reservationQuery)
        {
            Name = "RootQuery";

            // Merge fields from other queries directly into RootQuery
            foreach (var field in categoryQuery.Fields)
                AddField(field);

            foreach (var field in menuQuery.Fields)
                AddField(field);

            foreach (var field in reservationQuery.Fields)
                AddField(field);
        }
    }
}