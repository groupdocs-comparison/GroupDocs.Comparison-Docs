---
id: command-line-interface
url: comparison/python-net/command-line-interface
title: Command Line Interface
linkTitle: Command Line Interface
second_title: Compare documents from the terminal with the groupdocs-comparison CLI
weight: 6
keywords: command line, CLI, terminal, groupdocs-comparison, compare documents, diff, shell, pipeline, CI, GroupDocs.Comparison, python
description: "Compare two documents, inspect a file and list the supported formats straight from the terminal with the groupdocs-comparison command-line tool — no Python script required."
productName: GroupDocs.Comparison for Python via .NET
hideChildren: False
toc: True
---

Installing the `groupdocs-comparison-net` package also puts a `groupdocs-comparison` console script on your `PATH`. It is a thin wrapper over the Python API for the cases where a Python script is overkill — shell pipelines, Make rules, CI steps, and one-off checks of what changed between two versions of a file.

## Prerequisites

The CLI ships inside the package, so no extra installation is needed. Make sure `groupdocs-comparison-net` is installed (see [Installation]({{< ref "comparison/python-net/getting-started/installation" >}})), then check the console script:

{{< tabs "cli-version" >}}
{{< tab "Command" >}}
```bash
groupdocs-comparison --version
```
{{< /tab >}}
{{< tab "Output" >}}
```text
groupdocs-comparison 26.12.0
```
{{< /tab >}}
{{< /tabs >}}

{{< alert style="info" >}}
If the `groupdocs-comparison` command is not found, the package's script directory is not on your `PATH`. The module form works everywhere and is equivalent: `python -m groupdocs.comparison`.
{{< /alert >}}

## Sample files

The examples on this page use these sample files. Download them into one folder and run the commands from there:

- [supply-agreement-sent.docx](/comparison/python-net/_sample_files/getting-started/command-line-interface/supply-agreement-sent.docx): a 3-page supply agreement as Harbor Lane sent it to Northwind.
- [supply-agreement-returned.docx](/comparison/python-net/_sample_files/getting-started/command-line-interface/supply-agreement-returned.docx): the agreement as Northwind returned it, with a changed price, payment term and delivery clause.
- [winter-catalogue-december.pdf](/comparison/python-net/_sample_files/getting-started/command-line-interface/winter-catalogue-december.pdf) and [winter-catalogue-january.pdf](/comparison/python-net/_sample_files/getting-started/command-line-interface/winter-catalogue-january.pdf): a 2-page catalogue and its January reprint, with two new prices and a new photo.
- [supply-agreement-sent-protected.docx](/comparison/python-net/_sample_files/getting-started/command-line-interface/supply-agreement-sent-protected.docx) and [supply-agreement-returned-protected.docx](/comparison/python-net/_sample_files/getting-started/command-line-interface/supply-agreement-returned-protected.docx): the two agreements encrypted with the passwords `1234` and `5678`.

## Commands

Run `groupdocs-comparison --help` for the full flag listing, or `groupdocs-comparison <command> --help` for one command.

### compare

Compare a source document with a target document and write the result: the target with the changes marked, inserted text in blue and deleted text in red, followed by a summary page that counts them. The command prints the result's file name.

{{< tabs "cli-compare" >}}
{{< tab "Command" >}}
```bash
groupdocs-comparison compare supply-agreement-sent.docx supply-agreement-returned.docx result.docx
```
{{< /tab >}}
{{< tab "Output" >}}
```text
result.docx
```
{{< /tab >}}
{{< /tabs >}}

The result has the source's format, so two PDFs give a PDF:

{{< tabs "cli-compare-pdf" >}}
{{< tab "Command" >}}
```bash
groupdocs-comparison compare winter-catalogue-december.pdf winter-catalogue-january.pdf catalogue-changes.pdf
```
{{< /tab >}}
{{< tab "Output" >}}
```text
catalogue-changes.pdf
```
{{< /tab >}}
{{< /tabs >}}

The options of `compare`:

| Option | Description |
| :- | :- |
| `--no-summary-page` | Leave out the summary page. |
| `--sensitivity 0-100` | How finely text is compared: at `0` a changed paragraph is one change, at `100` single characters are. The default is 75. |
| `--detect-style-changes` | Also report formatting changes, such as text made bold. |
| `--mark-changed-content` | Frame changed shapes in Word results and changed areas in images. |
| `--compare-bookmarks` | Report bookmarks added or removed in Word documents. |
| `--hide-revisions` | Leave out the Word revisions the inputs carry, which the result keeps by default. |
| `--password`, `--target-password` | Passwords of protected inputs; see below. |
| `--output-password PASSWORD` | Protect the result. A PDF result needs the password to open; a Word result opens without it and needs it to edit. |

For example, to write the result without its summary page:

{{< tabs "cli-compare-options" >}}
{{< tab "Command" >}}
```bash
groupdocs-comparison compare supply-agreement-sent.docx supply-agreement-returned.docx changes-only.docx --no-summary-page
```
{{< /tab >}}
{{< tab "Output" >}}
```text
changes-only.docx
```
{{< /tab >}}
{{< /tabs >}}

### info

Print the format, the page count and the size of a file.

{{< tabs "cli-info" >}}
{{< tab "Command" >}}
```bash
groupdocs-comparison info supply-agreement-sent.docx
```
{{< /tab >}}
{{< tab "Output" >}}
```text
format:      Microsoft Word Document (.docx)
page_count:  3
size:        10217
```
{{< /tab >}}
{{< /tabs >}}

Add `--json` for machine-readable output:

{{< tabs "cli-info-json" >}}
{{< tab "Command" >}}
```bash
groupdocs-comparison info winter-catalogue-december.pdf --json
```
{{< /tab >}}
{{< tab "Output" >}}
```text
{
  "file": "winter-catalogue-december.pdf",
  "format": "Adobe Portable Document format",
  "extension": ".pdf",
  "page_count": 2,
  "size": 495881
}
```
{{< /tab >}}
{{< /tabs >}}

### list-formats

Print the file formats the engine compares, one per line: the extension and the format's name.

{{< tabs "cli-list-formats" >}}
{{< tab "Command" >}}
```bash
groupdocs-comparison list-formats
```
{{< /tab >}}
{{< tab "Output" >}}
```text
.as        ActionScript Programming Language format
.as3       ActionScript Programming Language format
.asm       Assembler Programming Language format
.bash      Type of interpreter that processes shell commands
.bashrc    File determines the behavior of interactive shells
```
{{< /tab >}}
{{< /tabs >}}

The list has 149 lines.

## Global options

| Option | Description |
| :- | :- |
| `--license SOURCE` | Apply a license file or URL before running the command. |
| `--version` | Print the CLI version and exit. |
| `--help` | Show usage help and exit. |

Every command takes `--password` for a protected document. `compare` uses it for the source, and for the target too unless `--target-password` gives the target's:

{{< tabs "cli-password" >}}
{{< tab "Command" >}}
```bash
groupdocs-comparison --license GroupDocs.Comparison.lic compare supply-agreement-sent-protected.docx supply-agreement-returned-protected.docx protected-result.docx --password 1234 --target-password 5678
```
{{< /tab >}}
{{< tab "Output" >}}
```text
protected-result.docx
```
{{< /tab >}}
{{< /tabs >}}

Without `--password` the command exits with code `1` and suggests passing one.

{{< alert style="info" >}}
The CLI also honours the `GROUPDOCS_LIC_PATH` environment variable — when it is set, the license is applied automatically and `--license` can be omitted. See [Licensing and Evaluation]({{< ref "comparison/python-net/getting-started/licensing-and-subscription" >}}).
{{< /alert >}}

Without a license the engine runs in [evaluation mode]({{< ref "comparison/python-net/getting-started/licensing-and-subscription" >}}): `compare` compares only the first 2 pages of each document, and the result starts with a line saying it was created with the evaluation version.

## Exit codes

| Code | Meaning |
| :- | :- |
| `0` | Success. |
| `2` | User error — a missing input file or an invalid option. |
| `1` | Engine error — for example, a missing password or two files of formats that cannot be compared together. The error message and its .NET exception type are printed on one line to standard error. |

## When to use the Python API instead

The CLI covers comparing two files with the common options. Comparing several targets at once, the list of changes with their positions, accepting or rejecting single changes, previews, streams and the other options need the Python API — see the [Developer Guide]({{< ref "comparison/python-net/developer-guide" >}}).

## Next Steps

- [Quick start guide]({{< ref "comparison/python-net/getting-started/quick-start-guide" >}}): compare documents with the Python API.
- [Supported file formats]({{< ref "comparison/python-net/getting-started/supported-document-formats" >}}): the formats the engine compares.
