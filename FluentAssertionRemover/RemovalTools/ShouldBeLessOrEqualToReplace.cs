namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeLessOrEqualToReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeLessOrEqualTo\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.LessThanOrEqualTo($3));";

   protected override string toolMatch { get; } = ".Should().BeLessOrEqualTo(";
}