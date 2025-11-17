namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeOneOfReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeOneOf\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.AnyOf($3));";

   protected override string toolMatch { get; } = ".Should().BeOneOf(";
}