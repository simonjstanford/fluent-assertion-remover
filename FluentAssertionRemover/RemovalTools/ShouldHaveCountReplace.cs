namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldHaveCountReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.HaveCount\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2.Count(), Is.EqualTo($3));";

   protected override string toolMatch { get; } = ".Should().HaveCount(";
}