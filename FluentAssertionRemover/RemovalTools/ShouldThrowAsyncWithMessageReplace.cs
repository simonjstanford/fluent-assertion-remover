namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldThrowAsyncWithMessageReplace : ReplaceBase, IReplaceTool
{
   protected override bool RegexToolMatch => true;

   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.ThrowAsync<(.+?)>\(\)\.WithMessage\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That(async () => await $2(), Throws.TypeOf<$3>().With.Message.EqualTo($4));";

   protected override string toolMatch { get; } =
       @"\.Should\(\)\.ThrowAsync<[^>]+>\(\)\.WithMessage\(";
}