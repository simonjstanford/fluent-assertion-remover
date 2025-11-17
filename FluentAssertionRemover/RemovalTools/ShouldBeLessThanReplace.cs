namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeLessThanReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeLessThan\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.LessThan($3));";

   protected override string toolMatch { get; } =
       ".Should().BeLessThan(";
}