namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldContainItemsAssignableToReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.ContainItemsAssignableTo<(.+?)>\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2.All(x => x is $3), Is.True);";

   protected override string toolMatch { get; } =
       ".Should().ContainItemsAssignableTo<";
}