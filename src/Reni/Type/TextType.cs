using Reni.Basics;
using Reni.Feature;

namespace Reni.Type;

sealed class TextType : Child<TypeBase>
{
    public TextType(TypeBase parent)
        : base(parent) { }

    protected override Result ParentConversionResult(Category category)
    {
        NotImplementedMethod(category);
        return default!;
    }

    internal override object GetDataValue(BitsConst data)
        => data.ToString(Parent.ElementType.OverView.Size);

    protected override bool GetCanBeTextItem() => false;

    protected override bool GetIsHollow() => Parent.OverView.IsHollow;

    protected override IEnumerable<IConversion> GetStripConversions()
    {
        yield return Feature.Extension.Conversion(NoTextItemResult);
    }

    protected override string GetNodeDump() => $"text({Parent.NodeDump})";
    protected override Size GetSize() => Parent.OverView.Size;

    Result NoTextItemResult(Category category)
        => GetResultFromPointer(category, Parent);
}
