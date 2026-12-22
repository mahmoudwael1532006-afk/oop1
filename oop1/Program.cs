#region Q01
/*
a) DeliveryAddress is a struct (value type),
so assigning it to another variable copies all its data.
Modifying the copy does not affect the original.

b) Customer is a class (reference type),
so assigning it to another variable copies only the reference.
Both variables point to the same object,
so a change made through one is visible through the other.
*/
#endregion

#region Q02
/*
a) Problems with the Shipment struct:
1. All fields are public, so any code can change them directly.
2. There is no validation: Weight or DeliveryFee can be zero or negative.
3. Description can be null, empty or whitespace.
4. DeliveryFee cannot be made read-only from outside.
5. Outside code depends directly on the fields,
   so changing the internal design later can break it.

b) Private fields hide the data, and public properties control access to it.
Setters can reject invalid values and keep the previous valid one,
and a private set can restrict who changes a value.
The internal implementation can then change without affecting outside code.
*/
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assoop1
{
    internal class Program
    {
        static string ReadText(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Value cannot be empty.");
            }
        }

        static double ReadDouble(string label)
        {
            double value;
            while (!double.TryParse(ReadText(label), out value) || value <= 0)
                Console.WriteLine("Enter a number greater than 0.");

            return value;
        }

        static decimal ReadDecimal(string label)
        {
            decimal value;
            while (!decimal.TryParse(ReadText(label), out value) || value <= 0)
                Console.WriteLine("Enter a number greater than 0.");

            return value;
        }

        static int ReadInt(string label)
        {
            int value;
            while (!int.TryParse(ReadText(label), out value) || value <= 0)
                Console.WriteLine("Enter a whole number greater than 0.");

            return value;
        }

        #region Part02 Q06 - Main
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                string code = ReadText("Tracking Code");
                string description = ReadText("Description");
                double weight = ReadDouble("Weight");
                decimal fee = ReadDecimal("Delivery Fee");
                string city = ReadText("City");
                string street = ReadText("Street");
                int building = ReadInt("Building Number");

                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code, description, weight, fee, address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full.\n");
            }

            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            string searchCode = ReadText("Enter a tracking code to search");
            Shipment found = center[searchCode];

            if (found.TrackingCode != null)
            {
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\n--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;

            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
        }
        #endregion
    }
}

