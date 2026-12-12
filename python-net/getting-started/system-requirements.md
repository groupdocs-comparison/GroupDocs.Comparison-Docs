---
id: system-requirements
url: comparison/python-net/system-requirements
title: System Requirements
linkTitle: System requirements
weight: 3
description: "System requirements for GroupDocs.Comparison for Python via .NET — Windows, Linux, and macOS x64/arm64; CPython 3.5–3.14; bundled .NET runtime; minimal native dependencies."
keywords: system requirements, supported operating systems, Python version, GroupDocs.Comparison
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/getting-started/system-requirements/
structuredData:
  showOrganization: true
---

{{< alert style="info" >}}
GroupDocs.Comparison for Python via .NET ships as a self-contained wheel that bundles the .NET runtime it needs. No Microsoft Office, Adobe software or separate .NET install is required.
{{< /alert >}}

## Supported operating systems

### Windows

- Windows 10 and Windows 11 (x64)
- Windows Server 2016 and later (x64)

The Windows wheel is 64-bit only: use a 64-bit Python. There is no 32-bit (x86) wheel.

### Linux

- Any **x86-64** distribution with **glibc 2.29 or newer** — for example Ubuntu 20.04+, Debian 11+, RHEL 9+. The OCR library the wheel bundles needs glibc 2.29, and the wheel's `manylinux_2_29_x86_64` tag says so, so pip refuses an older system. RHEL 8 and its rebuilds (glibc 2.28) get 26.5.0 from pip.

### macOS

- macOS 13 (Ventura) and later, **Intel** (x86_64) and **Apple Silicon** (arm64 / M-series). The ONNX Runtime library the wheel bundles for OCR comparison requires macOS 13, and the wheels are tagged `macosx_13_0_*` accordingly. Microsoft supports .NET 10 on macOS 14 and later.

## Python version

GroupDocs.Comparison for Python via .NET supports every Python release from **3.5** through **3.14** (`python_requires = ">=3.5,<3.15"`). Download Python from the [official website](https://www.python.org/downloads/).

## Package manager

The library is distributed on [PyPI](https://pypi.org/project/groupdocs-comparison-net/) as **`groupdocs-comparison-net`**, in four platform-specific wheels per release, and depends on `groupdocs-shared-net`:

| Platform | Wheel suffix |
|---|---|
| Windows x86-64 | `win_amd64` |
| Linux x86-64 | `manylinux_2_29_x86_64` |
| macOS Apple Silicon (ARM64) | `macosx_13_0_arm64` |
| macOS Intel (x86-64) | `macosx_13_0_x86_64` |

`pip` 20.3 or newer picks the right wheel for your platform; older versions do not recognise these tags, so upgrade with `python -m pip install --upgrade pip`. On an Intel Mac, a Python built against a pre-11 macOS SDK reports its system as macOS 10.16 — there use pip 24.1 or newer, or run `SYSTEM_VERSION_COMPAT=0 pip install groupdocs-comparison-net`.

## Platform dependencies

### Linux

```bash
# Debian / Ubuntu (the core fonts need the contrib component on Debian)
sudo apt-get install -y libicu-dev libfontconfig1 libgdiplus ttf-mscorefonts-installer

# Fedora / RHEL / Rocky (libgdiplus from EPEL on RHEL and Rocky)
sudo dnf install -y libicu fontconfig libgdiplus
```

What each package is for:

- **ICU** (`libicu`): without it the runtime cannot start, and the first call aborts the Python process with "Couldn't find a valid ICU package". Do not set `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` to work around it.
- **fontconfig** (`libfontconfig1`): the bundled graphics libraries load `libfontconfig.so.1` to find fonts.
- **`libgdiplus`**: comparing images (PNG, JPEG, BMP), comparing scanned images by their text (OCR), PowerPoint and OpenDocument presentations, DXF drawings, and HTML page previews. Without it these fail, and a presentation can fail with "Error occurred while converting document" or a `NullReferenceException` instead of a message that names the library.
- **A font named Arial** (the Microsoft core fonts, `ttf-mscorefonts-installer`): PDF comparison fails with "Font Arial was not found. Comparison cannot create result document." without it, whatever fonts the PDFs use. Liberation Sans does not stand in.

`ttf-mscorefonts-installer` asks you to accept its EULA. In a Dockerfile or CI job, accept it first: `echo "ttf-mscorefonts-installer msttcorefonts/accepted-mscorefonts-eula select true" | sudo debconf-set-selections`.

### macOS

`mono-libgdiplus` (`brew install mono-libgdiplus`) for the same formats as on Linux.

### Windows

No additional system libraries are required.

## Hardware requirements

- **CPU:** any 64-bit x86 (x64) or ARM (arm64) processor.
- **RAM:** at least 1 GB free. Large documents benefit from more.
- **Disk:** the Windows and Linux wheels are about 260 MB each to download. Allow space for the documents being compared and their results.

## Development environments

Any Python IDE or text editor works — VS Code, PyCharm, Cursor, Sublime Text, vim, etc. AI assistants such as Claude Code, Cursor, and GitHub Copilot can use the `AGENTS.md` file the package ships and the [MCP server]({{< ref "comparison/python-net/agents-and-llm-integration" >}}).
