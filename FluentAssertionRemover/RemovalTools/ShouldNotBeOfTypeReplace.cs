namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldNotBeOfTypeReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.NotBeOfType<(.+)>\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.Not.TypeOf<$3>());";

   protected override string toolMatch { get; } = ".Should().NotBeOfType<";
}