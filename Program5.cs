using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

// Marker interface for logging entities
public interface IInventoryEntity
{
  int Id { get; }
}

// Immutable inventory record implementing the marker interface
public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

// Generic inventory logger for any T that implements IInventoryEntity
public class InventoryLogger<T> where T : IInventoryEntity
{
  private List<T> _log = new List<T>();
  private readonly string _filePath;

  public InventoryLogger(string filePath)
  {
    _filePath = filePath;
  }

  // Add item to the in-memory log
  public void Add(T item)
  {
    _log.Add(item);
  }

  // Return a copy of stored items
  public List<T> GetAll()
  {
    return new List<T>(_log);
  }

  // Save the log to file (JSON). Handles exceptions gracefully.
  public void SaveToFile()
  {
    try
    {
      var options = new JsonSerializerOptions
      {
        WriteIndented = true,
        // Preserve references not required here; left default
      };

      var json = JsonSerializer.Serialize(_log, options);

      // Use using to ensure file handle closed
      using (var writer = new StreamWriter(_filePath, false))
      {
        writer.Write(json);
      }

      Console.WriteLine($"Saved {_log.Count} item(s) to '{_filePath}'.");
    }
    catch (UnauthorizedAccessException ex)
    {
      Console.WriteLine($"File access error when saving: {ex.Message}");
    }
    catch (IOException ex)
    {
      Console.WriteLine($"I/O error when saving: {ex.Message}");
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Unexpected error when saving: {ex.Message}");
    }
  }

  // Load log from file into _log (replacing in-memory list)
  public void LoadFromFile()
  {
    try
    {
      if (!File.Exists(_filePath))
      {
        Console.WriteLine($"File '{_filePath}' not found. Starting with an empty log.");
        _log = new List<T>();
        return;
      }

      string json;
      using (var reader = new StreamReader(_filePath))
      {
        json = reader.ReadToEnd();
      }

      if (string.IsNullOrWhiteSpace(json))
      {
        _log = new List<T>();
        Console.WriteLine("File was empty — loaded 0 items.");
        return;
      }

      var options = new JsonSerializerOptions
      {
        PropertyNameCaseInsensitive = true
      };

      var items = JsonSerializer.Deserialize<List<T>>(json, options);
      _log = items ?? new List<T>();

      Console.WriteLine($"Loaded {_log.Count} item(s) from '{_filePath}'.");
    }
    catch (JsonException ex)
    {
      Console.WriteLine($"Data format error when loading: {ex.Message}");
      _log = new List<T>(); // reset to safe state
    }
    catch (UnauthorizedAccessException ex)
    {
      Console.WriteLine($"File access error when loading: {ex.Message}");
      _log = new List<T>();
    }
    catch (IOException ex)
    {
      Console.WriteLine($"I/O error when loading: {ex.Message}");
      _log = new List<T>();
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Unexpected error when loading: {ex.Message}");
      _log = new List<T>();
    }
  }
}

// Integration / App layer
public class InventoryApp
{
  private readonly InventoryLogger<InventoryItem> _logger;

  public InventoryApp(string filePath)
  {
    _logger = new InventoryLogger<InventoryItem>(filePath);
  }

  // Seed sample items into the logger
  public void SeedSampleData()
  {
    _logger.Add(new InventoryItem(1, "USB-C Cable", 50, DateTime.UtcNow));
    _logger.Add(new InventoryItem(2, "Wireless Mouse", 30, DateTime.UtcNow.AddDays(-1)));
    _logger.Add(new InventoryItem(3, "Coffee Beans 1kg", 20, DateTime.UtcNow.AddDays(-10)));
    _logger.Add(new InventoryItem(4, "Notebook A4", 100, DateTime.UtcNow.AddMonths(-1)));

    Console.WriteLine("Seeded sample data into logger (in-memory).");
  }

  public void SaveData()
  {
    _logger.SaveToFile();
  }

  public void LoadData()
  {
    _logger.LoadFromFile();
  }

  public void PrintAllItems()
  {
    var items = _logger.GetAll();
    if (items.Count == 0)
    {
      Console.WriteLine("No inventory items to display.");
      return;
    }

    Console.WriteLine("Inventory items:");
    foreach (var item in items)
    {
      Console.WriteLine($"ID: {item.Id} | Name: {item.Name} | Qty: {item.Quantity} | DateAdded: {item.DateAdded:yyyy-MM-dd}");
    }
  }
}

// Program entry demonstrating the required main flow
public class Program5
{
  public static void Main(string[] args)
  {
    // Use a relative file path in the working directory
    string filePath = "inventory.json";

    // 1) Create instance, seed and save
    var app = new InventoryApp(filePath);
    app.SeedSampleData();
    app.SaveData();

    // 2) Clear memory & simulate a new session by creating a new app instance
    Console.WriteLine("\n--- Simulating new session (clearing memory) ---\n");

    var newApp = new InventoryApp(filePath);
    newApp.LoadData();
    newApp.PrintAllItems();

    // Optional: show how to add more, save again
    Console.WriteLine("\n--- Adding another item and saving ---\n");
    newApp.SeedSampleData(); // note: SeedSampleData adds the same sample items again; in real use you'd add specific items
    newApp.SaveData();

    Console.WriteLine("\nPress Enter to exit.");
    Console.ReadLine();
  }
}
