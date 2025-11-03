using Microsoft.Extensions.Compliance.Classification;

namespace apigdpr.Transversal;

public static class GdprTaxonomy
{
    private static string TaxonomyName { get; } = typeof(GdprTaxonomy).FullName!;
    public static DataClassification SensitiveData { get; } = new(TaxonomyName, nameof(SensitiveData));
    public static DataClassification PiiData { get; } = new(TaxonomyName, nameof(PiiData));
}

public class SensitiveDataAttribute : DataClassificationAttribute
{
    public SensitiveDataAttribute() : base(GdprTaxonomy.SensitiveData)
    {
        
    }
}

public class PiiDataAttribute : DataClassificationAttribute
{
    public PiiDataAttribute() : base(GdprTaxonomy.PiiData)
    {
        
    }
}