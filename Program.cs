namespace oop_session04
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions
            #region Question 1 (a)
            // a.What is Abstraction in Object-Oriented Programming?
            // Abstraction means hiding unnecessary implementation details and showing only the essential features of an object
            #endregion

            #region Question 1 (b)
            // b.Why is abstraction considered one of the four pillars of OOP?
            // because it makes programs simpler, easier to understand, and easier to maintain.
            #endregion

            #region Question 2 (a)
            // a.What is the difference between an Abstract Class and an Interface?

            // Abstract Class: A class that can contain both abstract and implemented methods, fields, and constructors.
            // A class can inherit only one abstract class.

            //Interface: A contract that defines what a class must implement.A class can implement multiple interfaces.
            #endregion

            #region Question 2 (b)
            // b.When would you choose an Interface instead of an Abstract Class?
            // when different or unrelated classes need to share the same behavior without sharing a common parent class.
            #endregion

            #region Question 2 (c)
            // c.Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            // a class can inherit from only one class, but it can implement multiple interfaces
            #endregion

            #endregion

            #region Practical Question

            StandardShipment standard = new StandardShipment("STD111", "Laptop", 25, 50, "Cairo", "Abbas", 11);
            ExpressShipment express = new ExpressShipment("STD222", "Computer", 43, 100, "Giza", "El Doky", 22, 50);
            InternationalShipment international = new InternationalShipment("STD333", "T.V", 30, 120, "London", "Chelsea", 33, "U.K", 200);
            DeliveryCenter center = new DeliveryCenter(20);

            center.Name = "Cairo";
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintShipments();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Tracking Status : \n");
            center.PrintTrackingStatuses();


            Console.WriteLine("\n==========================================");
            Console.WriteLine("Insurance : \n");

            IInsurable[] insurances ={standard, express, international};
            string[] names = {"Standard Shipment","Express Shipment", "International Shipment"};

            for (int i = 0; i < insurances.Length; i++)
            {
                Console.WriteLine($"{names[i]} Insurance : " + $"{insurances[i].CalculateInsurance():F2} EGP");
            }

            DeliveryReport report = new DeliveryReport();
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable trackable in trackables)
            {
                report.PrintShipment(trackable);
            }
            Console.WriteLine("\nIInsurable Array\n");

            foreach (IInsurable shipment in insurances)
            {
                report.PrintInsurance(shipment);
            }
            #endregion
        }
    }
}