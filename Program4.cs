using System;
using System.Collections.Generic;
using System.IO;

// Custom Exceptions
public class InvalidScoreFormatException : Exception
{
  public InvalidScoreFormatException(string message) : base(message) { }
}

public class MissingFieldException : Exception
{
  public MissingFieldException(string message) : base(message) { }
}

// Student Class
public class Student
{
  public int Id { get; }
  public string FullName { get; }
  public int Score { get; }

  public Student(int id, string fullName, int score)
  {
    Id = id;
    FullName = fullName;
    Score = score;
  }

  public string GetGrade()
  {
    if (Score >= 80 && Score <= 100) return "A";
    if (Score >= 70 && Score <= 79) return "B";
    if (Score >= 60 && Score <= 69) return "C";
    if (Score >= 50 && Score <= 59) return "D";
    return "F";
  }

  public override string ToString()
  {
    return $"{FullName} (ID: {Id}): Score = {Score}, Grade = {GetGrade()}";
  }
}

// StudentResultProcessor Class
public class StudentResultProcessor
{
  public List<Student> ReadStudentsFromFile(string inputFilePath)
  {
    List<Student> students = new List<Student>();

    using (StreamReader reader = new StreamReader(inputFilePath))
    {
      string? line;
      int lineNumber = 0;

      while ((line = reader.ReadLine()) != null)
      {
        lineNumber++;
        var parts = line.Split(',');

        if (parts.Length != 3)
          throw new MissingFieldException($"Line {lineNumber}: Missing required fields.");

        try
        {
          int id = int.Parse(parts[0].Trim());
          string name = parts[1].Trim();

          if (string.IsNullOrEmpty(name))
            throw new MissingFieldException($"Line {lineNumber}: Name field is empty.");

          if (!int.TryParse(parts[2].Trim(), out int score))
            throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid score format.");

          students.Add(new Student(id, name, score));
        }
        catch (FormatException)
        {
          throw new InvalidScoreFormatException($"Line {lineNumber}: Score is not in correct numeric format.");
        }
      }
    }

    return students;
  }

  public void WriteReportToFile(List<Student> students, string outputFilePath)
  {
    using (StreamWriter writer = new StreamWriter(outputFilePath))
    {
      foreach (var student in students)
      {
        writer.WriteLine(student.ToString());
      }
    }
  }
}

// Program
public class Program4
{
  public static void Main(string[] args)
  {
    StudentResultProcessor processor = new StudentResultProcessor();

    try
    {
      string inputFilePath = "students.txt";  // Make sure this file exists
      string outputFilePath = "report.txt";

      var students = processor.ReadStudentsFromFile(inputFilePath);
      processor.WriteReportToFile(students, outputFilePath);

      Console.WriteLine("Report generated successfully:");
      foreach (var student in students)
      {
        Console.WriteLine(student);
      }
    }
    catch (FileNotFoundException ex)
    {
      Console.WriteLine($"File Error: {ex.Message}");
    }
    catch (InvalidScoreFormatException ex)
    {
      Console.WriteLine($"Score Error: {ex.Message}");
    }
    catch (MissingFieldException ex)
    {
      Console.WriteLine($"Field Error: {ex.Message}");
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Unexpected Error: {ex.Message}");
    }
  }
}
