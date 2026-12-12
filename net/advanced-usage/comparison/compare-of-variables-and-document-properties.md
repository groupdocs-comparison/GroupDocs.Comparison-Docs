---
id: compare-of-variables-and-document-properties
url: comparison/net/compare-of-variables-and-document-properties
title: Compare of Variables and Document properties
weight: 11
description: "This article explains how to activate the comparison of document properties in GroupDocs.Comparison for .NET."
keywords: variables properties, built properties, custom properties, compare document properties, CompareVariableProperty, CompareDocumentProperty
productName: GroupDocs.Comparison for .NET
hideChildren: False
toc: True
structuredData:
  showOrganization: True
  application:
    name: Document Comparison
    description: Compare documents natively with high performance using C# language and GroupDocs.Comparison for .NET
    productCode: comparison
    productPlatform: net
  showVideo: True
  howTo:
    name: How to Variables and Document properties in .NET
    description: Learn how to compare Variables and Document propertiesdocuments in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method
      - name: Specify necessary settings
        text: Create an options object and specify CompareVariableProperty and CompareDocumentProperty of true value.
      - name: Compare documents
        text: Call the Compare method of your object and put the resulting file path parameter and the options object.
---

---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to compare various properties of a Word document such as _Variable_, _Built_, and _Custom_ properties.

Use the following properties of the [WordCompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/wordcompareoptions/) class to enable comparison functions for document properties (`CompareOptions` has them too, obsolete):

- `CompareVariableProperty` allows the comparison of _variable_ properties
- `CompareDocumentProperty` allows the comparison of _built_ and _custom_ properties

To activate compare document properties, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source file path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target file path or stream.
3.  Instantiate the [WordCompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/wordcompareoptions/) object. Set `DisplayMode` to `Highlight`, which writes the changes as with `CompareOptions` (the default, `Revisions`, writes them as Word revisions). Set `CompareVariableProperty` to `true` for the _variable_ properties and/or `CompareDocumentProperty` for _built_ and _custom_ properties.
4.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/compare/) method. Specify the `WordCompareOptions` object from the previous step.

The properties are not text, so they are not among the changes `GetChanges` returns: the result gets a **Properties Summary Page** after the summary page, with a table of the properties whose values differ, each with the target's value. The built-in table can list `HeadingPairs` and `TitlesOfParts` as modified, with the values `System.Object[]` and `System.String[]`, even when both documents hold the same values.

In the example, Northwind's returned copy of the supply agreement has the variable `Revision` 2 instead of 1, the custom property `Review status` "Returned" instead of "Draft", and Northwind's company name, last author and comments:

{{< tabs "compare-variables-and-document-properties">}}
{{< tab "C#" >}}
```csharp
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    WordCompareOptions options = new WordCompareOptions
    {
        DisplayMode = WordCompareOptions.ComparisonDisplayMode.Highlight,
        CompareVariableProperty = true, // variable properties
        CompareDocumentProperty = true  // built-in and custom properties
    };
    comparer.Compare("result.docx", options);
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-of-variables-and-document-properties/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/compare-of-variables-and-document-properties/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 12 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/compare-of-variables-and-document-properties/CompareVariablesAndDocumentProperties/result.docx)
{{< /tab >}}
{{< /tabs >}}
