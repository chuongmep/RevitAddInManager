
# Revit Add-in Manager
![Revit API](https://img.shields.io/badge/Revit%20API%202027-blue.svg) ![Platform](https://img.shields.io/badge/platform-Windows-lightgray.svg) [![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

![ReSharper](https://img.shields.io/badge/ReSharper-2023-yellow) ![Rider](https://img.shields.io/badge/Rider-2023-yellow) ![Visual Studio 2022](https://img.shields.io/badge/Visual_Studio_2022-yellow) ![.NET Framework](https://img.shields.io/badge/.NET_8.0-yellow)

[![Publish](../../actions/workflows/Workflow.yml/badge.svg)](../../actions)
[![Github All Releases](https://img.shields.io/github/downloads/chuongmep/revitaddinmanager/total?color=blue&label=Download)]()
[![HitCount](https://hits.dwyl.com/chuongmep/revitaddinmanager.svg?style=flat-square)](http://hits.dwyl.com/chuongmep/revitaddinmanager)
<a href="https://twitter.com/intent/follow?screen_name=chuongmep">
<img src="https://img.shields.io/twitter/follow/chuongmep?style=social&logo=twitter"
alt="follow on Twitter"></a>

![](pic/RevitAddinManager.png)

## 💖 Support This Project

If you like this project and want to support its development, please consider making a donation. Your contributions will help us continue to improve and maintain the project.

<p align="center">
  <a href="https://donate.stripe.com/8wM4i89xI6s74Uw003">
    <img src="https://img.shields.io/badge/Donate-Stripe-blue?style=for-the-badge&logo=stripe" alt="Donate with Stripe" />
  </a>
</p>


## 📋 Summary

![](pic/Addin.png)

Usually, when developing and debugging an addin with RevitAPI, user has to close & re-open Revit each time he/she modifies the addin code and wants to re-compile. But with Add-In Manager, user can modify and run the addin directly without closing & re-opening Revit again and again. With current technology, you can use Hot Reload to speed it up.But try this project it will be faster with any Addin.


The product will be expanded in the future in process to support mutiple platform : 

- [x] [Revit Add-In Manager](https://github.com/chuongmep/RevitAddInManager)

- [x] [Navis Add-In Manager](https://github.com/chuongmep/NavisAddInManager)

- [x] [Cad Add-In Manager](https://github.com/chuongmep/CadAddInManager)

- [x] More...


### 📦 Some feature include:

- Add-in tester(use Debug and Trace to test your add-in)
- Add-in manager
    - AddInManagerFaceless
    - AddInManagerManual
    - AddInManagerReadOnly
    - Application
- Startup manager
- Bip Checker - Check Built-in Parameter of the Element
- Bip Compare - Compare Built-in Parameter of two Element
- **Debug / Trace** : Support Show result use [Debug](https://docs.microsoft.com/en-us/dotnet/api/system.diagnostics.debug?view=net-6.0) or [Trace](https://docs.microsoft.com/en-us/dotnet/api/system.diagnostics.trace?view=net-6.0) to show result in Revit
- Quick create `.addin` and load to `Revit`
- Clear Cache saved in temp folder
- Quick remove an Add-in not used in working process
- No depend on any library from outside **RevitAPI**.
- A newbie can create new Add-in in a few minutes and easily explore Revit API.

![](pic/LearningCurve.png)

- <kbd>F5</kbd> - Load fresh plugin don't need load again.
- <kbd>F1</kbd> - Go link open source report some error,bug or feature request.
- <kbd>Delete</kbd> - Quick remove by use right click or use from keyboard.
- <kbd>Crt + MouseWheel</kbd> - Zoom in/out by use mouse wheel in command plugin.
- <kbd>Arrow Up</kbd> - Move from TreeView to search.
- <kbd>Arrow Down</kbd> - Move from search to TreeView.
- <kbd>Esc</kbd> - Quick Close Add-in Manager.
- <kbd>Enter</kbd> - Quick Run Execute a command selected in Add-in Manager.
- <kbd>Alt + T</kbd> - Change theme Default, Dark, Light.
## 📭 Add-In Manager

![](pic/AddinManager.gif)

### Command

- [x] AddInManagerManual
- [x] AddInManagerFaceless
- [x] AddInManagerReadOnly
- [x] Bip Checker
- [x] Bip Compare
### Application

- [x] Preview
- [x] Save And Load Application .Addin

### Startup

- [x] Show info all add-in installed in computer include all Add-in from Autodesk.
- [x] Enable or Disable Add-in.

![](pic/AddinManagerStartup.png)

### Trace/Debug

- [x] Show/Hide result inside **Dockpanel Revit**.
- [x] Show Result history inside **Revit Addin Manager**.
- [x] Clear Result.
- [X] Show Result by color.

![](pic/debug-trace.png)


---

## ⚙️ Installation

Please follow last release at section [Release](https://github.com/chuongmep/RevitAddInManager/releases/latest)

### Version support : From Revit 2019 to Revit 2027.

---

## ⌨️Guideline

- Quick Example to Execute a Command : 
``` cs
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
[Transaction(TransactionMode.Manual)]
public class TestCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        //Code Something 
        return Result.Succeeded;
    }
}
```
- Quick Example to **Debug** or **Trace** result output :

```cs
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
[Transaction(TransactionMode.Manual)]
public class TraceWriteLine : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        //Trace or Debug Something
        Debug.Write($"Message output");
        Debug.WriteLine($"Message output");
        Trace.Write($"Message output");
        Trace.WriteLine($"Message output");
        return Result.Succeeded;
    }
}
```
You can visit to wiki and read document or access by this [link](https://github.com/chuongmep/RevitAddInManager/wiki).

Some topic common:
- [How to install Add In Manager](https://github.com/chuongmep/RevitAddInManager/wiki/How-to-install-AddinManager)
- [How to Uninstall Add In Manager](https://github.com/chuongmep/RevitAddInManager/wiki/How-to-Uninstall-AddinManager)
- [How To Use Add In Manager](https://github.com/chuongmep/RevitAddInManager/wiki/How-To-Use-Add-In-Manager)
- [How To Use Bip Checker](https://github.com/chuongmep/RevitElementBipChecker)
- [How To Use Compare Parameter Element](https://github.com/chuongmep/RevitAddInManager/wiki/How-to-use-Compare-Parameter-Element)
- [Fix Problem With Installer AddinManager](https://github.com/chuongmep/RevitAddInManager/wiki/Fix-Problem-With-Installer-AddinManager)
- [How To Use Debug Trace Show Output](https://github.com/chuongmep/RevitAddInManager/wiki/How-To-Use-Debug-Trace-Show-Output)

---


---

### 📦 Quick MSI Builder

Turn any loaded add-in into a proper `.msi` installer without leaving Revit. Select an add-in in the
**Load Command** or **Load App** tab and click **Build MSI** (also available from the right click
menu).

The builder fills itself in from the assembly, so a normal package needs no typing at all:

- **Version, Author, Description** are read from the assembly, falling back to `1.0.0` and your
  Windows account name.
- **Add-in entry points** lists every `IExternalCommand` and `IExternalApplication` found in the
  assembly. All commands are ticked by default - untick anything you do not want shipped.
- **Revit versions** is a tick list, so one MSI can install into several Revit releases at once.
- **Icon and background** are optional cosmetics for the installer.
- **Previous release** brings back the settings of any earlier build of the same assembly.

Everything sitting next to the assembly is packaged, subfolders included, so add-ins with their own
dependencies install complete - **build your add-in into a folder of its own**. Revit's own
assemblies (`RevitAPI.dll`, `RevitAPIUI.dll`, ...) are always left out, and `.pdb` files are left
out unless **Include debug symbols** is ticked. **Package contents** shows the file count and size
before you build, and the builder asks first when the package looks too big (over 200 files or
100 MB). The result is written to an `InstallerOutput` folder next to the assembly and installs as:

```
%AppData%\Autodesk\Revit\Addins\<year>\MyAddin.addin
%AppData%\Autodesk\Revit\Addins\<year>\MyAddin\...
```

Each set of ticked Revit versions is its own installer product. Rebuilding with the **same** set
upgrades the installed package in place; a package for **other** versions (say a 2027 build next to
a 2025-2026 one) installs beside it. Avoid overlapping sets such as 2025-2026 and then 2025-2027:
both would own the 2025 folder and uninstalling either removes it. The builder warns you when that
happens.

The WiX Toolset is bundled with the add-in, so nothing else has to be installed. Build output is
logged to `%AppData%\RevitAddinManager\QuickMsiBuilder\logs`, reachable from the **Open log** button.

### 🧺 Practical Example

Please visit to [Example](./Test/Sample) to keep learning and explore more about Revit API.

## ✒️ Author

Originally implemented by Autodesk with platform **Windows Forms** and now it maintain by [ChuongHo](https://github.com/chuongmep) with platform **WPF** and add more feature to fit with the progressive development of modern technology. His focus is to work smarter and achieve the most effective practices to enhance data utilization and digital collaboration among AEC parties.

---

## 📄 License

This sample is licensed under the terms of the [MIT License](http://opensource.org/licenses/MIT). Please see the [License](License.md) file for full details.

Credit to [icons8.com](https://icons8.com) for the Revit Add-in Manager icons.

© 2010 Autodesk, Inc.  All rights reserved. All use of this Software is subject to the terms and conditions of the Autodesk End User License Agreement accepted upon installation of this Software and/or packaged with the Software.

---

## 🍚 Contribute

**Add-In Manager** is an open-source project and would be nothing without its community. You can make suggestions or track and submit bugs via Github [issues](https://docs.github.com/en/issues/tracking-your-work-with-issues/creating-an-issue). You can submit your own code to the **Add-In Manager** project via a Github [pull request](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/about-pull-requests).

Many Thanks all contributors for this repository. Feel free to contribute!
Please refer to the [CONTRIBUTING](CONTRIBUTING.md) for details.

Many Thanks : 
- [Roman](https://github.com/Nice3point)
- [Ricaun](https://github.com/ricaun)
- [Hy Lam](https://github.com/sapiens-code)


<a href = "https://github.com/chuongmep/RevitAddInManager/graphs/contributors">
  <img src = "https://contrib.rocks/image?repo=chuongmep/RevitAddInManager"/>
</a>

---

## 🎁 Sponsors

![](pic/jetbrains.png)

Thanks for providing a free All product IDE for this project.

---

## 🖇️ Learning Resources

- [Revit Developer Center](https://www.autodesk.com/developer-network/platform-technologies/revit)
- [Revit SDK Sample](https://github.com/jeremytammik/RevitSdkSamples)
- [Revit API Docs](https://www.revitapidocs.com/)
- [The Building Coder](https://thebuildingcoder.typepad.com/)

## 📌 Open Resource Recommend

I suggest you some of these projects, hope you will like it.

- [RevitLookup](https://github.com/jeremytammik/RevitLookup)

- [RevitLookupWpf](https://github.com/weianweigan/RevitLookupWpf)

- [RevitDBExplorer](https://github.com/NeVeSpl/RevitDBExplorer)

- [bim-net-interactive](https://github.com/jowsy/bim-net-interactive)

- [Revit.ScriptCS](https://github.com/sridharbaldava/Revit.ScriptCS)

- [Revit.TestRunner](https://github.com/geberit/Revit.TestRunner)

- [Revit.Async](https://github.com/KennanChan/Revit.Async)

- [pyRevit](https://github.com/eirannejad/pyRevit)

- [Bowerbird](https://github.com/ara3d/bowerbird)

## Star History

[![Star History Chart](https://api.star-history.com/chart?repos=chuongmep/RevitAddInManager&type=date&legend=top-left)](https://www.star-history.com/?type=date&repos=chuongmep%2FRevitAddInManager)