namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldContainReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.Contain\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Does.Contain($3));";

   protected override string toolMatch { get; } = ".Should().Contain(";
}