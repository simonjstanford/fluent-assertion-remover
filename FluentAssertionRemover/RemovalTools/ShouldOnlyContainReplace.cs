namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldOnlyContainReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.OnlyContain\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2.All($3), Is.True);";

   protected override string toolMatch { get; } = ".Should().OnlyContain(";
}