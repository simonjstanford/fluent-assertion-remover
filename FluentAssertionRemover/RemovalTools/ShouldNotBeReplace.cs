namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldNotBeReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.NotBe\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.Not.EqualTo($3));";

   protected override string toolMatch { get; } = ".Should().NotBe(";
}