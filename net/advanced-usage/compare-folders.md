---
id: compare-folders
url: comparison/net/compare-folders
title: Comparing Folders
weight: 4
description: "Compare two directory trees with GroupDocs.Comparison for .NET to detect added, deleted, or modified files and folders — outputs an HTML or PDF summary report."
keywords: compare folders, compare directories, folder diff, directory comparison .NET, CompareOptions FolderComparisonExtension, detect added deleted files
productName: GroupDocs.Comparison for .NET
hideChildren: False
toc: True
structuredData:
  showOrganization: True
  application:
    name: Document Comparison
    description: Compare directories(folders) natively with high performance using .NET language and GroupDocs.Comparison for .NET
    productCode: comparison
    productPlatform: net
  showVideo: True
  howTo:
    name: How to compare directories (folders) in .NET
    description: Learn how to compare directories in .NET step by step
    steps:
      - name: Create an object CompareOptions
        text: Create a CompareOptions object by specifying the DirectoryCompare option - true.
      - name: Create an object Comparer
        text: Initialize the comparer object of Comparer class, in its parameters specify the path to the first compared folder, the second parameter is the CompareOptions object.
      - name: Add second folder
        text: Call the add method for the comparer object, specifying the path to the second folder and the CompareOptions object.
      - name: Compare
        text: Call the compare method for the comparer object, specifying the path to save the compare results and the CompareOptions object.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to compare the contents of a folder (directory), process and save the result of processing. The steps for _starting the comparison_ and _configuring_ the display of the processing result in the resulting file are described below.

1. Instantiate the [CompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions) object. 
1. Set the `DirectoryCompare` property to `true`.
1. If needed, set the `FolderComparisonExtension` property to change the output format to `HTML`. By default the format is `TXT`.
1. If needed, set the `ShowOnlyChanged` property to `true` to display only changed items.
2. Initialize the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the path to the first compared folder and the `CompareOptions` object.
3. Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/add/#add_*) method of the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify a  path to the second folder and the `CompareOptions` object.
4. Call the [CompareDirectory](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/comparedirectory/) method of the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the folder to write the report to and the [CompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions) object. The report is `Result.html` or `Result.txt` in that folder. The folder must exist, and the path must end with a separator: the method appends the file name to it, so `"result.html"` writes `result.htmlResult.html`.

The example compares the price lists Harbor Lane's sales system exported in December (`SourceFolder`) and in January (`TargetFolder`): January's export dropped the oil list and added a bakery list.

{{< tabs "compare-folders">}}
{{< tab "C#" >}}
```csharp
using System;
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

CompareOptions compareOptions = new CompareOptions
{
    DirectoryCompare = true,
    FolderComparisonExtension = FolderComparisonExtension.HTML,
    ShowOnlyChanged = true
};

// The report goes into this folder as Result.html
Directory.CreateDirectory("result");
using (Comparer comparer = new Comparer("SourceFolder", compareOptions))
{
    comparer.Add("TargetFolder", compareOptions);
    comparer.CompareDirectory("result" + Path.DirectorySeparatorChar, compareOptions);
}
Console.WriteLine("Folders compared successfully. Check output in result/Result.html.");
```
{{< /tab >}}
{{< tab "SourceFolder/cheese.txt" >}}
{{< tab-text >}}
`SourceFolder/cheese.txt` is the cheese price list exported in December. Click [here](/comparison/net/_sample_files/advanced-usage/compare-folders/SourceFolder/cheese.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "SourceFolder/coffee.txt" >}}
{{< tab-text >}}
`SourceFolder/coffee.txt` is the coffee price list exported in December. Click [here](/comparison/net/_sample_files/advanced-usage/compare-folders/SourceFolder/coffee.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "SourceFolder/oil.txt" >}}
{{< tab-text >}}
`SourceFolder/oil.txt` is the oil and vinegar list, which January's export dropped. Click [here](/comparison/net/_sample_files/advanced-usage/compare-folders/SourceFolder/oil.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "TargetFolder/bakery.txt" >}}
{{< tab-text >}}
`TargetFolder/bakery.txt` is the bakery list, new in January's export. Click [here](/comparison/net/_sample_files/advanced-usage/compare-folders/TargetFolder/bakery.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "TargetFolder/cheese.txt" >}}
{{< tab-text >}}
`TargetFolder/cheese.txt` is the cheese price list exported in January, the same as December's. Click [here](/comparison/net/_sample_files/advanced-usage/compare-folders/TargetFolder/cheese.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "TargetFolder/coffee.txt" >}}
{{< tab-text >}}
`TargetFolder/coffee.txt` is the coffee price list exported in January, with two new prices. Click [here](/comparison/net/_sample_files/advanced-usage/compare-folders/TargetFolder/coffee.txt) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "Result.html" >}}  
```text
HTML file (557 bytes)
```
[Download full output](/comparison/net/_output_files/advanced-usage/compare-folders/CompareFolders/Result.html)
{{< /tab >}}
{{< /tabs >}}

The report lists the files by name: deleted ones in red (`[Deleted]` in a TXT report), added ones in blue (`[Inserted]`). A file that is in both folders is reported as not modified, even when its content differs, as `coffee.txt` does here, so `ShowOnlyChanged = true` leaves only `oil.txt` and `bakery.txt`. To see what changed inside such a file, compare the two copies with `Comparer`.

## See also

- [Compare documents]({{< ref "comparison/net/comparison-basic/compare-documents.md" >}})
- [Supported file formats]({{< ref "comparison/net/getting-started/supported-document-formats.md" >}})
