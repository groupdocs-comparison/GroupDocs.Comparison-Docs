---
id: generate-document-pages-preview
url: comparison/net/generate-document-pages-preview
title: Generate document pages preview
weight: 6
description: "Generate PNG or JPG page thumbnails from a compared document using PreviewOptions and Comparer.GeneratePreview() in GroupDocs.Comparison for .NET."
keywords: document pages preview, GeneratePreview, PreviewOptions, page thumbnail C#, PNG preview, JPG preview, comparison preview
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
    name: How to generate document pages preview  in .NET
    description: Learn how to generate document pages preview in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method.
      - name: Compare files
        text: Call the Compare method of your object without parameters.
      - name: Create an object of the settings
        text: Create an object of PreviewOptions class and initialise it the necessary parameters.
      - name: Generate preview for source or target document
        text: Call the GeneratePreview method of the necessary document of the Comparer object.
      - name: Generate preview for output document
        text: Create an object of Document class. The constructor takes the output file stream parameter. Call the GeneratePreview method with PreviewOptions parameter.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to generate page previews for source, target and output document(s) using the [GeneratePreview](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/document/methods/generatepreview) method of the [Document](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/document) class.

Use the [PreviewOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions) class to manage the preview generation process - specify desired page numbers, image format, etc.

To generate the document preview using GroupDocs.Comparison API, follow these steps:

1.  Create an instance of the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) class. Specify the source document path as a constructor parameter.
2.  Add the target document to comparison using the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method.
3.  The [Source](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/properties/source) and [Targets](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/properties/targets) properties of the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object allows you to access source and target documents and provides the [GeneratePreview](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/document/methods/generatepreview) method;
4.  Instantiate the [PreviewOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions) object. Specify the following parameters:
    *   delegate for each page stream creation (see the CreatePageStream event handler)
    *   image preview format - PNG / JPG / BMP
    *   page numbers to process
    *   custom size of preview images (if needed)
    {{< alert style="info" >}}Stream created by the [CreatePageStream](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions/fields/createpagestream) delegate is disposed automatically when preview image is generated. If you need to implement the custom disposing of the image preview stream, specify the [ReleasePageStream](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions/fields/releasepagestream) argument to clean up resources.{{< /alert >}}
5.  Call the [GeneratePreview](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/document/methods/generatepreview) method of the [Source](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/properties/source) and [Targets](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/properties/targets) documents. Specify the [PreviewOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions).

The [PreviewOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions) class main properties are as follows:

*   [CreatePageStream](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions/fields/createpagestream) is a delegate which defines method to create output page preview stream
*   [ReleasePageStream](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions/fields/releasepagestream) is a delegate which defines method to remove output page preview stream. This is can be used when need advanced control for resources handling
*   [Width](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions/properties/width) is preview image width. Use this property to customize output image width
*   [Height](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions/properties/height) is preview image height. Use this property to customize output image height
*   [Resolution](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions/properties/Resolution) allows to configure horizontal and vertical resolution values for image preview generation
*   [PageNumbers](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions/properties/pagenumbers) defines numbers of pages to be previewed;
*   [PreviewFormat](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/previewoptions/properties/previewformat) gets or sets the preview image format which provides ability to choose between image quality and size. Use the BMP format for the best image quality. Use the JPG format to produce smallest image size (and faster loading image previews), but with lower quality than BMP. By default GroupDocs.Comparison uses the PNG format to provide appropriate image quality and size.

The following code snippet shows how to generate document previews:

## Get page previews for source document

{{< tabs "generate-source-pages-preview">}}
{{< tab "C#" >}}
```csharp
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    PreviewOptions previewOptions = new PreviewOptions(
        pageNumber => File.Create($"source-page-{pageNumber}.png"),
        // The page is complete once its stream is closed
        (pageNumber, pageStream) => pageStream.Dispose());
    previewOptions.PreviewFormat = PreviewFormats.PNG;
    previewOptions.PageNumbers = new int[] { 1, 2 };
    comparer.Source.GeneratePreview(previewOptions);
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/generate-document-pages-preview/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "generate-source-pages-preview.zip" >}}  
```text
source-page-1.png (67 KB)
source-page-2.png (71 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/generate-document-pages-preview/GenerateSourcePagesPreview/generate-source-pages-preview.zip)
{{< /tab >}}
{{< /tabs >}}

## Get page previews for target document

{{< tabs "generate-target-pages-preview">}}
{{< tab "C#" >}}
```csharp
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    PreviewOptions previewOptions = new PreviewOptions(
        pageNumber => File.Create($"target-page-{pageNumber}.png"),
        (pageNumber, pageStream) => pageStream.Dispose());
    previewOptions.PreviewFormat = PreviewFormats.PNG;
    previewOptions.PageNumbers = new int[] { 1, 2 };
    comparer.Targets[0].GeneratePreview(previewOptions);
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/generate-document-pages-preview/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/generate-document-pages-preview/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "generate-target-pages-preview.zip" >}}  
```text
target-page-1.png (69 KB)
target-page-2.png (76 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/generate-document-pages-preview/GenerateTargetPagesPreview/generate-target-pages-preview.zip)
{{< /tab >}}
{{< /tabs >}}

## Get page previews for output document

{{< tabs "generate-result-pages-preview">}}
{{< tab "C#" >}}
```csharp
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    comparer.Compare("result.docx");
}

// Any document can be previewed: here the result just written
Document document = new Document("result.docx");
PreviewOptions previewOptions = new PreviewOptions(
    pageNumber => File.Create($"result-page-{pageNumber}.png"),
    (pageNumber, pageStream) => pageStream.Dispose());
previewOptions.PreviewFormat = PreviewFormats.PNG;
previewOptions.PageNumbers = new int[] { 1, 2 };
document.GeneratePreview(previewOptions);
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/generate-document-pages-preview/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/generate-document-pages-preview/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "generate-result-pages-preview.zip" >}}  
```text
result-page-1.png (70 KB)
result-page-2.png (81 KB)
result.docx (11 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/generate-document-pages-preview/GenerateResultPagesPreview/generate-result-pages-preview.zip)
{{< /tab >}}
{{< /tabs >}}

## Set specific size and resolution for preview images

{{< tabs "generate-presentation-pages-preview">}}
{{< tab "C#" >}}
```csharp
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

using (Comparer comparer = new Comparer("source.pptx"))
{
    comparer.Add("target.pptx");
    comparer.Compare("result.pptx");
}

Document document = new Document("result.pptx");
PreviewOptions previewOptions = new PreviewOptions(
    pageNumber => File.Create($"result-page-{pageNumber}.png"),
    (pageNumber, pageStream) => pageStream.Dispose());
previewOptions.PreviewFormat = PreviewFormats.PNG;
previewOptions.PageNumbers = new int[] { 1, 2 };
// Each image is 1000 x 1000 pixels at 300 dpi
previewOptions.Width = 1000;
previewOptions.Height = 1000;
previewOptions.Resolution = new PreviewResolution
{
    HorizontalResolution = 300,
    VerticalResolution = 300
};
document.GeneratePreview(previewOptions);
```
{{< /tab >}}
{{< tab "source.pptx" >}}
{{< tab-text >}}
`source.pptx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/generate-document-pages-preview/source.pptx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.pptx" >}}
{{< tab-text >}}
`target.pptx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/generate-document-pages-preview/target.pptx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "generate-presentation-pages-preview.zip" >}}  
```text
result-page-1.png (303 KB)
result-page-2.png (25 KB)
result.pptx (167 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/generate-document-pages-preview/GeneratePresentationPagesPreview/generate-presentation-pages-preview.zip)
{{< /tab >}}
{{< /tabs >}}

{{< alert style="info" >}}This feature is not supported for WordProcessing documents.{{< /alert >}}

## Get page previews and clean resources manually

{{< tabs "generate-pages-preview-release-stream">}}
{{< tab "C#" >}}
```csharp
using System;
using System.IO;
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    comparer.Compare("result.docx");
}

Document document = new Document("result.docx");
PreviewOptions previewOptions = new PreviewOptions(pageNumber => File.Create($"result-page-{pageNumber}.png"));
previewOptions.PreviewFormat = PreviewFormats.PNG;
previewOptions.PageNumbers = new int[] { 1, 2 };
// The method that receives each page's stream once the page is written
previewOptions.ReleasePageStream = UserReleaseStreamMethod;
document.GeneratePreview(previewOptions);

// The method matches the ReleasePageStream delegate
static void UserReleaseStreamMethod(int pageNumber, Stream stream)
{
    Console.WriteLine($"Releasing memory for page: {pageNumber}");
    stream.Dispose();
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/generate-document-pages-preview/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/generate-document-pages-preview/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "generate-pages-preview-release-stream.zip" >}}  
```text
result-page-1.png (70 KB)
result-page-2.png (81 KB)
result.docx (11 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/generate-document-pages-preview/GeneratePagesPreviewReleaseStream/generate-pages-preview-release-stream.zip)
{{< /tab >}}
{{< /tabs >}}

## See also

- [Compare documents]({{< ref "comparison/net/comparison-basic/compare-documents.md" >}})
- [Get file info]({{< ref "comparison/net/comparison-basic/get-file-info.md" >}})
- [Get list of changes]({{< ref "comparison/net/advanced-usage/comparison/get-list-of-changes.md" >}})
