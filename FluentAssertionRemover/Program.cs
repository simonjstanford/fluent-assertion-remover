namespace FluentAssertionRemover;

 internal class Program
 {
     static int Main(string[] args)
     {
      if (args.Length == 0)
      {
         Console.WriteLine("Usage: FluentAssertionRemover <directory>");
         return 1;
      }

      string directory = args[0];

      if (!Directory.Exists(directory))
      {
         Console.WriteLine($"Directory does not exist: {directory}");
         return 1;
      }

      string[] csFiles = [.. Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories)];

      if (csFiles.Length == 0)
      {
         Console.WriteLine("No .cs files found.");
         return 0;
      }

      RemoveAllFuentAssertionsCommand command = new();

      foreach (string file in csFiles)
      {
         Console.WriteLine(file);
         command.Execute(file);
      }

      return 0;
   }
 }
