using GraphQlProject.Models;

namespace GraphQlProject.Interfaces
{

    public interface IReservationRepository
    {

        List<Reservation> GetReservations();

       

        Reservation AddReservation(Reservation reservation);

      
    }

}