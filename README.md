# SftTree/OCX Samples

C#, VB.NET and C++/MFC sample projects for **SftTree/OCX 8.0**, an ActiveX tree control with multiple columns (a tree grid) for Windows Forms applications on the .NET Framework and .NET 10, and for C++/MFC.

![SftTree/OCX with its parts labeled: row and column headers, tree lines, item and cell images, a splitter bar, column footers and merged cells](images/sfttree-ocx.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftTree%20OCX%208%200?ProductId=3131)** · **[Documentation](https://softelvdm.com/Documentation/SftTree%20OCX%208%200)**

## What SftTree/OCX does

- Hierarchical items in multiple columns, with fixed or variable item height and multi-line cell text with word wrap
- Column headers and footers, row headers, resizable and reorderable columns, sort indicators, cell merging and a splitter bar
- Single and multiple selection, sorting, cell editing with Windows controls, and built-in or OLE drag and drop
- Virtual mode for flat lists, and content windows for complete control over cell contents
- Colors, fonts and images for each cell, GDI+ images (PNG, alpha-blended) and flyby highlighting
- Dark mode through the `DarkMode` property (`darkSftTreeAuto` follows the Windows light/dark setting, the default is `darkSftTreeOff`), Windows High Contrast, Per-Monitor v2 DPI, and UI Automation for screen readers
- Hosted in .NET Framework and .NET 10 (or later) Windows Forms applications, in C++/MFC and in other ActiveX control containers, on Windows 10 and Windows 11
- Applications you build with SftTree/OCX ship royalty-free, with only the redistributable files

## Samples

| Sample | C# | VB.NET | C++ | Shows |
| --- | --- | --- | --- | --- |
| BookTable | [Visual Studio - CSharp/BookTable](Visual%20Studio%20-%20CSharp/BookTable) | [Visual Studio - VB.NET/BookTable](Visual%20Studio%20-%20VB.NET/BookTable) | [VC++/BookTable](VC++/BookTable) | Sorting, column reordering, column header clicks, context menus, expand/collapse buttons and plus/minus graphics |
| CellEditing | [Visual Studio - CSharp/CellEditing](Visual%20Studio%20-%20CSharp/CellEditing) | [Visual Studio - VB.NET/CellEditing](Visual%20Studio%20-%20VB.NET/CellEditing) | [VC++/CellEditing](VC++/CellEditing) | Cell editing with edit controls and combo boxes, cell navigation, uneditable cells and a check box cell image |
| CellEditingII | [Visual Studio - CSharp/CellEditingII](Visual%20Studio%20-%20CSharp/CellEditingII) | [Visual Studio - VB.NET/CellEditingII](Visual%20Studio%20-%20VB.NET/CellEditingII) | [VC++/CellEditingII](VC++/CellEditingII) | Cell editing with ActiveX controls |
| ContentWindows | [Visual Studio - CSharp/ContentWindows](Visual%20Studio%20-%20CSharp/ContentWindows) | [Visual Studio - VB.NET/ContentWindows](Visual%20Studio%20-%20VB.NET/ContentWindows) | [VC++/ContentWindows](VC++/ContentWindows) | Content windows with Windows Media Player, Internet Explorer controls and forms |
| DragDrop | [Visual Studio - CSharp/DragDrop](Visual%20Studio%20-%20CSharp/DragDrop) | [Visual Studio - VB.NET/DragDrop](Visual%20Studio%20-%20VB.NET/DragDrop) | [VC++/DragDrop](VC++/DragDrop) | Drag and drop |
| Email | [Visual Studio - CSharp/Email](Visual%20Studio%20-%20CSharp/Email) | [Visual Studio - VB.NET/Email](Visual%20Studio%20-%20VB.NET/Email) | [VC++/Email](VC++/Email) | A splitter bar, cell merging, cell images, sorting and column reordering |
| ListFont | [Visual Studio - CSharp/ListFont](Visual%20Studio%20-%20CSharp/ListFont) | [Visual Studio - VB.NET/ListFont](Visual%20Studio%20-%20VB.NET/ListFont) | [VC++/ListFont](VC++/ListFont) | Cell fonts |
| Pictures | [Visual Studio - CSharp/Pictures](Visual%20Studio%20-%20CSharp/Pictures) | [Visual Studio - VB.NET/Pictures](Visual%20Studio%20-%20VB.NET/Pictures) | [VC++/Pictures](VC++/Pictures) | Bitmaps, images, image lists, check boxes, radio buttons, color samples, progress bars and more |
| Pictures (.NET 10) | [Visual Studio - CSharp .NET 10/Pictures](Visual%20Studio%20-%20CSharp%20.NET%2010/Pictures) | — | — | The Pictures sample in a .NET 10 Windows Forms application |
| Speed | — | — | [VC++/Speed](VC++/Speed) | The performance when adding and deleting large numbers of items |
| Virtual | [Visual Studio - CSharp/Virtual](Visual%20Studio%20-%20CSharp/Virtual) | [Visual Studio - VB.NET/Virtual](Visual%20Studio%20-%20VB.NET/Virtual) | [VC++/Virtual](VC++/Virtual) | Virtual mode with cell editing |

The documentation's [Samples](https://softelvdm.com/Documentation/SftTree%20OCX%208%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftTree/OCX from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftTree%20OCX%208%200?ProductId=3131); the free trial works. Setup installs the product in `C:\Program Files (x86)\Softelvdm\SftTree OCX 8.0`, where the sample projects look for it, and registers the ActiveX control.
2. Open a sample's `.sln` file in Visual Studio 2019 or later and run it.

The C# and VB.NET samples are .NET Framework 4.8 projects. They reference the control's type library, which Setup registers, and `Softelvdm.OCXHelperV2.dll` in the product's `Redist` folder. The .NET 10 sample builds for x64 only, with Visual Studio or MSBuild rather than `dotnet build`, and needs a Visual Studio version that supports .NET 10.

The C++ samples are MFC dialog applications that build 32-bit (Win32) and 64-bit (x64) applications. They include `SftDarkMode.h` from the `Softelvdm\DLLControl` folder that Setup installs next to the product folder, and use the Visual Studio 2019 (v142) toolset, which later versions of Visual Studio can retarget.

If the product is installed in another folder, set the `SftTreeOCXDir` environment variable to that folder, or change the default in `Directory.Build.props`.

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftTree/OCX documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftTree/OCX itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
