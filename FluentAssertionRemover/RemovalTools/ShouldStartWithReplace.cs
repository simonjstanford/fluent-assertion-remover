namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldStartWithReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.StartWith\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Does.StartWith($3));";

   protected override string toolMatch { get; } = ".Should().StartWith(";
}