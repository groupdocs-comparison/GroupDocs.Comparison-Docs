---
id: load-text-from-string
url: comparison/net/load-text-from-string
title: Load text from string
weight: 5
description: "Compare raw text strings directly using LoadOptions.LoadText = true — no files needed. Retrieve the diff result as a string via GetResultString() in GroupDocs.Comparison for .NET."
keywords: LoadOptions.LoadText, compare text strings, GetResultString, in-memory text comparison, string diff C#, compare variables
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
    name: How load text from string in .NET
    description: Learn how to load file from string in .NET step by step
    steps:
      - name: Create an object and load source text
        text: Create an object of Comparer class. The constructor takes the source text by first parameter and a LoadOption object with LoadText parameter.
      - name: Load target text
        text: Add the target text using the Add method. Second parameter is a LoadOption object that contains LoadText = true.
      - name: Compare documents
        text: Create a string variable where the result of the comparison will be placed.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to compare values from the `string` type variables.

To compare text from variables, follow these steps:

1.  Instantiate the [LoadOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/loadoptions) object. Set the [LoadText](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/loadoptions/properties/loadtext) property to `true` (this indicates that passed string contains text to be compared, not file path).
2.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source variable of the `string` type and the [LoadOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/loadoptions) object created in the previous step.
3.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify target variable of the `string` type and the [LoadOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/loadoptions) object created in the previous step.
4.  Call the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) method.
5.  Call the [GetResultString](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/getresultstring) method to get string with comparison result.

The following code snippet shows how to load values from variables:

{{< tabs "load-text-from-string">}}
{{< tab "C#" >}}
```csharp
using System;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

LoadOptions loadOptions = new LoadOptions { LoadText = true };

using (Comparer comparer = new Comparer("source text", loadOptions))
{
    comparer.Add("target text", loadOptions);
    comparer.Compare();
    Console.WriteLine("Result string:");
    Console.WriteLine(comparer.GetResultString());
}
```
{{< /tab >}}
{{< tab "load-text-from-string.txt" >}}  
```text
Result string:
[source](target) text

	Summary page

Count of deleted components: 1
Count of inserted components: 1
```
[Download full output](/comparison/net/_output_files/advanced-usage/loading/load-text-from-string/LoadTextFromString/load-text-from-string.txt)
{{< /tab >}}
{{< /tabs >}}

Text loaded from a string compares only with text: a Word document and a string raise `FileFormatException` ("can't compare files of format Words and Text together"). The following code snippet compares December's price list, opened as a stream, with January's, held as a string:

{{< tabs "load-text-from-string-and-stream">}}
{{< tab "C#" >}}
```csharp
using System;
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

// January's price list arrives as text in memory, December's is a file
string januaryPrices = File.ReadAllText("target.txt");

using (Stream sourceStream = File.OpenRead("source.txt"))
using (Comparer comparer = new Comparer(sourceStream))
{
    comparer.Add(januaryPrices, new LoadOptions { LoadText = true });
    comparer.Compare();
    Console.WriteLine(comparer.GetResultString());
}
```
{{< /tab >}}
{{< tab "target.txt" >}}
{{< tab-text >}}
`target.txt` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/loading/load-text-from-string/target.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "source.txt" >}}
{{< tab-text >}}
`source.txt` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/loading/load-text-from-string/source.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "load-text-from-string-and-stream.txt" >}}  
```text
Harbor Lane Provisions - coffee price list
Trade prices in USD per unit, excluding tax, valid from [1 December](4 January)

Code       Product                        Unit           Price
NW-ARB-01  Arabica, Huila, washed         1 kg           21.90
NW-ARB-02  Arabica, Sidamo, natural       1 kg           23.50
NW-ESP-01  Espresso blend                 1 kg           [19](20).[80](35)
NW-HSE-25  House Blend, retail bag        250 g           [8](9).[90](45)
[TRUNCATED]
```
[Download full output](/comparison/net/_output_files/advanced-usage/loading/load-text-from-string/LoadTextFromStringAndStream/load-text-from-string-and-stream.txt)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Load file from stream]({{< ref "comparison/net/advanced-usage/loading/load-file-from-stream.md" >}})
- [Load file from local disk]({{< ref "comparison/net/advanced-usage/loading/load-file-from-local-disk.md" >}})
- [Compare documents]({{< ref "comparison/net/comparison-basic/compare-documents.md" >}})
