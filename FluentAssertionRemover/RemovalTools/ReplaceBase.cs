using System.Text.RegularExpressions;

namespace FluentAssertionRemover.RemovalTools;

public abstract class ReplaceBase
{
   protected virtual bool RegexToolMatch => false;
   protected abstract string pattern { get; }
   protected abstract string replacementPattern { get; }
   protected abstract string toolMatch { get; }

   public virtual bool RunAtStart => false;

   public virtual bool Replace(string? line, out string? replacement)
   {
      if (line == null)
      {
         replacement = line;
         return false;
      }

      bool isPresent = false;
      if (!RegexToolMatch)
      {
         isPresent = line.Contains(toolMatch);
      }
      else
      {
         isPresent = Regex.IsMatch(line, toolMatch);
      }

      if (!isPresent)
      {
         replacement = line;
         return false;
      }

      replacement = Regex.Replace(line, pattern, replacementPattern);
      return true;
   }
}
