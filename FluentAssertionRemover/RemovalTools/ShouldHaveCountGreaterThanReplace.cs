namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldHaveCountGreaterThanReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.HaveCountGreaterThan\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2.Count(), Is.GreaterThan($3));";

   protected override string toolMatch { get; } = ".Should().HaveCountGreaterThan(";
}