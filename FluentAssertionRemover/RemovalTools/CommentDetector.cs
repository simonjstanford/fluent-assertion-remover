namespace FluentAssertionRemover.RemovalTools;

internal class CommentDetector
{
   internal bool IsComment(string line)
   {
      if (line == null)
      {
         return false;
      }

      string trimmed = line.Trim();

      // Empty line is not a comment
      if (trimmed.Length == 0)
      {
         return false;
      }

      // Single-line comments
      if (trimmed.StartsWith("//"))
      {
         return true;
      }

      // XML doc comments
      if (trimmed.StartsWith("///"))
      {
         return true;
      }

      // Multi-line comment start or end
      if (trimmed.StartsWith("/*") || trimmed.StartsWith("*/"))
      {
         return true;
      }

      // Multi-line comment middle
      if (trimmed.StartsWith('*'))
      {
         return true;
      }

      return false;
   }
}
