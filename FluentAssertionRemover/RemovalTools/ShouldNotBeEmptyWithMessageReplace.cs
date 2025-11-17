namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldNotBeEmptyWithMessageReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.NotBeEmpty\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.Not.Empty, $3);";

   protected override string toolMatch { get; } = ".Should().NotBeEmpty(";
}