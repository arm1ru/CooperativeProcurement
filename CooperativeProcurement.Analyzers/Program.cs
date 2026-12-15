using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.MSBuild;
using CooperativeProcurement.Analyzers.Analyzers;

namespace CooperativeProcurement.Analyzers;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        MSBuildLocator.RegisterDefaults();
        var solutionPath = args.Length > 0 ? Path.GetFullPath(args[0]) : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../CooperativeProcurement.sln"));
        if (!File.Exists(solutionPath)) { Console.WriteLine($"Решение не найдено: {solutionPath}"); return; }
        using var workspace = MSBuildWorkspace.Create();
        workspace.WorkspaceFailed += (_, e) => Console.WriteLine($"Предупреждение: {e.Diagnostic.Message}");
        var solution = await workspace.OpenSolutionAsync(solutionPath);
        Console.WriteLine($"Загружено проектов: {solution.Projects.Count()}\n");
        Console.WriteLine("Выберите режим проверки XML-комментариев: 1 — синтаксический, 2 — семантический");
        var semanticMode = Console.ReadLine() == "2";
        MethodCommentAnalyzer.Mode = semanticMode ? AnalysisMode.Semantic : AnalysisMode.Syntactic;
        var classCount = 0; var methodCount = 0; var ifCount = 0; var missingDocs = new List<string>();
        foreach (var project in solution.Projects)
            foreach (var document in project.Documents)
            {
                if (document.Name.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase)) continue;
                var tree = await document.GetSyntaxTreeAsync(); if (tree is null) continue;
                var root = await tree.GetRootAsync();
                var walker = new SyntaxTreeWalker(); walker.Visit(root);
                classCount += walker.Classes; methodCount += walker.Methods; ifCount += walker.IfStatements;
                var model = await document.GetSemanticModelAsync();
                foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
                {
                    var isVisible = method.Modifiers.Any(SyntaxKind.PublicKeyword) || method.Modifiers.Any(SyntaxKind.ProtectedKeyword) || method.Modifiers.Any(SyntaxKind.InternalKeyword);
                    if (semanticMode && model?.GetDeclaredSymbol(method) is IMethodSymbol symbol) isVisible = symbol.DeclaredAccessibility != Accessibility.Private && !symbol.IsOverride;
                    if (!isVisible || method.Modifiers.Any(SyntaxKind.OverrideKeyword)) continue;
                    var hasDocs = semanticMode && model?.GetDeclaredSymbol(method) is IMethodSymbol s
                        ? !string.IsNullOrWhiteSpace(s.GetDocumentationCommentXml())
                        : method.GetLeadingTrivia().Any(t => t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) || t.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia));
                    if (!hasDocs) missingDocs.Add($"{document.FilePath}:{method.GetLocation().GetLineSpan().StartLinePosition.Line + 1} — {method.Identifier.Text}");
                }
                foreach (var m in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
                    if (m.AttributeLists.SelectMany(a => a.Attributes).Any(a => a.Name.ToString().Contains("HttpGet"))) Console.WriteLine($"[HttpGet] {document.Name}: {m.Identifier.Text}");
            }
        Console.WriteLine($"Классов: {classCount}; методов: {methodCount}; if-конструкций: {ifCount}");
        Console.WriteLine($"Методов без XML-комментариев: {missingDocs.Count}");
        foreach (var issue in missingDocs) Console.WriteLine("  " + issue);
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(solutionPath)!, "analysis-report.txt"), $"Classes: {classCount}\nMethods: {methodCount}\nIf statements: {ifCount}\nMissing XML docs: {missingDocs.Count}\n" + string.Join("\n", missingDocs));
        Console.WriteLine("Отчет сохранен в analysis-report.txt");
        Console.WriteLine("Анализ завершен.");
    }
}
internal sealed class SyntaxTreeWalker : CSharpSyntaxWalker
{
    public int Classes { get; private set; }
    public int Methods { get; private set; }
    public int IfStatements { get; private set; }
    public override void VisitClassDeclaration(ClassDeclarationSyntax node) { Classes++; base.VisitClassDeclaration(node); }
    public override void VisitMethodDeclaration(MethodDeclarationSyntax node) { Methods++; base.VisitMethodDeclaration(node); }
    public override void VisitIfStatement(IfStatementSyntax node) { IfStatements++; base.VisitIfStatement(node); }
}
