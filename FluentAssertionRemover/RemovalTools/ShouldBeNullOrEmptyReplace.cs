namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeNullOrEmptyReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeNullOrEmpty\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.Null.Or.Empty);";

   protected override string toolMatch { get; } = ".Should().BeNullOrEmpty()";
}