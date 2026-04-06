using Xunit;
using Domain;
using FluentAssertions;
namespace FlightTest
{
    public class FlightSpecifications
    {
        [Theory]
        [InlineData(3, 1, 2)]
        [InlineData(6, 3, 3)]
        [InlineData(10, 4, 6)]
        public void Bookings_reduces_the_number_of_seats(int seatCapacity, int numberOfSeatsToBook,
            int numberOfRemainingSeats)
        {
            var flight = new Flight(seatCapacity: seatCapacity);

            flight.Book("chioma@learing.com", numberOfSeatsToBook);

            flight.RemainingNumberOfSeats.Should().Be(numberOfRemainingSeats);

        }
        [Fact]
        public void Avoids_Overbooking()
        {
            // Given
            var flight = new Flight(seatCapacity: 4);
            // When
            var error = flight.Book("chiomaGloria@learning.com", 5);
            // Then
            error.Should().BeOfType<OverbookingError>();
        }
        [Fact]
        public void Booking_successful()
        {
            var flight = new Flight(seatCapacity: 3);
            var error = flight.Book("chiomaGloria@learning.com", 1);
            error.Should().BeNull();
        }

        [Fact]
        public void Remembers_Bookings()
        {
            var flight = new Flight(seatCapacity: 150);
            flight.Book(passengerEmail: "abc.com", numberOfSeats: 4);
            flight.BookingList.Should().ContainEquivalentOf(new Booking ( "abc.com", 4 ));
        }

        [Theory]
        [InlineData(3, 1, 1, 3)]
        [InlineData(6, 4, 1, 3)]
        [InlineData(8, 5, 4, 7)]
        public void Cancel_bookings(
            int initialCapacity,
            int numberOfSeatsToBook,
            int numberOfSeatsToCancel,
            int remainingNumberOfSeats
            )
        {
            //Given step
            var flight = new Flight(initialCapacity);
            flight.Book("a@b.com", numberOfSeatsToBook);

            //When step
            flight.CancelBooking(passengerEmail: "a@b.com", numberOfSeats: numberOfSeatsToCancel);

            //Then step
            flight.RemainingNumberOfSeats.Should().Be(remainingNumberOfSeats);
        }

        [Fact]
        public void Doesnt_cancel_bookings_for_passengers_who_have_not_booked()
        {
            var flight = new Flight(3);
            var error = flight.CancelBooking(passengerEmail: "a@b.com", numberOfSeats: 2);
            error.Should().BeOfType<BookingNotFoundError>();
        }

        [Fact]
        public void Returns_null_when_successfully_cancels_a_booking()
        {
            var flight = new Flight(3);
            flight.Book(passengerEmail: "a@b.com", numberOfSeats: 1);
            var error = flight.CancelBooking(passengerEmail: "a@b.com", numberOfSeats: 1);
            error.Should().BeNull();
        }
    }
}
