namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
            // TODO 1: declare one variable per detail.
            //         Text uses string, a whole number uses int.
            //         The first one is done for you.
            string name = "Sachin Gurung";

            // TODO 2: declare a variable for the address, contact number,
            //         email, college, course, and year of study.
            string address = "Pokhara";
            string contactNumber = "+977 9806571004";
            string email = "sachin.gurung.s25@icp.edu.np";
            string college = "ICP";
            string course = "IT";
            int yearOfStudy = 3;

            // TODO 3: print a heading line, then one labelled line per detail.
            //         The first two are done for you as a model.
            Console.WriteLine("========== Personal Details ==========");
            Console.WriteLine($"Name          : {name}");
            // TODO 4: print a line for every remaining detail.
            Console.WriteLine($"Address       : {address}");
            Console.WriteLine($"Contact Number: {contactNumber}");
            Console.WriteLine($"Email         : {email}");
            Console.WriteLine($"college       : {college}");
            Console.WriteLine($"Course        : {course}");
            Console.WriteLine($"Year of Study : {yearOfStudy}");

            MotivationalQuote quote = new MotivationalQuote("There is nothing noble in being superior to your fellow man; true nobility is being superior to your former self.");
            quote.PrintQuote();
        }
    }
}
