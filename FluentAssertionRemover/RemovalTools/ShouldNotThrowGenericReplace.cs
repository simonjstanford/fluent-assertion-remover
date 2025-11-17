namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldNotThrowGenericReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.NotThrow<(.+?)>\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That(() => $2(), Throws.Exception.Not.TypeOf<$3>());";

   protected override string toolMatch { get; } = ".Should().NotThrow<";
}