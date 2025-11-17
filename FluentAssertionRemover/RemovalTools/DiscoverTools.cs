using System.Reflection;

namespace FluentAssertionRemover.RemovalTools;

public class DiscoverTools
{
   public IReplaceTool[] Discover()
   {
      Assembly assembly = Assembly.GetExecutingAssembly();

      var types = assembly.GetTypes();

      IReplaceTool[] tools =
          [.. types
              .Where(t =>
                  !t.IsAbstract &&
                  typeof(IReplaceTool).IsAssignableFrom(t) &&
                  t.GetCustomAttribute<ReplaceToolAttribute>() != null)
              .Select(t => (IReplaceTool)Activator.CreateInstance(t)!)
              .OrderByDescending(x => x.RunAtStart)];

      return tools;
   }
}
