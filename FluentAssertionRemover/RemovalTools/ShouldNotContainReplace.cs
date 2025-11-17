namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldNotContainReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.NotContain\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Does.Not.Contain($3));";

   protected override string toolMatch { get; } = ".Should().NotContain(";
}