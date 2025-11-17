namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldNotBeNullReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.NotBeNull\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.Not.Null);";

   protected override string toolMatch { get; } = ".Should().NotBeNull()";
}