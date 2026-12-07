namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            // a) What happens when a DeliveryAddress variable is
            // copied into another variable and the copy is modified?

            /*
             ( struct is a value type )
             we put a copy of the values (City & Street) in the other variable ,
             changing the variable in the copy doesn't affect the values of the original .
             they are not related to each others .
             */

            // ===================================
            // b)  What happens when a Customer variable is copied into another variable
            // and one variable modifies the object

            /*
             * ( Class is a Reference type )
             we put the reference of the original object into the copy , 
             so if we changed the copy we are changing the original ,
             they are related to each others .
             */

            #endregion

            #region Q02
            //  a) Identify at least three problems with this design from an encapsulation perspective. 

            /*
             making the fields public makes 3 problems :

             1) there is no validation on the Fields .
             2) if I wanted to change the name of any of these fields that will make a compiler error with any developer who use mu struct.
             3) any one can get or set the feilds
             */

            // ===================================
            // b) How can private fields and public properties improve this design? 

            /*
             we can make a validation to each of theses feilds , we can separate between get and set , 
                we can change the naming of them because the other developer use the function (get & set) not the feilds itselfs .
             */
            #endregion

            #region Q03

            //DeliveryAddress DA01 = new DeliveryAddress("Cairo", "Salah Salem", 10);
            //DeliveryAddress DA02 = new DeliveryAddress("Geza", "petrol", 7);

            //DA01 = DA02;
            //DA01.City = "Sharm";
            //DA01.Street = "Sharm Street";
            //DA01.BuildingNumber = 2;

            //Console.WriteLine(DA01.GetFullAddress());
            //Console.WriteLine("================================");
            //Console.WriteLine(DA02.GetFullAddress());



            #endregion


            DeliveryCenter DC01 = new DeliveryCenter(10);
            #region Q => A,B,C,D
            for (int i = 0; i < 3; ++i)
            {
                Console.WriteLine($"Enter Shipmant {i + 1}");
                if (DC01.AddShipment(InputHandler.GetShipmentFromUser()))
                    Console.WriteLine("Shipment Add Successfully .");
                else
                    Console.WriteLine("No Memory");
                Console.WriteLine("========================");

            }

            for (int i = 0; i < 3; ++i)
            {
                DC01[i].PrintShipment();
                Console.WriteLine("========================");
            }
            #endregion



            #region Q => E,F,G
            while (true)
            {
                Console.WriteLine("Enter Tracking code to search");
                   string TrackingCode = Console.ReadLine()!;
                if (!string.IsNullOrWhiteSpace(TrackingCode))
                {
                    Shipment found = DC01[TrackingCode];
                    if (found.TrackingCode == default)
                        Console.WriteLine("Shipment not found.");
                    else
                        found.PrintShipment();
                    break;
                }
                else
                    Console.WriteLine("Invalid Value , please try again");
            }

            #endregion
            // h => solved in Q3


        }






    }

    
}
