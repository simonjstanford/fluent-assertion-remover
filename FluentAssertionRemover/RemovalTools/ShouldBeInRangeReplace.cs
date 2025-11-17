namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeInRangeReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeInRange\((.+?),\s*(.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.InRange($3, $4));";

   protected override string toolMatch { get; } = ".Should().BeInRange(";
}