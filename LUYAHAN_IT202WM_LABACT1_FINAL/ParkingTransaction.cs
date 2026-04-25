using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LUYAHAN_IT202WM_LABACT1_FINAL
{
    internal class ParkingTransaction
    {
        // Properties
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public int HoursParked { get; set; }
        public string SlotNumber { get; set; }

        public const double ServiceCharge = 20.0;

        // Constructor to initialize the parking data
        public ParkingTransaction(string plateNumber, string vehicleType, int hoursParked, string slotNumber)
        {
            PlateNumber = plateNumber;
            VehicleType = vehicleType;
            HoursParked = hoursParked;
            SlotNumber = slotNumber;
        }

        // Function to compute the base parking fee
        public double ComputeBaseFee()
        {
            double rate = 0;
            if (VehicleType == "Car") rate = 50;
            else if (VehicleType == "Motorcycle") rate = 30;
            else if (VehicleType == "Van") rate = 70;

            return rate * HoursParked;
        }

        public double ComputeOvertimeFee()
        {
            // If parked for more than 8 hours, charge an extra 20 pesos per succeeding hour
            if (HoursParked > 8)
            {
                int overtimeHours = HoursParked - 8;
                return overtimeHours * 20.0;
            }
            return 0;
        }

        // Function to compute the final total with discounts
        public double ComputeTotal(string discountType)
        {
            double subTotal = ComputeBaseFee() + ComputeOvertimeFee() + ServiceCharge;
            double discount = 0;

            if (discountType == "Senior Citizen" || discountType == "Employee")
            {
                discount = subTotal * 0.20;
            }

            return subTotal - discount;
        }
    }
}