namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeEquivalentToReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeEquivalentTo\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.EqualTo($3));";

   protected override string toolMatch { get; } = ".Should().BeEquivalentTo(";
}