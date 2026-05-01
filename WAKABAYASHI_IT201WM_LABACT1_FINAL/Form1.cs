using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WAKABAYASHI_IT201WM_LABACT1_FINAL
{
    public partial class smartParking : Form
    {
        private Dictionary<string, Vehicle> parkedVehicles = new Dictionary<string, Vehicle>();

        public smartParking()
        {
            InitializeComponent();
            AttachSlotEvents();

            cmbDiscount.SelectedIndexChanged += RefreshRealTimeTotal;
            cmbVehicleType.SelectedIndexChanged += RefreshRealTimeTotal;
            txtHoursParked.TextChanged += RefreshRealTimeTotal;
        }

        public class Vehicle
        {
            public string PlateNumber { get; set; }
            public string Type { get; set; }
            public int Hours { get; set; }
            public string Slot { get; set; }
            public string DiscountType { get; set; }

            public Vehicle(string plate, string type, int hours, string slot, string discount)
            {
                PlateNumber = plate;
                Type = type;
                Hours = hours;
                Slot = slot;
                DiscountType = discount;
            }

            public double CalculateBaseFee()
            {
                double rate = (Type == "Car") ? 50 : (Type == "Motorcycle") ? 30 : (Type == "Van") ? 70 : 0;
                return rate * Hours;
            }

            public double CalculateOvertimeFee() => (Hours > 8) ? (Hours - 8) * 15 : 0;

            public double CalculateTotal(double serviceCharge)
            {
                double subtotal = CalculateBaseFee() + CalculateOvertimeFee() + serviceCharge;
                string disc = DiscountType?.Trim();

                if (disc == "Senior Citizen") return subtotal * 0.80;
                if (disc == "Employee") return subtotal * 0.70;      

                return subtotal;
            }
        }

        private void RefreshRealTimeTotal(object sender, EventArgs e)
        {
            if (int.TryParse(txtHoursParked.Text, out int hours))
            {
                double serviceCharge = 20;
                Vehicle temp = new Vehicle(txtPlateNum.Text, cmbVehicleType.Text, hours, txtAssignedSlot.Text, cmbDiscount.Text);

                lblStandardFee.Text = "P" + temp.CalculateBaseFee();
                lblOvertimeFee.Text = "P" + temp.CalculateOvertimeFee();
                lblServiceCharge.Text = "P" + serviceCharge;
                lblTotal.Text = "P" + temp.CalculateTotal(serviceCharge).ToString("N2");

                string slot = txtAssignedSlot.Text.ToUpper().Trim();
                if (parkedVehicles.ContainsKey(slot)) parkedVehicles[slot] = temp;
            }
        }

        private void AttachSlotEvents()
        {
            foreach (Control container in this.Controls)
            {
                foreach (Control sub in container.Controls)
                {
                    if (sub is Button && sub.Name.Length <= 3 && !sub.Name.StartsWith("btn"))
                    {
                        sub.Click += SlotButton_Click;
                    }
                }
            }
        }

        private void SlotButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtAssignedSlot.Text = btn.Name;

            if (parkedVehicles.ContainsKey(btn.Name))
            {
                Vehicle v = parkedVehicles[btn.Name];
                txtPlateNum.Text = v.PlateNumber;
                cmbVehicleType.Text = v.Type;
                txtHoursParked.Text = v.Hours.ToString();
                cmbDiscount.Text = v.DiscountType;
                DisplayTransaction(v);
            }
            else
            {
                ClearTransactionDisplay();
                txtPlateNum.Clear();
                txtHoursParked.Clear();
            }
        }

        private void DisplayTransaction(Vehicle v)
        {
            double serviceCharge = 20;
            lblPlateNum.Text = v.PlateNumber;
            lblVehicleInfo.Text = v.Type;
            lblDuration.Text = v.Hours + " hrs";
            lblStandardFee.Text = "P" + v.CalculateBaseFee();
            lblOvertimeFee.Text = "P" + v.CalculateOvertimeFee();
            lblServiceCharge.Text = "P" + serviceCharge;
            lblTotal.Text = "P" + v.CalculateTotal(serviceCharge).ToString("N2");
        }

        private void ClearTransactionDisplay()
        {
            lblPlateNum.Text = "---";
            lblVehicleInfo.Text = "---";
            lblDuration.Text = "---";
            lblStandardFee.Text = "P0";
            lblOvertimeFee.Text = "P0";
            lblServiceCharge.Text = "P0";
            lblTotal.Text = "P0.00";
            lblChange.Text = "0";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string slot = txtAssignedSlot.Text.ToUpper().Trim();
                Vehicle v = new Vehicle(txtPlateNum.Text, cmbVehicleType.Text, int.Parse(txtHoursParked.Text), slot, cmbDiscount.Text);

                if (parkedVehicles.ContainsKey(slot)) parkedVehicles[slot] = v;
                else parkedVehicles.Add(slot, v);

                UpdateSlotStatus(slot, true, v.PlateNumber);
                DisplayTransaction(v);
                MessageBox.Show("Vehicle Registered!");
            }
            catch { MessageBox.Show("Please fill all fields correctly."); }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            string slot = txtAssignedSlot.Text.ToUpper().Trim();
            if (string.IsNullOrWhiteSpace(slot)) return;
            bool isOccupied = !string.IsNullOrWhiteSpace(txtPlateNum.Text);
            UpdateSlotStatus(slot, isOccupied, txtPlateNum.Text);
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            try
            {
                string cleanTotal = lblTotal.Text.Replace("P", "").Trim();
                double totalAmount = double.Parse(cleanTotal);
                double payAmount = double.Parse(txtPayAmount.Text);

                if (payAmount >= totalAmount)
                {
                    double change = payAmount - totalAmount;
                    lblChange.Text = "P" + change.ToString("N2");
                    MessageBox.Show("Payment Successful!");
                }
                else MessageBox.Show("Insufficient funds.");
            }
            catch { MessageBox.Show("Enter valid payment."); }
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            txtReceipt.Text = $"--- RECEIPT ---\r\nPlate: {lblPlateNum.Text}\r\nSlot: {txtAssignedSlot.Text}\r\nTotal: {lblTotal.Text}\r\nThank you!";
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            string slot = txtAssignedSlot.Text.ToUpper().Trim();
            if (parkedVehicles.ContainsKey(slot))
            {
                parkedVehicles.Remove(slot);
                UpdateSlotStatus(slot, false);
            }

            txtPlateNum.Clear();
            txtHoursParked.Clear();
            txtAssignedSlot.Clear();
            txtPayAmount.Clear();
            txtReceipt.Clear();
            cmbVehicleType.SelectedIndex = -1;
            cmbDiscount.SelectedIndex = -1;
            ClearTransactionDisplay();

            this.ActiveControl = null;
            txtPlateNum.Focus();
        }

        private void UpdateSlotStatus(string slotName, bool occupied, string plate = "")
        {
            Control[] foundButtons = this.Controls.Find(slotName, true);
            if (foundButtons.Length > 0 && foundButtons[0] is Button btn)
            {
                btn.UseVisualStyleBackColor = false;
                btn.BackColor = occupied ? Color.Red : Color.Lime;
                btn.ForeColor = occupied ? Color.White : Color.Black;
                btn.Text = occupied ? plate : slotName;
            }
        }
    }
}