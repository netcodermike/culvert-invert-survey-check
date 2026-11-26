# Culvert Invert Survey Check

Recalculate signed slopes from culvert survey notes and flag recorded slopes that disagree with the entered elevations and run.

![Sample run from Culvert Invert Survey Check](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Use metres for inlet and outlet elevations and the positive horizontal run. The calculated slope is 100 times (inlet minus outlet) divided by run. Compare calculated minus recorded slope to the tolerance in percentage points. A discrepancy exactly at either tolerance boundary is accepted. Survey IDs are case-insensitive and must be unique.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.
