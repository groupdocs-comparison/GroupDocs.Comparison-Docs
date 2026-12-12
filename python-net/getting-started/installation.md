---
id: installation
url: comparison/python-net/installation
title: Install GroupDocs.Comparison for Python via .NET
linkTitle: Installation
weight: 1
description: "Install GroupDocs.Comparison for Python via .NET from PyPI or a downloaded wheel, including the native dependencies required on Linux and macOS."
keywords: installation, pip install, groupdocs-comparison-net, wheel, libgdiplus, native dependencies
productName: GroupDocs.Comparison for Python via .NET
hideChildren: false
toc: true
aliases:
    - /comparison/python-net/getting-started/installation/
structuredData:
  showOrganization: true
---

GroupDocs.Comparison for Python via .NET is distributed as a self-contained wheel that bundles the embedded .NET runtime. Nothing else is needed on Windows. A single `py3-none-{platform}` wheel works across Python **3.5 – 3.14** on Windows, Linux, and macOS (Intel and Apple Silicon).

{{< alert style="info" >}}
Before you install, review the [System Requirements]({{< ref "comparison/python-net/getting-started/system-requirements" >}}). The wheels need Linux with glibc 2.29 or newer, or macOS 13 or newer, and pip 20.3 or newer to install. On Linux, some formats need `libgdiplus` and a font named Arial: see [Native dependencies](#native-dependencies-linux-and-macos) below.
{{< /alert >}}

## Install from PyPI

All packages are hosted at [PyPI](https://pypi.org/project/groupdocs-comparison-net/). `pip` also installs `groupdocs-shared-net`, a small package that holds the `groupdocs.pydrawing` and `groupdocs.pycore` modules every GroupDocs product shares. Install the latest version with `pip`:

{{< tabs "install-from-pypi">}}
{{< tab "Windows" >}}
```ps
py -m pip install groupdocs-comparison-net
```
{{< /tab >}}
{{< tab "Linux" >}}
```bash
python3 -m pip install groupdocs-comparison-net
```
{{< /tab >}}
{{< tab "macOS" >}}
```bash
python3 -m pip install groupdocs-comparison-net
```
{{< /tab >}}
{{< /tabs >}}

To upgrade an existing installation to the newest release, add the `--upgrade` flag:

```bash
python3 -m pip install --upgrade groupdocs-comparison-net
```

{{< alert style="info" >}}
Using a [virtual environment](https://docs.python.org/3/library/venv.html) is recommended so the package and its dependencies stay isolated from your system Python. See the [Quick start guide]({{< ref "comparison/python-net/getting-started/quick-start-guide" >}}) for the `venv` setup steps.
{{< /alert >}}

## Add the package to `requirements.txt`

For reproducible builds, pin the version in your project's `requirements.txt`:

```text
groupdocs-comparison-net==26.12.0
```

Then install every dependency at once:

```bash
python3 -m pip install -r requirements.txt
```

## Install from downloaded wheels

In environments without access to PyPI (for example, an air-gapped CI runner or a locked-down server), download the wheels and install them from a local folder.

Download the wheel that matches your operating system and CPU architecture from the [GroupDocs.Comparison releases](https://releases.groupdocs.com/comparison/python-net/) page or the [PyPI release page](https://pypi.org/project/groupdocs-comparison-net/#files), and `groupdocs_shared_net-26.11.0-py3-none-any.whl` from [PyPI](https://pypi.org/project/groupdocs-shared-net/#files) (or with `pip download groupdocs-shared-net==26.11.0` on a machine that can reach it):

| Platform | Wheel file name ends with | Oldest system |
| --- | --- | --- |
| Windows 64-bit | `py3-none-win_amd64.whl` | — |
| Linux x64 (glibc) | `py3-none-manylinux_2_29_x86_64.whl` | glibc 2.29 (Ubuntu 20.04, Debian 11, RHEL 9) |
| macOS Apple Silicon (M-series) | `py3-none-macosx_13_0_arm64.whl` | macOS 13 |
| macOS Intel | `py3-none-macosx_13_0_x86_64.whl` | macOS 13 |

The file names state the oldest system each wheel runs on, so pip 20.3 or newer refuses an older one up front instead of installing a runtime that cannot start. On RHEL 8 and its rebuilds (glibc 2.28), pip finds no 26.12 wheel and installs 26.5.0, the last release tagged for them.

Put both wheels into one folder, for example `wheels`, and install from it without contacting PyPI:

{{< tabs "install-from-wheel">}}
{{< tab "Windows (64-bit)" >}}
```ps
py -m pip install --no-index --find-links ./wheels groupdocs-comparison-net
```
{{< /tab >}}
{{< tab "Linux (glibc)" >}}
```bash
python3 -m pip install --no-index --find-links ./wheels groupdocs-comparison-net
```
{{< /tab >}}
{{< tab "macOS" >}}
```bash
python3 -m pip install --no-index --find-links ./wheels groupdocs-comparison-net
```
{{< /tab >}}
{{< /tabs >}}

The Windows wheel of 26.12.0, for example, is `groupdocs_comparison_net-26.12.0-py3-none-win_amd64.whl`. Installing the product wheel alone, without `groupdocs_shared_net`, makes pip look for the shared package on PyPI.

## Native dependencies (Linux and macOS)

On Windows the wheel is self-contained.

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

The same formats need `libgdiplus` on macOS:

```bash
brew install mono-libgdiplus
```

## Verify the installation

After installing, confirm that the package imports cleanly:

```bash
python -c "from groupdocs.comparison import Comparer; print('OK')"
```

If this prints `OK`, you are ready to compare your first document — head to the [Quick start guide]({{< ref "comparison/python-net/getting-started/quick-start-guide" >}}).
