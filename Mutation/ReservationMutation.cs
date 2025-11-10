using GraphQL;
using GraphQL.Types;
using graphQlProject.Type;
using GraphQlProject.Interfaces;
using GraphQlProject.Models;
using GraphQlProject.Type;

namespace GraphQlProject.Mutation
{
    public class ReservationMutation : ObjectGraphType
    {
        public ReservationMutation(IReservationRepository reservationRepository)
        {
            Field<ReservationType>("CreateReservation")
                .Arguments(new QueryArgument<ReservationInputType> { Name = "reservation" })
                .Resolve(context =>
                {
                    var reservation = context.GetArgument<Reservation>("reservation");
                    return reservationRepository.AddReservation(reservation);
                });
        }
    }
}
