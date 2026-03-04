using CinemaTicketSystem;

namespace CinemaTests
{
    public class UnitTest1
    {
        const int freeChildTicket= 0;
        const int basicTicket = 300;
        const int childTicket = 180;
        const int oldPeopleTicket = 150;
        const int studentsTicket = 240;
        const int morningTicket = 255;
        const int wenesdayTicket = 210;
        const int vipTicket = 600;
        const int vipOldestTicket = 300;
        const int vipStudentstTicket = 480;
        // const int maxTicket =;



        //выход за минимальную границу возраста
        [Fact]
        public void AgeMinValue()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest ();
            request.Age = -2;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(5);
            request.IsStudent = false;
            request.Day = DayOfWeek.Monday;

            Assert.Throws<ArgumentOutOfRangeException>(() => calculator.CalculatePrice(request));
        }


        //выход за максимальную границу возраста
        [Fact]
        public void AgeMaxValue()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 122;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(5);
            request.IsStudent = false;
            request.Day = DayOfWeek.Monday;

            Assert.Throws<ArgumentOutOfRangeException>(() => calculator.CalculatePrice(request));
        }


        //исключение на пустоту
        [Fact]
        public void NullEx()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
         
           request=null;

            Assert.Throws<ArgumentNullException>(() => calculator.CalculatePrice(request));
        }


        //обычный билет без скидок
        [Fact]
        public void RegularTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 26;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(13);
            request.IsStudent = false;
            request.Day = DayOfWeek.Monday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(basicTicket, price);
        }


        //билет для пенсионеров на границе возраста
        [Fact]
        public void RetiredPeopleTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 65;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(13);
            request.IsStudent = false;
            request.Day = DayOfWeek.Monday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(oldPeopleTicket, price);
        }

        //детский билет
        [Fact]
        public void ChildTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 7;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(13);
            request.IsStudent = false;
            request.Day = DayOfWeek.Monday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(childTicket, price);
        }


        //студенческий билет
        [Fact]
        public void StudentTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 19;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(13);
            request.IsStudent = true;
            request.Day = DayOfWeek.Monday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(studentsTicket, price);
        }


        //скидка по средам
        [Fact]
        public void WednesdayTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 26;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(13);
            request.IsStudent = false;
            request.Day = DayOfWeek.Wednesday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(wenesdayTicket, price);
        }

        //утренняя скидка
        [Fact]
        public void MorningTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 26;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(11);
            request.IsStudent = false;
            request.Day = DayOfWeek.Monday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(morningTicket, price);
        }


        //бесплатные билеты для детей
        [Fact]
        public void FreeChildTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 5;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(13);
            request.IsStudent = false;
            request.Day = DayOfWeek.Monday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(freeChildTicket, price);
        }

        //вип билет
        [Fact]
        public void VipTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 26;
            request.IsVip = true;
            request.SessionTime = TimeSpan.FromHours(13);
            request.IsStudent = false;
            request.Day = DayOfWeek.Monday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(vipTicket, price);
        }


        //случаи когда применимо несколько скидок одновременно
        [Fact]
        public void SaleTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 26;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(10);
            request.IsStudent = false;
            request.Day = DayOfWeek.Wednesday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(wenesdayTicket, price);
        }

        //правило применения максимальной скидки
        [Fact]
        public void SaleMaxTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 67;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(10);
            request.IsStudent = false;
            request.Day = DayOfWeek.Wednesday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(oldPeopleTicket, price);
        }


        //возраст на границах
        [Fact]
        public void BorderAgeTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 6;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(15);
            request.IsStudent = false;
            request.Day = DayOfWeek.Saturday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(childTicket, price);
        }


        //возраст на границах
        [Fact]
        public void BorderAgeTicket2()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 26;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(15);
            request.IsStudent = false;
            request.Day = DayOfWeek.Saturday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(basicTicket, price);
        }


        //максимально допустимый возраст
        [Fact]
        public void MaximumAllowedAgeTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 120;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(15);
            request.IsStudent = false;
            request.Day = DayOfWeek.Saturday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(oldPeopleTicket, price);
        }


        //минимально допустимый возраст
        [Fact]
        public void MinimumAllowedAgeTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 0;
            request.IsVip = false;
            request.SessionTime = TimeSpan.FromHours(15);
            request.IsStudent = false;
            request.Day = DayOfWeek.Saturday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(freeChildTicket, price);
        }

        //вип пенсионерский билет
        [Fact]
        public void VipOldestTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 68;
            request.IsVip = true;
            request.SessionTime = TimeSpan.FromHours(15);
            request.IsStudent = false;
            request.Day = DayOfWeek.Saturday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(vipOldestTicket, price);
        }

        //вип туденческий билет
        [Fact]
        public void VipStudentsTicket()
        {
            var calculator = new TicketPriceCalculator();

            var request = new TicketRequest();
            request.Age = 19;
            request.IsVip = true;
            request.SessionTime = TimeSpan.FromHours(15);
            request.IsStudent = true;
            request.Day = DayOfWeek.Saturday;

            var price = calculator.CalculatePrice(request);

            Assert.Equal(vipStudentstTicket, price);
        }
       
    }
}