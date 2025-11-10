using GraphQL.Types;
using GraphQlProject.Query;
using GraphQlProject.Mutation;
using GraphQlProject.Interfaces;

namespace GraphQlProject.Mutation
{
    public class RootMutation : ObjectGraphType
    {
        public RootMutation(
     IMenuRepository menuRepository,
     ICategoryRepository categoryRepository,
     IReservationRepository reservationRepository)
        {
            Field<MenuMutation>("menuMutation").Resolve(context => new MenuMutation(menuRepository));
            Field<CategoryMutation>("categoryMutation").Resolve(context => new CategoryMutation(categoryRepository));
            Field<ReservationMutation>("reservationMutation").Resolve(context => new ReservationMutation(reservationRepository));
        }

    }
}
