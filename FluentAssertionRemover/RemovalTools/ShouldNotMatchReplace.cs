namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldNotMatchReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.NotMatch\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Does.Not.Match($3));";

   protected override string toolMatch { get; } = ".Should().NotMatch(";
}