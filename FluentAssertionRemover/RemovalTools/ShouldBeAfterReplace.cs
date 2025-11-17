namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeAfterReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeAfter\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.GreaterThan($3));";

   protected override string toolMatch { get; } = ".Should().BeAfter(";
}