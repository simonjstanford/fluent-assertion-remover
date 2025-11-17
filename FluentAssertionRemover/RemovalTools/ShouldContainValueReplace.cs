namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldContainValueReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.ContainValue\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2.Any(e => e == $3), Is.True);";

   protected override string toolMatch { get; } =
       ".Should().ContainValue(";
}