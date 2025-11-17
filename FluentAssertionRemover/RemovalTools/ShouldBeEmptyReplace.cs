namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeEmptyReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeEmpty\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.Empty);";

   protected override string toolMatch { get; } = ".Should().BeEmpty()";
}