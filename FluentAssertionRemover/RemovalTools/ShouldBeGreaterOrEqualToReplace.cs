namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeGreaterOrEqualToReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeGreaterOrEqualTo\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.GreaterThanOrEqualTo($3));";

   protected override string toolMatch { get; } =
       ".Should().BeGreaterOrEqualTo(";
}