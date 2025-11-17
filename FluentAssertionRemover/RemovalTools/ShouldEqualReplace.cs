namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldEqualReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.Equal\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.EqualTo($3));";

   protected override string toolMatch { get; } = ".Should().Equal(";
}