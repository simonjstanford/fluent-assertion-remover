namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldContainAllReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.ContainAll\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2.ToHashSet(), Is.SupersetOf($3.ToHashSet()));";

   protected override string toolMatch { get; } = ".Should().ContainAll(";
}