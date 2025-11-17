namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeGreaterThanReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeGreaterThan\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.GreaterThan($3));";

   protected override string toolMatch { get; } = ".Should().BeGreaterThan(";
}