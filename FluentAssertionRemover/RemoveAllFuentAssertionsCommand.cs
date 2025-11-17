using FluentAssertionRemover.RemovalTools;

namespace FluentAssertionRemover;

internal class RemoveAllFuentAssertionsCommand
{
   private readonly IReplaceTool[] replaceTools = new DiscoverTools().Discover();

   internal void Execute(string file)
   {
      if (!File.Exists(file))
      {
         throw new Exception($"File does not exist: {file}");
      }

      string[] code = File.ReadAllLines(file);
      CommentDetector commentDetector = new();
      bool fileModified = false;

      for (int i = 0; i < code.Length; i++)
      {
         string line = code[i];

         if (commentDetector.IsComment(line))
         {
            continue;
         }

         bool replaced = ReplaceFluentAssertion(line, out string? newLine);

         if (replaced && !string.IsNullOrWhiteSpace(newLine))
         {
            fileModified = true;
            code[i] = newLine;
         }
      }

      if (fileModified)
      {
         File.WriteAllLines(file, code);
      }
   }

   private bool ReplaceFluentAssertion(string? line, out string? lineReplacement)
   {
      foreach (IReplaceTool tool in replaceTools)
      {
         bool replaced = tool.Replace(line, out string? newLine);
         if (replaced)
         {
            lineReplacement = newLine;
            return true;
         }
      }

      lineReplacement = line;
      if (line?.Contains(".Should()") == true)
      {

      }

      return false;
   }
}
