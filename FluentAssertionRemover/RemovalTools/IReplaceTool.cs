namespace FluentAssertionRemover.RemovalTools;

public interface IReplaceTool
{
   bool RunAtStart { get; }

   bool Replace(string? line, out string? replacement);
}
