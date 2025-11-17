namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.Be\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.EqualTo($3));";

   protected override string toolMatch { get; } = ".Should().Be(";
}