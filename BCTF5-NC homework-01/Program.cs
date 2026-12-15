namespace BCTF5_NC_homework_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Basic Calculator");
            Console.WriteLine("2. Odd Or Even");
            Console.WriteLine("3. Am I Minor");
            Console.WriteLine("4. Max Number");
            Console.WriteLine("5. Student Score");
            Console.WriteLine("6. Discount System");
            Console.WriteLine("7. Simple Login");
            Console.WriteLine("8. Week Day");
            Console.WriteLine("9. Banking System");
            Console.WriteLine("10. Cinmea Ticket System");
            Console.Write("Choose number: ");
            byte number = Convert.ToByte(Console.ReadLine());
            Console.WriteLine();
            switch (number)
            {
                case 1:
                    Calculator();
                    break;
                case 2:
                    OddOrEven();
                    break;
                case 3:
                    AmIMinor();
                    break;
                case 4:
                    MaxNumber();
                    break;
                case 5:
                    StudentScore();
                    break;
                case 6:
                    DiscountSystem();
                    break;
                case 7:
                    SimpleLogin();
                    break;
                case 8:
                    WeekDay();
                    break;
                case 9:
                    BankingSystem();
                    break;
                case 10:
                    CinemaTicketSytem();
                    break;
                default:
                    Console.WriteLine("Invalid operation");
                    break;



            }
            /*
                        სავარჯიშო №1 — კალკულატორი

            შექმენით პროგრამა, რომელიც: 
            მიიღებს მომხმარებლისგან ორ რიცხვს. 
            შეკრებს ამ რიცხვებს.
            გამოაკლებს ერთმანეთს. 
            გაამრავლებს ერთმანეთს. 
            გაყოფს პირველ რიცხვს მეორეზე. 
            დაბეჭდეთ ყველა შედეგი ეკრანზე. 
            გამოიყენეთ: +, -, *, /.
            მაგალითი
            Enter first number: 10
            Enter second number: 5
            Addition: 15
            Subtraction: 5
            Multiplication: 50
            Division: 2
            */
            static void Calculator()
            {
                Console.WriteLine("------------------- Basic Calculator -------------------");
                Console.Write("Enter first number: ");
                long firstNumber = Convert.ToInt64(Console.ReadLine());
                Console.Write("Enter second number: ");
                long secondNumber = Convert.ToInt64(Console.ReadLine());

                Console.WriteLine("Addition: " + (firstNumber + secondNumber));
                Console.WriteLine("Subtraction: " + (firstNumber - secondNumber));
                Console.WriteLine("Multiplication: " + (firstNumber * secondNumber));
                Console.WriteLine("Division: " + (firstNumber / secondNumber));

            }

            /*
                                 სავარჯიშო №2 — ლუწი თუ კენტი? 
            შექმენით პროგრამა, რომელიც მომხმარებლისგან მიიღებს ერთ მთელ რიცხვს და შეამოწმებს, არის თუ არა ის ლუწი ან კენტი. 
            თუ რიცხვი ლუწია, დაბეჭდეთ Even. 
            თუ კენტია, დაcბეჭდეთ Odd. 
            გამოიყენეთ: %, if-else, ==
            მაგალითი 
            Enter number: 7 
            Result: Odd 
             */
            static void OddOrEven()
            {
                Console.WriteLine("------------------- Odd Or Even -------------------");
                Console.Write("Entern number: ");
                long number = Convert.ToInt64(Console.ReadLine());
                Console.Write("Result: ");
                if (number % 2 == 0)
                {
                    Console.WriteLine("Even");
                }
                else
                {
                    Console.WriteLine("Odd");
                }
            }

            /*
            სავარჯიშო №3 — სრულწლოვანების 
            შექმენით პროგრამა, რომელიც მომხმარებელს შეეკითხება ასაკს.
            თუ ასაკი 18 ან მეტია, დაბეჭდეთ You are an adult. 
            სხვა შემთხვევაში დაბეჭდეთ You are a minor. 
            გამოიყენეთ: if-else, >=. 
            მაგალითი 
            Enter your age: 16 
            You are a minor             
            */
            static void AmIMinor()
            {
                Console.WriteLine("------------------- Am I Minor -------------------");

                Console.Write("Entern your age: ");
                byte age = Convert.ToByte(Console.ReadLine());
                Console.Write("You are ");
                if (age >= 18)
                {
                    Console.WriteLine("an adult");
                }
                else
                {
                    Console.WriteLine("a minor");
                }
            }

            /*
            სავარჯიშო №4 — სამი რიცხვიდან უდიდესის პოვნა 
            მომხმარებელმა უნდა შეიყვანოს სამი რიცხვი. 
            პროგრამამ უნდა განსაზღვროს, რომელი რიცხვია ყველაზე დიდი და დაბეჭდოს მისი მნიშვნელობა. 
            გამოიყენეთ: if-else if-else, >. 
            მაგალითი 
            Enter first number: 15 
            Enter second number: 30 
            Enter third number: 20 
            Largest number: 30 
             */

            static void MaxNumber()
            {
                Console.WriteLine("------------------- Max Number -------------------");
                Console.Write("Enter first number: ");
                long firstNumber = Convert.ToInt64(Console.ReadLine());
                Console.Write("Enter second number: ");
                long secondNumber = Convert.ToInt64(Console.ReadLine());
                Console.Write("Enter third number: ");
                long thirdNumber = Convert.ToInt64(Console.ReadLine());
                Console.Write("Largest number: ");
                if (firstNumber >= secondNumber && firstNumber >= thirdNumber)
                {
                    Console.WriteLine(firstNumber);
                }
                else if (secondNumber >= firstNumber && secondNumber >= thirdNumber)
                {
                    Console.WriteLine(secondNumber);
                }
                else if (thirdNumber >= firstNumber && thirdNumber >= secondNumber)
                {
                    Console.WriteLine(thirdNumber);
                }


            }

            /*
            სავარჯიშო №5 — სტუდენტის შეფასება 
            შექმენით პროგრამა, რომელიც მიიღებს სტუდენტის ქულას 0-დან 100-მდე.
            განსაზღვრეთ შეფასება შემდეგი წესებით: 
            ქულა    შეფასება
            90-100  A
            80-89   B
            70-79   C
            50-69   D 
            0-49    F
            თუ მომხმარებელმა შეიყვანა 0-ზე ნაკლები ან 100-ზე მეტი რიცხვი, დაბეჭდეთ Invalid score
            გამოიყენეთ: if-else if-else, შედარების ოპერატორები.  
             */
            static void StudentScore()
            {
                Console.WriteLine("------------------- Student Score -------------------");
                Console.Write("Enter your score: ");
                byte score = Convert.ToByte(Console.ReadLine());
                Console.Write("You got : ");
                if (score >= 90 && score <= 100)
                {
                    Console.WriteLine("A");
                }
                else if (score >= 80 && score <= 89)
                {
                    Console.WriteLine("B");
                }
                else if (score >= 70 && score <= 79)
                {
                    Console.WriteLine("C");
                }
                else if (score >= 50 && score <= 69)
                {
                    Console.WriteLine("D");
                }
                else if (score >= 0 && score <= 49)
                {
                    Console.WriteLine("F");
                }
                else
                {
                    Console.WriteLine("Invalid score");
                }

            }

            /*
            სავარჯიშო №6 — ფასდაკლების სისტემა 
            წარმოიდგინეთ, რომ გაქვთ ონლაინ მაღაზია. 
            მომხმარებელმა უნდა შეიყვანოს: 
            პროდუქტის ფასი. 
            არის თუ არა VIP მომხმარებელი (true ან false). 
            ფასდაკლების წესები: 
            თუ მომხმარებელი VIP-ია, მიიღოს 20%-იანი ფასდაკლება.
            თუ VIP არ არის, მაგრამ პროდუქტის ფასი 100 ლარზე მეტია, მიიღოს 10%-იანი ფასდაკლება. 
            სხვა შემთხვევაში ფასდაკლება არ ეკუთვნის.
            დაბეჭდეთ საბოლოო გადასახდელი თანხა.
            გამოიყენეთ: if-else if-else, && ან შესაბამისი ლოგიკა, არითმეტიკული ოპერატორები. 
            მაგალითი 
            Product price: 200 
            Is VIP: false 
            Discount: 10% 
            Final price: 180 GEL 
             */
            static void DiscountSystem()
            {
                Console.WriteLine("------------------- Discount System -------------------");
                Console.Write("Product price: ");
                double price = Convert.ToDouble(Console.ReadLine());
                Console.Write("Is VIP : ");
                bool isVIP = Convert.ToBoolean(Console.ReadLine());
                Console.Write("Discount : ");
                float discount = 0;
                if (isVIP)
                {
                    discount = 0.2f;
                    Console.WriteLine("20%");
                }
                else if (price > 100)
                {
                    discount = 0.1f;
                    Console.WriteLine("10%");
                }
                Console.WriteLine("Final price: " + Math.Round(price - (price * discount)));

            }
            /*
            სავარჯიშო №7 — მარტივი ავტორიზაციის სისტემა 
            შექმენით მარტივი ავტორიზაციის პროგრამა. 
            წინასწარ განსაზღვრეთ: 
            Username: admin 
            Password: 12345 
            მომხმარებელმა უნდა შეიყვანოს სახელი და პაროლი
            თუ ორივე სწორია, დაბეჭდეთ Login successful. 
            თუ რომელიმე არასწორია, დაბეჭდეთ Invalid username or password. 
            გამოიყენეთ: if-else, &&, ==. 
            მაგალითი
            Username: admin 
            Password: 12345
            Login successful
             */
            static void SimpleLogin()
            {
                string username = "admin";
                string password = "12345";

                Console.WriteLine("------------------- Simple Login -------------------");
                Console.Write("Username: ");
                string enteredUsername = Console.ReadLine();
                Console.Write("Password: ");
                string eneteredPassword = Console.ReadLine();
                if (username.Equals(enteredUsername) && password.Equals(eneteredPassword))
                {
                    Console.WriteLine("Login successful");
                }
                else
                {
                    Console.WriteLine("Invalid username or password");
                }


            }

            static void WeekDay()
            {
                Console.WriteLine("------------------- Week Day -------------------");
                Console.Write("Enter week day: ");
                byte weekDayNumber = Convert.ToByte(Console.ReadLine());
                switch (weekDayNumber)
                {
                    case 1:
                        Console.WriteLine("Monday");
                        break;
                    case 2:
                        Console.WriteLine("Tuesday");
                        break;
                    case 3:
                        Console.WriteLine("Wednsday");
                        break;
                    case 4:
                        Console.WriteLine("Thursday ");
                        break;
                    case 5:
                        Console.WriteLine("Friday");
                        break;
                    case 6:
                        Console.WriteLine("Saturday");
                        break;
                    case 7:
                        Console.WriteLine("Sunday");
                        break;
                    default:
                        Console.WriteLine("Invalid day");
                        break;
                }

            }

            static void BankingSystem()
            {
                double balance = 1000;

                Console.WriteLine("------------------- Banking System -------------------");

                Console.WriteLine("1. Check balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");

                Console.Write("Choose operation: ");
                byte operation = Convert.ToByte(Console.ReadLine());

                switch (operation)
                {
                    case 1:
                        Console.WriteLine("Your Balance: " + balance);
                        break;
                    case 2:
                        Console.Write("Enter amout: ");
                        double depositAmount = Convert.ToDouble(Console.ReadLine());
                        balance += depositAmount;
                        Console.WriteLine("New balance: " + balance);
                        break;
                    case 3:
                        Console.Write("Enter amout: ");
                        double withdrawAmount = Convert.ToDouble(Console.ReadLine());
                        balance -= withdrawAmount;
                        Console.WriteLine("New balance: " + balance);
                        break;
                }


            }


            static void CinemaTicketSytem()
            {
                Console.WriteLine("------------------- Cinema Ticket System -------------------");


                Console.Write("Enter age: ");
                byte age = Convert.ToByte(Console.ReadLine());

                if (age <= 0)
                {
                    Console.WriteLine("Invalid age");
                    return;
                }

                Console.Write("Are you a student? ");
                bool isStudent = Convert.ToBoolean(Console.ReadLine());


                Console.Write("Ticket price: ");
                double price = Convert.ToDouble(Console.ReadLine());

                float discount = 0;
                Console.Write("Discount: ");

                if (age >= 0 && age <= 6)
                {
                    discount = 1f;
                    Console.WriteLine("100%");
                }
                else if (age >= 7 && age <= 17)
                {
                    discount = 0.5f;
                    Console.WriteLine("50%");
                }
                else if (age >= 18 && isStudent)
                {
                    discount = 0.2f;
                    Console.WriteLine("20%");
                }
                else
                {
                    Console.WriteLine("0%");
                }

                Console.WriteLine("Final price: " + Math.Round(price - (price * discount)));



            }





        }

    }
}
