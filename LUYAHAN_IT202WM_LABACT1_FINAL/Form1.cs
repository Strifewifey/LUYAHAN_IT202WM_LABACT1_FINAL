using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LUYAHAN_IT202WM_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        private ParkingTransaction currentTransaction;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string plate = txtPlateNumber.Text;
            string type = cmbVehicleType.SelectedItem.ToString();
            int hours = int.Parse(txtHoursParked.Text);
            string slot = txtAssignedSlot.Text;

            currentTransaction = new ParkingTransaction(plate, type, hours, slot);

            lblTransactionPlate.Text = currentTransaction.PlateNumber;
            lblTransactionInfo.Text = currentTransaction.VehicleType;
            lblTransactionDuration.Text = currentTransaction.HoursParked.ToString() + " hrs";
            lblTransactionSlot.Text = currentTransaction.SlotNumber;

            lblOvertimeFee.Text = currentTransaction.ComputeOvertimeFee().ToString("C");
            lblStandardFee.Text = currentTransaction.ComputeBaseFee().ToString("C");
            lblServiceCharge.Text = ParkingTransaction.ServiceCharge.ToString("C");

            lblTotal.Text = (currentTransaction.ComputeBaseFee() + currentTransaction.ComputeOvertimeFee() + ParkingTransaction.ServiceCharge).ToString("C");

            UpdateSlotColor(slot, Color.Red);
        }

        private void UpdateSlotColor(string slotName, Color newColor)
        {
            foreach (Control c in this.Controls)
            {
                if (c is GroupBox || c is Panel)
                {
                    foreach (Control innerControl in c.Controls)
                    {
                        if (innerControl is Button && innerControl.Text.ToUpper() == slotName.ToUpper())
                        {
                            innerControl.BackColor = newColor;
                            return;
                        }
                    }
                }
                else if (c is Button && c.Text.ToUpper() == slotName.ToUpper())
                {
                    c.BackColor = newColor;
                    return;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (currentTransaction == null)
            {
                MessageBox.Show("No transaction to generate a receipt for.");
                return;
            }

            if (lblChange.Text == "label" || string.IsNullOrEmpty(lblChange.Text))
            {
                MessageBox.Show("Please process the payment first!");
                return;
            }

            string receipt = "==================================\n";
            receipt += "      KINES'S PARKING SYSTEM      \n";
            receipt += "==================================\n";
            receipt += "Date: " + DateTime.Now.ToString("MM/dd/yyyy hh:mm tt") + "\n\n";

            receipt += $"Plate Number: {currentTransaction.PlateNumber}\n";
            receipt += $"Vehicle Type: {currentTransaction.VehicleType}\n";
            receipt += $"Slot Assigned: {currentTransaction.SlotNumber}\n";
            receipt += $"Hours Parked: {currentTransaction.HoursParked}\n\n";

            receipt += "----------------------------------\n";
            receipt += $"Base Fee: {currentTransaction.ComputeBaseFee().ToString("C")}\n";
            receipt += $"Overtime Fee: {currentTransaction.ComputeOvertimeFee().ToString("C")}\n";
            receipt += $"Service Charge: {ParkingTransaction.ServiceCharge.ToString("C")}\n";

            string discount = cmbDiscount.SelectedItem != null ? cmbDiscount.SelectedItem.ToString() : "None";
            receipt += $"Discount Applied: {discount}\n";
            receipt += "----------------------------------\n";

            receipt += $"TOTAL PAID: {currentTransaction.ComputeTotal(discount).ToString("C")}\n";
            receipt += $"CASH GIVEN: {txtPayAmount.Text}\n";
            receipt += $"CHANGE:     {lblChange.Text}\n";
            receipt += "==================================\n";
            receipt += "     Thank you for parking!       \n";

            rtbReceipt.Text = receipt;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (currentTransaction == null)
            {
                MessageBox.Show("Please register a vehicle first!");
                return;
            }

            string discount = "";
            if (cmbDiscount.SelectedItem != null)
            {
                discount = cmbDiscount.SelectedItem.ToString();
            }

            double finalTotal = currentTransaction.ComputeTotal(discount);

            double paymentAmount = 0;

            if (double.TryParse(txtPayAmount.Text, out paymentAmount))
            {
                if (paymentAmount >= finalTotal)
                {
                    double change = paymentAmount - finalTotal;

                    lblChange.Text = change.ToString("C");

                    MessageBox.Show("Payment Successful!");
                }
                else
                {
                    MessageBox.Show("Insufficient payment amount! Total is: " + finalTotal.ToString("C"));
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid number for the payment.");
            }
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            if (currentTransaction != null)
            {
                UpdateSlotColor(currentTransaction.SlotNumber, Color.Lime);
            }
            txtPlateNumber.Clear();
            txtHoursParked.Clear();
            txtAssignedSlot.Clear();
            txtPayAmount.Clear();
            cmbVehicleType.SelectedIndex = -1;
            cmbDiscount.SelectedIndex = -1;

            lblTransactionPlate.Text = "label17";
            lblTransactionInfo.Text = "label18";
            lblTransactionDuration.Text = "label19";
            lblTransactionSlot.Text = "label20";
            lblOvertimeFee.Text = "label21";
            lblStandardFee.Text = "label22";
            lblServiceCharge.Text = "label23";
            lblTotal.Text = "label24";
            lblChange.Text = "";

            rtbReceipt.Clear();
            currentTransaction = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string slotToFree = txtAssignedSlot.Text;

            if (!string.IsNullOrEmpty(slotToFree))
            {
                UpdateSlotColor(slotToFree, Color.Lime);
                MessageBox.Show($"Slot {slotToFree} is now Available.");
            }
            else
            {
                MessageBox.Show("Please enter a slot number to update.");
            }
        }
    }

}
