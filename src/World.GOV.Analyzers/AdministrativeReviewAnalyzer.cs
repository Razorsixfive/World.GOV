using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace World.GOV.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AdministrativeReviewAnalyzer : DiagnosticAnalyzer
{
    private const string MarkerName = "World.GOV.Satire.AdministrativeReviewAttribute";

    private static readonly DiagnosticDescriptor Rule = new(
        "GOV9001",
        "Fictional administrative review bypass",
        "Method appears to resolve a problem without administrative review",
        "World.GOV.Satire",
        DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "An explicitly marked Boolean method directly returns the literal true. The administrative interpretation is fictional.",
        helpLinkUri: "https://github.com/Razorsixfive/World.GOV/tree/main/src/World.GOV.Analyzers#gov9001");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(start =>
        {
            var marker = start.Compilation.Assembly.GetTypeByMetadataName(MarkerName);
            if (marker is not null)
            {
                start.RegisterSyntaxNodeAction(node => AnalyzeMethod(node, marker), SyntaxKind.MethodDeclaration);
            }
        });
    }

    private static void AnalyzeMethod(SyntaxNodeAnalysisContext context, INamedTypeSymbol marker)
    {
        var declaration = (MethodDeclarationSyntax)context.Node;
        var method = context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken);
        if (method is null ||
            method.ReturnType.SpecialType != SpecialType.System_Boolean ||
            !method.GetAttributes().Any(attribute => SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, marker)))
        {
            return;
        }

        ReportLiteral(context, declaration.ExpressionBody?.Expression);
        if (declaration.Body is not { } body)
        {
            return;
        }

        // A return inside a lambda or local function has a different owner.
        foreach (var statement in body.DescendantNodes(static node =>
            node is not (AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)).OfType<ReturnStatementSyntax>())
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            ReportLiteral(context, statement.Expression);
        }
    }

    private static void ReportLiteral(SyntaxNodeAnalysisContext context, ExpressionSyntax? expression)
    {
        while (expression is ParenthesizedExpressionSyntax parenthesized)
        {
            expression = parenthesized.Expression;
        }

        if (expression is LiteralExpressionSyntax literal && literal.IsKind(SyntaxKind.TrueLiteralExpression))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, literal.Token.GetLocation()));
        }
    }
}
