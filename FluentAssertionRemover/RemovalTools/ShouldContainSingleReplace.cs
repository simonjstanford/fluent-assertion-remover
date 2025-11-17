namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldContainSingleReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.ContainSingle\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2.Count(), Is.EqualTo(1));";

   protected override string toolMatch { get; } = ".Should().ContainSingle()";
}