# ProblemReportRuntime.cs comments
Source: src/ModManager/ProblemReportRuntime.cs

## L20 `var folder = app.IsolatedData`
The auto test keeps its report in its own data folder and opens no Explorer window.

## L74 `return DiagnosticsExport.SystemPage(app, app.rootPath);`
The game's own list of system and display details, the same text its diagnostics export writes.
