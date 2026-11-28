using Reni;
using ReniUI.Formatting;

namespace ReniUI.Test.Formatting;

static class Extension
{
    const string HorizontalLine = "\n----------------------------------\n";

    static string GetDifferenceReport(string text, string expected)
    {
        var lines = text.Split('\n');
        var expectedLines = expected.Split('\n');

        if(DateTime.Today.Year > 2020)
        {
            var items = Diff.DiffText(text, expected);
            return items
                .Select(item => FormatDifference(item, lines, expectedLines))
                .Stringify("\n");
        }

        return UtilDiff
            .diff_comm(lines, expectedLines)
            .Where(IsRelevant)
            .Select(FormatDifference)
            .Stringify("\n");
    }

    static string FormatDifference(UtilDiff.commonOrDifferentThing difference)
    {
        var sourcePart = difference
            .file1
            .Select(line => $"new: |{line}|")
            .Stringify("\n");
        var expectedSourcePart = difference
            .file2
            .Select(line => $"exp: |{line}|")
            .Stringify("\n");

        return HorizontalLine + sourcePart + HorizontalLine + expectedSourcePart + HorizontalLine;
    }

    static bool IsRelevant(UtilDiff.commonOrDifferentThing item) => item.file1 != null || item.file2 != null;

    static string FormatDifference(Diff.Item difference, string[] lines, string[] expectedLines)
    {
        var sourcePart = difference
            .DeletedA
            .Select(offset => $"[{difference.StartA + offset}] new: |" + lines[difference.StartA + offset] + "|")
            .Stringify("\n");
        var expectedSourcePart = difference
            .InsertedB
            .Select(offset
                => $"[{difference.StartB + offset}] exp: |" + expectedLines[difference.StartB + offset] + "|")
            .Stringify("\n");

        return HorizontalLine + sourcePart + HorizontalLine + expectedSourcePart + HorizontalLine;
    }

    extension(string target)
    {
        string Canonize(char spaceReplacement = '_', bool replaceCarriageReturn = true)
        {
            if(replaceCarriageReturn)
                target = target.Replace("\r\n", "\n");
            if(spaceReplacement != '\0')
                target = target
                    .Replace(" ", "")
                    .Replace('_', ' ');
            return target;
        }

        public void SimpleFormattingTest
        (
            string expected = null
            , int? maxLineLength = null
            , int? emptyLineLimit = null
            , int? indentCount = null
            , CompilerParameters parameters = null
            , char spaceReplacement = '\0'
            , bool? lineBreaksAtComplexDeclaration = null
        )
        {
            expected ??= target;
            expected = expected.Canonize(spaceReplacement);

            var compiler = CompilerBrowser.FromText(target.Canonize(spaceReplacement, false), parameters);
            var configuration = new ReniUI.Formatting.Configuration
                { MaxLineLength = maxLineLength, EmptyLineLimit = emptyLineLimit };
            if(indentCount != null)
                configuration.IndentCount = indentCount.Value;
            if(lineBreaksAtComplexDeclaration != null)
                configuration.LineBreaksAtComplexDeclaration = lineBreaksAtComplexDeclaration.Value;
            var newText = compiler.Reformat
            (
                configuration.Formatter
            );

            static string localCanonize(string target1) => target1.Replace("\r\n", "\n")
            //    .Replace("\n","|||\n")
            ;

            if(newText.Canonize(spaceReplacement) == expected.Canonize(spaceReplacement))
                return;

            GetDifferenceReport(localCanonize(newText.Canonize(spaceReplacement))
                , localCanonize(expected.Canonize(spaceReplacement))).Log();

            false.Assert(() => $@"                    
new:
----------------------
{localCanonize(newText)}
----------------------
expected:
----------------------
{localCanonize(expected)}
----------------------
", 1
            );
        }
    }
}