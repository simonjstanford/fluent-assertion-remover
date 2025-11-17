namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeTrueReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeTrue\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.True);";

   protected override string toolMatch { get; } = ".Should().BeTrue()";
}