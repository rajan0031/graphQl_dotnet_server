using GraphQlProject.Interfaces;
using GraphQlProject.Models;
using Microsoft.EntityFrameworkCore;
using GraphQlProject.Data;

namespace GraphQlProject.Services
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly GraphQLDbContext dbcontext;

        public ReservationRepository(GraphQLDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public List<Reservation> GetReservations()
        {
            return dbcontext.Reservations.ToList();
        }

        public Reservation AddReservation(Reservation reservation)
        {
            dbcontext.Reservations.Add(reservation);
            dbcontext.SaveChanges();
            return reservation;
        }
    }
}