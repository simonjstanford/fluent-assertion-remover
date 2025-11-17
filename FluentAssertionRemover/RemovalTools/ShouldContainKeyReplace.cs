namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldContainKeyReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.ContainKey\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2.ContainsKey($3), Is.True);";

   protected override string toolMatch { get; } = ".Should().ContainKey(";
}