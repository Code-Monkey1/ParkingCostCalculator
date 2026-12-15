# Parking cost calculator

From the repository root with the .NET 10 SDK, run the console example and the test suite.

```sh
dotnet run --project ParkingCostCalculator.csproj
dotnet test --solution ParkingCostCalculator.slnx
```

The demo prints the expected total and calculated breakdown for all six stays in the problem definition, including the stay that crosses midnight.

## Design

Create a `Calculator` with `TariffSettings.Default` and `Calculator.DefaultRules` or supply custom settings. The settings constructor validates that the windows cover a full UTC day without gaps or overlaps. Omit the early-bird settings to disable the offer.

`Calculate` accepts two `DateTimeOffset` values or two Unix timestamps in seconds. It returns a `Calculation` with a `Total` and itemized `Entries`.

The default rules check the grace period once for the whole stay. For stays over 15 minutes, charging starts at entry. `StaySegmenter` splits the stay at UTC midnight and each window boundary, excluding the exit instant. Each segment rounds up independently to whole increments. The rules then apply window caps, daily caps and the early-bird discount in order, recording each reduction as a negative entry.

## Weekend tariffs and reproducibility

Store weekday and weekend schedules together in an immutable, versioned tariff. At each UTC midnight, select the schedule for the new date so a Friday stay continuing into Saturday uses both schedules. Keep the grace period and early-bird eligibility checks at the stay level.

Save the UTC timestamps, tariff version and calculation engine version with each result. Archive the exact settings and rule implementation for each version. Publish changes as new versions so a historical calculation can be replayed with its original inputs and checked against the saved breakdown.
