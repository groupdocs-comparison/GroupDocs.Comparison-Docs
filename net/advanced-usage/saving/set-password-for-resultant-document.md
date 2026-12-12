---
id: set-password-for-output-document
url: comparison/net/set-password-for-output-document
title: Set password for output document
weight: 2
description: "Protect the comparison result document with a password by setting CompareOptions.PasswordSaveOption and SaveOptions.Password in GroupDocs.Comparison for .NET."
keywords: PasswordSaveOption, SaveOptions.Password, protect result document, password-protect comparison output, CompareOptions password C#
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
    name: How to password-protect the result document in .NET
    description: Learn how to password-protect the result document in .NET step by step
    steps:
      - name: Create an object and load source file
        text: Create an object of Comparer class. The constructor takes the source file path parameter. You may specify absolute or relative file path as per your requirements.
      - name: Load target file
        text: Add the path to the target file using the Add method.
      - name: Create an object of CompareOptions
        text: Create an object of CompareOptions class with the PasswordSaveOption parameter initialised by PasswordSaveOption enum value.
      - name: Create an object of SaveOptions
        text: Create an object of SaveOptions class with the Password parameter.
      - name: Compare documents
        text: Call the Compare method of your object and put the resulting file path parameter, SaveObject object and CompareOption object.
---

[GroupDocs.Comparison](https://products.groupdocs.com/comparison/net) allows you to protect output document with password.

To protect output document, follow these steps:

1.  Instantiate the [Comparer](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer) object. Specify the source document path or stream.
2.  Call the [Add](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/add/index) method. Specify the target document path or stream.
3.  Instantiate the [CompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions) object. Set the  [PasswordSaveOption](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions/properties/passwordsaveoption) to `PasswordSaveOption.User`.
4.  Instantiate the [SaveOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/saveoptions) object. Use the [Password](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/saveoptions/properties/password) property to specify a password string.
5.  Call the [Compare](https://reference.groupdocs.com/comparison/net/groupdocs.comparison/comparer/methods/compare/index) method. Specify the [SaveOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/saveoptions) and [CompareOptions](https://reference.groupdocs.com/comparison/net/groupdocs.comparison.options/compareoptions) objects as parameters.

The following code snippet shows how to compare documents and protect the output document with password:

{{< tabs "set-password-for-resultant-document">}}
{{< tab "C#" >}}
```csharp
using GroupDocs.Comparison;
using GroupDocs.Comparison.Options;
// ...

using (Comparer comparer = new Comparer("source.docx"))
{
    comparer.Add("target.docx");
    CompareOptions compareOptions = new CompareOptions { PasswordSaveOption = PasswordSaveOption.User };
    SaveOptions saveOptions = new SaveOptions { Password = "3333" };
    comparer.Compare("result.docx", saveOptions, compareOptions);
}
```
{{< /tab >}}
{{< tab "source.docx" >}}
{{< tab-text >}}
`source.docx` is the source file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/saving/set-password-for-resultant-document/source.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "target.docx" >}}
{{< tab-text >}}
`target.docx` is the target file used in this example. Click [here](/comparison/net/_sample_files/advanced-usage/saving/set-password-for-resultant-document/target.docx) to download it.
{{< /tab-text >}}
{{< /tab >}}
{{< tab "result.docx" >}}  
```text
Binary file (DOCX, 11 KB)
```
[Download full output](/comparison/net/_output_files/advanced-usage/saving/set-password-for-resultant-document/SetPasswordForResultantDocument/result.docx)
{{< /tab >}}
{{< /tabs >}}

Without `PasswordSaveOption.User` the password is ignored: `PasswordSaveOption` is `None` by default. What the password does depends on the result's format:

| Result | With the password |
|---|---|
| Word | The document opens without it. Word asks for the password to edit it, or opens it read-only. |
| PDF, PowerPoint | The file is encrypted: opening it asks for the password. |

To compare an encrypted result again, open it with `new LoadOptions { Password = "3333" }`, as [Load password-protected documents]({{< ref "comparison/net/advanced-usage/loading/load-password-protected-documents.md" >}}) shows.

## See also

- [Load password-protected documents]({{< ref "comparison/net/advanced-usage/loading/load-password-protected-documents.md" >}})
- [Set document metadata on save]({{< ref "comparison/net/advanced-usage/saving/set-document-metadata-on-save.md" >}})
- [Save comparison result in different format]({{< ref "comparison/net/advanced-usage/saving/save-comparison-result-in-different-format.md" >}})
