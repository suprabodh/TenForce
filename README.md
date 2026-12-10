# TenForce Test and Taste – Solar System console application

Extension of the TenForce starter project. The application reads planets and moons from the
[Solar System OpenData API](https://api.le-systeme-solaire.net/en/) and writes three lists to the
console and to CSV files:

1. Planets and their moons
2. Moons and their mass
3. **New:** planets with at least one moon, and the average temperature of their moons

## Requirements

- .NET 8 SDK
- A free API key from <https://api.le-systeme-solaire.net/generatekey.html>

## Set the API key

The key is never stored in the code or in the repository. Use one of the options below.

**Option 1 – environment variable (recommended)**

```bash
# Git Bash / Linux / macOS
export SOLAR_SYSTEM_API_KEY="your-key"

# PowerShell
$env:SOLAR_SYSTEM_API_KEY = "your-key"

# Command Prompt
set SOLAR_SYSTEM_API_KEY=your-key
```

**Option 2 – local settings file**

Copy `Test-Taste-Console-Application/appsettings.Local.example.json` to
`Test-Taste-Console-Application/appsettings.Local.json` and paste your key. This file is in `.gitignore`.

If both are set, the environment variable is used. Without a key, the application stops with a message
explaining how to set it.

## Run

```bash
dotnet run --project Test-Taste-Console-Application
```

CSV files are written to the `FileOutput` folder in the working directory.

## Test

```bash
dotnet run --project Test-Taste-Console-Application.Tests
```

The tests use a fake API (sample responses in the API's format), so they need no network and no key.

## Changes and why

### Build

- `Program.cs` did not compile (`$""...""` in `Debug.WriteLine`). Fixed.
- .NET 5 is out of support. The project now targets .NET 8 (LTS) with updated packages.
- The duplicate `.sln` inside the project folder was removed.

### API interface

- **API key (Bearer).** Since API v2.0.0 every request needs `Authorization: Bearer <key>`.
  `ApiKeyProvider` reads the key from the environment variable or the git-ignored settings file, and
  `HttpClientService` adds it to the HttpClient's default headers, so every request carries it.
- **Clear errors.** Before, a failed request returned an empty list, so a wrong key showed
  "No planets found." `HttpClientService.GetContent` now raises a readable error
  (401 = invalid key, 429 = rate limit, other status codes, API not reachable).
- **Fewer requests.** `PlanetService` requested every moon separately (about 290 requests), and did that
  for every list that needed planets. Moons now come from one request (`MoonService`) and are linked to
  their planet by the id at the end of each moon's link. A moon missing from that list is still requested
  on its own. Planets and moons are loaded once per run and reused.
- **Queries checked against the API's OpenAPI spec.**
  - The field is `semimajorAxis`, not `semiMajorAxis`.
  - Moons are selected with `bodyType,eq,Moon` instead of `aroundPlanet,gt,null`. The API ignores *all*
    filters when one is invalid, so `MoonService` also checks the body type itself.
  - The moon query now asks for `avgTemp` (it asked for `massValue` twice).

### Domain model

- **`Moon.AverageTemperature`** (Kelvin, the API's unit). The API returns `0` when it has no measurement
  for a moon. 0 K is absolute zero, not a real average temperature, so it is stored as `null` (unknown).
  Counting those zeros would pull every planet's average towards absolute zero.
- **`Planet.AverageMoonTemperature`** replaces `AverageMoonGravity`, which always returned `0.0f`.
  It averages only moons with a known temperature, and is `null` when no moon has one, so the output
  shows "no data" instead of a wrong number.
- **`Planet.TotalMoonsWithKnownTemperature`** is shown next to the average ("2 of 3"), so the reader
  can see how many moons the average is based on.
- `SemiMajorAxis` is now a `double`; `float` rounded the 9-digit values.

### Output

- The temperature list shows only planets with at least one moon, as the requirement asks, in K and °C.
- All three lists are also written as CSV files (the file names were already defined in `PathName`).
- Progress steps are shown: "Loading data...", "Writing data to the console...", "Writing data to files...".
- Console and file output errors are handled separately. A failure sets a non-zero exit code.

## Git

- `main`: starter project, then the merged work.
- `TenForce-SU`: the work, in separate commits.
