---
id: adjusting-comparison-sensitivity
url: comparison/net/adjusting-comparison-sensitivity
title: Adjusting comparison sensitivity
weight: 2
description: "Learn more about document comparison sensitivity and how to adjust it to achieve best performance and accuracy when compare documents with GroupDocs.Comparison for .NET."
keywords: Comparison sensitivity, comparison detalisation level, compare documents, file comparison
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
    name: How to adjusting comparison sensitivity in .NET
    description: Learn how to adjusting comparison sensitivity in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method
      - name: Specify necessary settings
        text: Create an options object and specify SensitivityOfComparison.
      - name: Compare documents
        text: Call the Compare method of your object and put the resulting file path parameter and the options object.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to adjust comparison sensitivity to achieve the necessary balance between the comparison speed and accuracy. Possible comparison sensitivity values range is from **0** to **100**.

- **Minimal value** (**0**) sets sensitivity to a minimal value provides the fastest comparison speed, but it may produce worst comparison quality. If there is at least one common letter in two compared words then these words are not treated as fully inserted and deleted
- **Value by default** means **75**. Comparison occurs when the percentage of deleted or inserted elements in relation to all elements does not exceed 75%
- **Maximum value** (**100**) provides the best quality, but slowest comparison speed. Comparison occurs at any length of a common sub-sequence of two compared objects

For better understanding about how comparison algorithms work let's suppose we have two strings:

| Strings                          |
| -------------------------------- |
| ` 1``. It is our equity poetry ` |
| ` 2``. Jack is a glad calf `     |

So, these strings have two common sub-sequences: "**is**" word and 4 space symbols.   
Common sub-sequence is - " **is** " and its length is 4 symbols (there are 2 space symbols in it).  
Length of inserted sub-sequence is 13 symbols - **Jackagladcalf**  
Removed sub-sequence length is 17 symbols - **Itourequitypoetry**  
Lets calculate percent of removed and inserted symbols: (17 + 13) / (17 + 13 + 4) * 100 = 88%

*Case 1.* If **SensitivityOfComparison = 80%** comparison of these two strings produces the next result:  
**Jack is a glad calfIt is our equity poetry**

Because calculated percent of removed and inserted symbols equals **88%** and it is bigger than value of **SensitivityOfComparison** equals **80%** then this common sub-sequence will be not taken into account.  
The first string considered completely removed and the second string considered completely inserted. The same results are produced for any calculated percent less than **83%**.

_Case 2._ If **SensitivityOfComparison = 89%**, comparison of these two strings produces the next result:  
**JackIt is aour gladequity calfpoetry**

Common sub-sequence was found, because **89% > 88%**. The same results are produced for any calculated percent bigger than **88%**.

To compare documents with specific comparison sensitivity, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source document path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target document path or stream.
3.  Instantiate the [CompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions) object. Specify the appropriate  [SensitivityOfComparison](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions/properties/sensitivityofcomparison) value.
4.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.comparer/compare/methods/1) method. Specify the [CompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions) object.

The example compares the supply agreement as Harbor Lane sent it with Northwind's returned copy at three values and prints the first changes of each:

{{< tabs "adjust-comparison-sensitivity">}}
{{< tab "C#" >}}
```csharp
using System;
using System.Linq;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
using GroupDocs.Comparison.Result;
// ...

foreach (int sensitivity in new[] { 0, 75, 100 })
{
    using (Comparer comparer = new Comparer("source.docx"))
    {
        comparer.Add("target.docx");
        CompareOptions options = new CompareOptions { SensitivityOfComparison = sensitivity };
        comparer.Compare($"result-{sensitivity}.docx", options);
        ChangeInfo[] changes = comparer.GetChanges();
        Console.WriteLine($"Sensitivity {sensitivity}: {changes.Length} changes");
        foreach (ChangeInfo change in changes.Take(4))
            Console.WriteLine($"  {change.Type,-8} {change.Text.Substring(0, Math.Min(50, change.Text.Length))}");
    }
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/adjusting-comparison-sensitivity/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/adjusting-comparison-sensitivity/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result-0.docx" >}}  
```text
Binary file (DOCX, 12 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/adjusting-comparison-sensitivity/AdjustComparisonSensitivity/result-0.docx)
{{< /tab >}}
{{< tab "result-75.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/adjusting-comparison-sensitivity/AdjustComparisonSensitivity/result-75.docx)
{{< /tab >}}
{{< tab "result-100.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/adjusting-comparison-sensitivity/AdjustComparisonSensitivity/result-100.docx)
{{< /tab >}}
{{< /tabs >}}

At 0, each changed paragraph and the price table are reported as replaced whole. At 75, the default, the changes are the words that changed. At 100, every common character counts, so the callout's new text "Returned by Northwind, 11 December" comes back in fragments such as "Returne" and "raft", as in the strings above.

You can also set the sensitivity level specifically for tables. With `SensitivityOfComparisonForTables = 0`, the price table is reported as replaced whole, while the text keeps its word-level changes.
The following code snippet shows how to do it:

{{< tabs "adjust-comparison-sensitivity-tables">}}
{{< tab "C#" >}}
```csharp
using System;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
using GroupDocs.Comparison.Result;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    CompareOptions options = new CompareOptions { SensitivityOfComparisonForTables = 0 };
    comparer.Compare("result.docx", options);
    foreach (ChangeInfo change in comparer.GetChanges())
        Console.WriteLine($"{change.Type,-8} {change.ComponentType,-12} {change.Text.Substring(0, Math.Min(50, change.Text.Length))}");
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/adjusting-comparison-sensitivity/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/adjusting-comparison-sensitivity/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 12 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/adjusting-comparison-sensitivity/AdjustComparisonSensitivityTables/result.docx)
{{< /tab >}}
{{< /tabs >}}

