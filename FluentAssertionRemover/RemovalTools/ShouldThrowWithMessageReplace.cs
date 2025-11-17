namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldThrowWithMessageReplace : ReplaceBase, IReplaceTool
{
   protected override bool RegexToolMatch => true;

   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.Throw<(.+?)>\(\)\.WithMessage\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That(() => $2(), Throws.TypeOf<$3>().With.Message.EqualTo($4));";

   protected override string toolMatch { get; } =
       @"\.Should\(\)\.Throw<[^>]+>\(\)\.WithMessage\(";
}