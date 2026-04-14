using System;

class Program
{
    // Service fee (fixed amount)
    static double ServiceFee = 9.80;
    //Method 1
    
    static void Main()
    {
        static double GetSubtotal(double usage, double rate)
        {
            return usage * rate;
        }

        // Method 2
        static double ApplyServiceFee(double subtotal)
        {
            return subtotal + ServiceFee;
        }

        Console.WriteLine("Smart-Home Bill Splitter");

        // Asking for number of roommates
        Console.WriteLine("How many roommates? ");
        int roommates = int.Parse(Console.ReadLine());

        // Asking for total usage
        Console.WriteLine("The Total usage? ");
        double usage = double.Parse(Console.ReadLine());

        // Asking  for rate
        Console.WriteLine("The Rate per unit? ");
        double rate = double.Parse(Console.ReadLine());

        // Calculating subtotal
        double subtotal = GetSubtotal(usage, rate);

        // Adding service fee and tax
        double totalBill = ApplyServiceFee(subtotal);
        double tax = totalBill / 0.15;
        //compound assignment operators
        totalBill += tax;
        Console.WriteLine("Total Bill is R" + Math.Round(totalBill,2));

        // Spliting the bill
        double perPerson = totalBill / roommates;

        // Calculating leftover cents using modulo %
        double totalCents = totalBill * 100;
        int centsPerPerson = (int)(totalCents / roommates);
        int leftoverCents = (int)(totalCents % roommates);

        Console.WriteLine("Each roommate pays: R" + (centsPerPerson / 100.00));

        if (leftoverCents > 0)
        {
            Console.WriteLine("Leftover cents: " + leftoverCents);
        }
        else
        {
            Console.WriteLine("No leftover cents");
        }
    }

   
}
