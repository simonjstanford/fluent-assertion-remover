namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeApproximatelyReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeApproximately\((.+?),\s*(.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.EqualTo($3).Within($4));";

   protected override string toolMatch { get; } = ".Should().BeApproximately(";
}