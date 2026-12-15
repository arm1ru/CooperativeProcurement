using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CooperativeProcurement.Analyzers.Analyzers;

public enum AnalysisMode { Syntactic, Semantic }

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MethodCommentAnalyzer : DiagnosticAnalyzer
{
    public static AnalysisMode Mode { get; set; } = AnalysisMode.Syntactic;
    private static readonly DiagnosticDescriptor Rule = new("CP001", "Публичный метод без XML-комментария", "Публичный метод '{0}' не содержит XML-комментарий", "Documentation", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeMethod, SyntaxKind.MethodDeclaration);
    }
    private static void AnalyzeMethod(SyntaxNodeAnalysisContext context)
    {
        var method = (MethodDeclarationSyntax)context.Node;
        var visible = method.Modifiers.Any(SyntaxKind.PublicKeyword) || method.Modifiers.Any(SyntaxKind.ProtectedKeyword) || method.Modifiers.Any(SyntaxKind.InternalKeyword);
        if (Mode == AnalysisMode.Semantic && context.SemanticModel.GetDeclaredSymbol(method) is IMethodSymbol symbol)
            visible = symbol.DeclaredAccessibility != Accessibility.Private && !symbol.IsOverride;
        if (!visible || method.Modifiers.Any(SyntaxKind.OverrideKeyword)) return;
        var hasDocs = Mode == AnalysisMode.Semantic && context.SemanticModel.GetDeclaredSymbol(method) is IMethodSymbol methodSymbol
            ? !string.IsNullOrWhiteSpace(methodSymbol.GetDocumentationCommentXml())
            : method.GetLeadingTrivia().Any(t => t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) || t.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia));
        if (!hasDocs) context.ReportDiagnostic(Diagnostic.Create(Rule, method.Identifier.GetLocation(), method.Identifier.Text));
    }
}
