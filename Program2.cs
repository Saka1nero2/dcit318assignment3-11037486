using System;
using System.Collections.Generic;
using System.Linq;

// Generic Repository
public class Repository<T>
{
  private List<T> items = new List<T>();

  public void Add(T item)
  {
    items.Add(item);
  }

  public List<T> GetAll()
  {
    return items;
  }

  public T? GetById(Func<T, bool> predicate)
  {
    return items.FirstOrDefault(predicate);
  }

  public bool Remove(Func<T, bool> predicate)
  {
    var item = items.FirstOrDefault(predicate);
    if (item != null)
    {
      items.Remove(item);
      return true;
    }
    return false;
  }
}

// Patient Class
public class Patient
{
  public int Id;
  public string Name;
  public int Age;
  public string Gender;

  public Patient(int id, string name, int age, string gender)
  {
    Id = id;
    Name = name;
    Age = age;
    Gender = gender;
  }

  public override string ToString()
  {
    return $"{Id}: {Name}, Age {Age}, Gender {Gender}";
  }
}

// Prescription Class
public class Prescription
{
  public int Id;
  public int PatientId;
  public string MedicationName;
  public DateTime DateIssued;

  public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
  {
    Id = id;
    PatientId = patientId;
    MedicationName = medicationName;
    DateIssued = dateIssued;
  }

  public override string ToString()
  {
    return $"{Id}: {MedicationName}, Issued {DateIssued:d}";
  }
}

// HealthSystemApp
public class HealthSystemApp
{
  private Repository<Patient> _patientRepo = new Repository<Patient>();
  private Repository<Prescription> _prescriptionRepo = new Repository<Prescription>();
  private Dictionary<int, List<Prescription>> _prescriptionMap = new Dictionary<int, List<Prescription>>();

  public void SeedData()
  {
    // Add patients
    _patientRepo.Add(new Patient(1, "John Doe", 30, "Male"));
    _patientRepo.Add(new Patient(2, "Jane Smith", 28, "Female"));
    _patientRepo.Add(new Patient(3, "Mike Johnson", 45, "Male"));

    // Add prescriptions
    _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin", DateTime.Now.AddDays(-10)));
    _prescriptionRepo.Add(new Prescription(2, 1, "Ibuprofen", DateTime.Now.AddDays(-5)));
    _prescriptionRepo.Add(new Prescription(3, 2, "Paracetamol", DateTime.Now.AddDays(-7)));
    _prescriptionRepo.Add(new Prescription(4, 3, "Cough Syrup", DateTime.Now.AddDays(-2)));
    _prescriptionRepo.Add(new Prescription(5, 2, "Vitamin C", DateTime.Now.AddDays(-1)));
  }

  public void BuildPrescriptionMap()
  {
    _prescriptionMap.Clear();
    foreach (var prescription in _prescriptionRepo.GetAll())
    {
      if (!_prescriptionMap.ContainsKey(prescription.PatientId))
      {
        _prescriptionMap[prescription.PatientId] = new List<Prescription>();
      }
      _prescriptionMap[prescription.PatientId].Add(prescription);
    }
  }

  public void PrintAllPatients()
  {
    Console.WriteLine("All Patients:");
    foreach (var patient in _patientRepo.GetAll())
    {
      Console.WriteLine(patient);
    }
  }

  public List<Prescription> GetPrescriptionsByPatientId(int patientId)
  {
    if (_prescriptionMap.ContainsKey(patientId))
      return _prescriptionMap[patientId];
    return new List<Prescription>();
  }

  public void PrintPrescriptionsForPatient(int id)
  {
    var prescriptions = GetPrescriptionsByPatientId(id);
    if (prescriptions.Count == 0)
    {
      Console.WriteLine("No prescriptions found for this patient.");
      return;
    }

    Console.WriteLine($"Prescriptions for patient ID {id}:");
    foreach (var p in prescriptions)
    {
      Console.WriteLine(p);
    }
  }
}

// Program
public class Program2
{
  public static void Main(string[] args)
  {
    HealthSystemApp app = new HealthSystemApp();
    app.SeedData();
    app.BuildPrescriptionMap();

    app.PrintAllPatients();

    Console.WriteLine("\nEnter Patient ID to view prescriptions: ");
    int patientId = int.Parse(Console.ReadLine() ?? "0");

    app.PrintPrescriptionsForPatient(patientId);
  }
}
