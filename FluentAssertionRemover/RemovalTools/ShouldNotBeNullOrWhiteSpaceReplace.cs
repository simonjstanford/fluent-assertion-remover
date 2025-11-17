namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldNotBeNullOrWhiteSpaceReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.NotBeNullOrWhiteSpace\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.Not.Null.And.Not.Empty);";

   protected override string toolMatch { get; } =
       ".Should().NotBeNullOrWhiteSpace()";
}