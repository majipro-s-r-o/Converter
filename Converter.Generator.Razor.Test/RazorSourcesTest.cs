using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Majipro.Converter.Generator.Razor.Test;

/// <summary>
/// Which of Razor's trees are added to the compilation. Only the .NET 11 SDK and later show some of
/// them to every generator, so the cases running Razor itself say nothing about it on an older SDK;
/// these do on any.
/// </summary>
[TestClass]
public class RazorSourcesTest
{
    private const string Generator = "Razor.Compiler/RazorSourceGenerator/";

    [TestMethod]
    [DataRow("/project/obj/Debug/generated/" + Generator + "Pages/Person_razor.decl.g.cs", DisplayName = "Rooted")]
    [DataRow(@"C:\project\obj\generated\Razor.Compiler\RazorSourceGenerator\Pages\Person_razor.decl.g.cs", DisplayName = "Rooted on Windows")]
    [DataRow(Generator + "Pages/Person_razor.decl.g.cs", DisplayName = "Not rooted")]
    public void WhenTheCompilationHasATreeOfRazorThenOnlyTheOthersAreAdded(string knownPath)
    {
        var added = GetUnknown(
            knownPath,
            Generator + "Pages/Person_razor.decl.g.cs",
            Generator + "Pages/Person_razor.g.cs");

        CollectionAssert.AreEqual(new[] { Generator + "Pages/Person_razor.g.cs" }, added);
    }

    [TestMethod]
    [DataRow("/project/obj/generated/" + Generator + "Shared/Person_razor.decl.g.cs", DisplayName = "Same name in another folder")]
    [DataRow("/project/obj/generated/Other" + Generator + "Pages/Person_razor.decl.g.cs", DisplayName = "Same end inside a folder name")]
    [DataRow("/project/Pages/Person.razor.cs", DisplayName = "Code behind file")]
    [DataRow("", DisplayName = "No path")]
    public void WhenTheCompilationHasOnlyOtherFilesThenEveryTreeOfRazorIsAdded(string knownPath)
    {
        var razor = new[]
        {
            Generator + "Pages/Person_razor.decl.g.cs",
            Generator + "Pages/Person_razor.g.cs"
        };

        CollectionAssert.AreEqual(razor, GetUnknown(knownPath, razor));
    }

    private static string[] GetUnknown(string knownPath, params string[] razorPaths)
    {
        var compilation = CSharpCompilation.Create("Project", new[] { Parse(knownPath) });

        return RazorSources
            .GetUnknown(razorPaths.Select(Parse).ToImmutableArray(), compilation)
            .Select(t => t.FilePath)
            .ToArray();
    }

    private static SyntaxTree Parse(string path)
    {
        return CSharpSyntaxTree.ParseText("public partial class Person { }", path: path);
    }
}
