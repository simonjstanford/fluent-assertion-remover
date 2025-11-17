namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldEndWithReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.EndWith\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Does.EndWith($3));";

   protected override string toolMatch { get; } = ".Should().EndWith(";
}