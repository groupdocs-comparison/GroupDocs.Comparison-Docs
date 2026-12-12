---
id: customize-changes-styles
url: comparison/net/customize-changes-styles
title: Customize changes styles
weight: 4
description: "Following this guide you will learn how to customize document comparison report and modify appearance of detected changes when use GroupDocs.Comparison for .NET."
keywords: Style change detection, Compare document styles, Document comparison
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
    name: How to customize changes styles in .NET
    description: Learn how to customize changes styles in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method
      - name: Specify necessary settings
        text: Create an options object and initialize InsertedItemStyle, DeletedItemStyle, ChangedItemStyle parameters by object with required parameters.
      - name: Compare documents
        text: Call the Compare method of your object and put the resulting file path parameter and the options object.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) provides the compare options collection to set up the appropriate comparison speed and quality.

To compare two documents with custom change style settings, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source document path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target document path or stream.
3.  Instantiate the [CompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions) object. Specify the appropriate parameters.
4.  Call the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) method. Specify the [CompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions) object.

The following code snippets show how to compare documents with specific options:

## Compare documents from local disk with custom change styles

{{< tabs "customize-changes-styles">}}
{{< tab "C#" >}}
```csharp
using System.Drawing;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

CompareOptions compareOptions = new CompareOptions
{
    InsertedItemStyle = new StyleSettings
    {
        FontColor = Color.Green,
        HighlightColor = Color.Red,
        IsUnderline = true,
        IsBold = true
    },
    DeletedItemStyle = new StyleSettings
    {
        FontColor = Color.Brown,
        HighlightColor = Color.Azure,
        IsStrikethrough = true
    },
    ChangedItemStyle = new StyleSettings
    {
        FontColor = Color.Firebrick,
        HighlightColor = Color.Crimson,
        IsItalic = true
    }
};

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    comparer.Compare("result.docx", compareOptions);
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/customize-changes-styles/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/customize-changes-styles/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/customize-changes-styles/CustomizeChangesStyles/result.docx)
{{< /tab >}}
{{< /tabs >}}

## Compare documents from stream with custom change styles

{{< tabs "customize-changes-styles-stream">}}
{{< tab "C#" >}}
```csharp
using System.Drawing;
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

CompareOptions compareOptions = new CompareOptions
{
    InsertedItemStyle = new StyleSettings { FontColor = Color.Green, IsUnderline = true },
    DeletedItemStyle = new StyleSettings { IsStrikethrough = true },
    ChangedItemStyle = new StyleSettings { IsItalic = true }
};

using (Comparer comparer = new Comparer(File.OpenRead("source.docx")))
{
    comparer.Add(File.OpenRead("target.docx"));
    using (Stream resultStream = File.Create("result.docx"))
        comparer.Compare(resultStream, compareOptions);
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/customize-changes-styles/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/comparison/customize-changes-styles/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/comparison/customize-changes-styles/CustomizeChangesStylesStream/result.docx)
{{< /tab >}}
{{< /tabs >}}
