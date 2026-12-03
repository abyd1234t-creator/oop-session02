namespace task_2_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region point 1
            // class:
            // -Reference type
            // -Can inherit from another class and be inherited
            // -Parameterless constructor You can define your own
            // - use in Complex objects with behavior 
            //struct:
            //-Value type
            //-Cannot inherit from a class or be inherited 
            //-Parameterless constructor Always has an implicit default one
            //-use in Small, simple data
            //B-
            // Maintainability-Flexibility-Performance with large objects-Inheritance
            #endregion
            #region point 2
            //a-parent class is Shipment
            //b-child class is ExpressShipment
            //c-trackincode
            //d-Maintainability-Flexibility
            #endregion
            string centername;

            do
            {
                Console.WriteLine("enter the center name");
                centername = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(centername));
            DeliveryCenter center = new DeliveryCenter(centername);
            for (int i = 0; i < 3; i++)
            {
                bool isparsed;
                string type;
                do
                {
                    Console.WriteLine($"======== Shipment {i + 1}============= ");
                    Console.WriteLine("=========Enter Type Of Shipment(STANDERD-EXPRESS-INTERNATIONAL)======== ");
                    type = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(type));
                
                string trackingcode;
                do
                {
                    Console.WriteLine("Enter Tracking Code");
                    trackingcode = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(trackingcode));
                string descerption;
                do
                {
                    Console.WriteLine("Enter Descerption ");
                    descerption = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(descerption));
                decimal weight;
                do
                {
                    Console.WriteLine("Enter Weight");
                    isparsed = decimal.TryParse(Console.ReadLine(), out weight);
                } while (isparsed == false || weight < 0);
                double deliveryfee;
                do
                {
                    Console.WriteLine("Enter DeliveryFee");
                    isparsed = double.TryParse(Console.ReadLine(), out deliveryfee);
                } while (isparsed == false || deliveryfee < 0);


                string city;
                do
                {
                    Console.WriteLine("Enter the City");
                    city = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(city));
                string street;
                do
                {
                    Console.WriteLine("Enter the Street");
                    street = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(street));
                int bulidingnumber;
                do
                {
                    Console.WriteLine("Enter Bulidingnumber ");
                    isparsed = int.TryParse(Console.ReadLine(), out bulidingnumber);
                } while (isparsed == false || bulidingnumber < 0);
                Shipment shipment;
                if (type == "STANDERD")
                {
                    shipment = new StandardShipment(trackingcode, descerption, weight, deliveryfee, new DeliveryAddress(city, street, bulidingnumber));

                }
                else if (type == "EXPRESS")
                {
                    decimal extrafee;
                    do
                    {
                        Console.WriteLine("Enter ExtraFee");
                        isparsed = decimal.TryParse(Console.ReadLine(), out extrafee);
                    } while (isparsed == false || extrafee < 0);
                    shipment = new ExpressShipment(trackingcode, descerption, weight, deliveryfee, extrafee, new DeliveryAddress(city, street, bulidingnumber));

                }
                else
                {
                    string destntioncountry;
                    do
                    {
                        Console.WriteLine("Enter the Destntioncountry");
                        destntioncountry = Console.ReadLine();
                    } while (string.IsNullOrWhiteSpace(destntioncountry));
                    decimal customfee;
                    do
                    {
                        Console.WriteLine("Enter CustomFee");
                        isparsed = decimal.TryParse(Console.ReadLine(), out customfee);
                    } while (isparsed == false || customfee < 0);
                    shipment = new InternationalShipment(destntioncountry, customfee, trackingcode, descerption, weight, deliveryfee, new DeliveryAddress(city, street, bulidingnumber));
                    Console.WriteLine($"======shipment {i + 1} is ========");
                    center.AddShipment(shipment);
                }
                
                center.AddShipment(shipment);
            }
                center.PrintAllShipments();
            string searchCode;
            do
            {
                Console.Write("Enter tracking code to search: ");
                searchCode = Console.ReadLine();

            } while (string.IsNullOrWhiteSpace(searchCode));

            Shipment found = center[searchCode];
            if (found != null)
            {
                Console.WriteLine("Shipment found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            string removeCode;
            do
            {
                Console.Write("Enter tracking code to remove: ");
                removeCode = Console.ReadLine();

            } while (string.IsNullOrWhiteSpace(removeCode));

            bool removed = center.RemoveShipment(removeCode.Trim());
            Console.WriteLine(removed ? "Shipment removed." : "Shipment not found, nothing removed.");

            Console.WriteLine("===== remainingShipments =====");
            center.PrintAllShipments();

        }
        }
    }

