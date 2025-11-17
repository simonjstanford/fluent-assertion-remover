namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeNullReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeNull\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.Null);";

   protected override string toolMatch { get; } = ".Should().BeNull()";
}