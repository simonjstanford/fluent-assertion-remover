namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeFalseReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeFalse\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.False);";

   protected override string toolMatch { get; } = ".Should().BeFalse()";
}