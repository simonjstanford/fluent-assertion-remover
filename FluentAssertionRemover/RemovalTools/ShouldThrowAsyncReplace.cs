namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldThrowAsyncReplace : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.ThrowAsync<(.+?)>\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That(async () => await $2(), Throws.TypeOf<$3>());";

   protected override string toolMatch { get; } =
       @".Should().ThrowAsync<";

   public override bool RunAtStart => base.RunAtStart;
}