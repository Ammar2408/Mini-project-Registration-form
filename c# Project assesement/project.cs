using System;


public delegate double BillingStrategy(double amount);


public class PatientEventArgs : EventArgs
{
    public string PatientName { get; set; }
    public double BillAmount { get; set; }
}


public abstract class Patient
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double TreatmentCost { get; set; }

    public BillingStrategy BillingDelegate;

    public event EventHandler<PatientEventArgs> BillGenerated;

    protected Patient(string name, int age, double cost)
    {
        Name = name;
        Age = age;
        TreatmentCost = cost;
    }

    public virtual double CalculateBill()
    {
        if (BillingDelegate != null)
            return BillingDelegate(TreatmentCost);

        return TreatmentCost;
    }

    protected void OnBillGenerated(double finalAmount)
    {
        BillGenerated?.Invoke(this, new PatientEventArgs
        {
            PatientName = Name,
            BillAmount = finalAmount
        });
    }

    public void GenerateBill()
    {
        double finalBill = CalculateBill();
        Console.WriteLine($"\nFinal Bill for {Name}: ₹{finalBill}");
        OnBillGenerated(finalBill);
    }
}


public class GeneralPatient : Patient
{
    public GeneralPatient(string name, int age, double cost)
        : base(name, age, cost) { }
}

public class EmergencyPatient : Patient
{
    public EmergencyPatient(string name, int age, double cost)
        : base(name, age, cost) { }
}

public class InsurancePatient : Patient
{
    public InsurancePatient(string name, int age, double cost)
        : base(name, age, cost) { }
}


public class BillingDepartment
{
    public void OnBillGenerated(object sender, PatientEventArgs e)
    {
        Console.WriteLine($"[Billing Dept] Bill generated for {e.PatientName}");
    }
}

public class PharmacyDepartment
{
    public void OnBillGenerated(object sender, PatientEventArgs e)
    {
        Console.WriteLine($"[Pharmacy Dept] Medicines issued for {e.PatientName}");
    }
}

public class AdminDepartment
{
    public void OnBillGenerated(object sender, PatientEventArgs e)
    {
        Console.WriteLine($"[Admin Dept] Patient record updated for {e.PatientName}");
    }
}


class Program
{
    static void Main()
    {
        Console.WriteLine("🏥 Patient Management System\n");

        Console.Write("Enter Patient Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Enter Treatment Cost: ");
        double cost = double.Parse(Console.ReadLine());

        Console.WriteLine("\nSelect Patient Type:");
        Console.WriteLine("1. General Patient");
        Console.WriteLine("2. Emergency Patient");
        Console.WriteLine("3. Insurance Patient");

        int choice = int.Parse(Console.ReadLine());
        Patient patient;

        switch (choice)
        {
            case 2:
                patient = new EmergencyPatient(name, age, cost);
                patient.BillingDelegate = amt => amt + (amt * 0.20); 
                break;

            case 3:
                patient = new InsurancePatient(name, age, cost);
                patient.BillingDelegate = amt => amt - (amt * 0.30); 
                break;

            default:
                patient = new GeneralPatient(name, age, cost);
                patient.BillingDelegate = amt => amt; 
                break;
        }

        
        BillingDepartment billing = new BillingDepartment();
        PharmacyDepartment pharmacy = new PharmacyDepartment();
        AdminDepartment admin = new AdminDepartment();

        
        patient.BillGenerated += billing.OnBillGenerated;
        patient.BillGenerated += pharmacy.OnBillGenerated;
        patient.BillGenerated += admin.OnBillGenerated;

        
        patient.GenerateBill();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}