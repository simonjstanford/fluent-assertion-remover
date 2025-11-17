namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldNotThrowReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.NotThrow\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.DoesNotThrow(() => $2());";

   protected override string toolMatch { get; } = ".Should().NotThrow()";
}