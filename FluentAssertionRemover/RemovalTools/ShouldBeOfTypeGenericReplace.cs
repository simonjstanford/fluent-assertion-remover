namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeOfTypeGenericReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeOfType<(.+?)>\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.TypeOf<$3>());";

   protected override string toolMatch { get; } = ".Should().BeOfType<";
}