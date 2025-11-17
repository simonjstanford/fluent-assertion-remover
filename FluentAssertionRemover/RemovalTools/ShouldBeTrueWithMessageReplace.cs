namespace FluentAssertionRemover.RemovalTools;

[ReplaceTool]
public class ShouldBeTrueReplace_WithMessage : ReplaceBase, IReplaceTool
{
   protected override string pattern { get; } =
       @"^(\s*)(.+?)\.Should\(\)\.BeTrue\((.+?)\);";

   protected override string replacementPattern { get; } =
       "$1Assert.That($2, Is.True, $3);";

   protected override string toolMatch { get; } = ".Should().BeTrue(";
}