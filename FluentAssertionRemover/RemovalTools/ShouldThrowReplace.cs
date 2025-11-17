namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldThrowReplace : ReplaceBase, IReplaceTool
{
   protected override bool RegexToolMatch => true;

   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.Throw<([\w\.]+)>\(\);";

   protected override string replacementPattern { get; } =
       "$1Assert.Throws<$3>(new TestDelegate($2));";

   protected override string toolMatch { get; } =
        @"\.Should\(\)\.Throw<[^>]+>\(\);$";
}