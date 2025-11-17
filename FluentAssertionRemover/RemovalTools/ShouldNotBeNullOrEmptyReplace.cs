namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldNotBeNullOrEmptyReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.NotBeNullOrEmpty\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.Not.Null.And.Not.Empty);";

   protected override string toolMatch { get; } = ".Should().NotBeNullOrEmpty()";
}