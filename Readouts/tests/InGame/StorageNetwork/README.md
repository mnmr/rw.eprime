# Storage Network counts

Storage Network (`arimelon.storagenetwork`) keeps network contents unspawned
inside its storage units, which are neither slot groups nor haul sources. The
probe starts a fresh colony, builds a real network and compares what Readouts
publishes with what the colony holds: network contents alone, next to
stockpiled and scattered stacks, an item the game does not count, rotten food,
and a stack the input station absorbs by itself. Mode `strata` puts networks
on two linked Strata floors and switches combined resources on, off and on.

Build Readouts and the shared 1.7 automation runtime, then `Probe.csproj`:

```powershell
pwsh Readouts/tests/InGame/StorageNetwork/run.ps1 -Mode plain
pwsh Readouts/tests/InGame/StorageNetwork/run.ps1 -Mode strata
```

Evidence is kept in `Readouts/temp/storage-network/<label>-<mode>-<run-id>`.

- Before the fix, 2026-11-29, run `6049fe89ffd24a418391af200afe72c0`: 150 steel
  in the network plus 20 in a stockpile published as 20; a revolver in the
  network as 0. (That run collected storage-only counts, so its scattered-steel
  rows do not apply.)
- Before the fix with Strata, run `236f835173ec4024b6695e347b5b9ba2`: network
  contents published as 0 on both floors.
- After the fix, runs `4703b8b098014d0dbf9d691713f8fc7b` (plain) and
  `42772a4b5a7a416ab1805ef5e9d06078` (strata): all checks pass.

Runtime verification covers 1.7; 1.6 was build-verified.
