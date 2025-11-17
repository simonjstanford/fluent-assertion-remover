namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeGenericReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.Be<(.+?)>\(\);$";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.EqualTo(typeof($3)));";

   protected override string toolMatch { get; } = ".Should().Be<";
}