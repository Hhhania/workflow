## Continuous Integration

Workflow **Build .NET project** (`.github/workflows/build.yml`) uruchamia się automatycznie przy zdarzeniach:
- `workflow_dispatch` (ręczne uruchomienie z poziomu GitHub Actions),
- `push` na gałąź `main` (z pominięciem zmian wyłącznie w plikach `**.md`),
- `pull_request` targetujących gałąź `main` (z pominięciem zmian wyłącznie w plikach `**.md`).

### Środowisko i projekty
- **Wersja .NET:** `10.0.x`
- **Projekty:** `src/MyApp/MyApp.csproj` (klasa `Calculator`) oraz `tests/MyApp.Tests/MyApp.Tests.csproj` (testy jednostkowe xUnit)

### Kontrole i etapy pipeline'u
- **Formatowanie (`format`):** weryfikacja stylu kodu poleceniem `dotnet format --verify-no-changes` dla projektów `.csproj`.
- **Budowanie (`build`):** przywrócenie zależności i kompilacja projektu w konfiguracji `Release`.
- **Testy (`test`, po `build`):** uruchomienie testów xUnit z generowaniem raportu TRX (`./TestResults/test-results.trx`).
- **Współbieżność (`concurrency`):** grupowanie po `${{ github.workflow }}-${{ github.ref }}` z `cancel-in-progress: true`, aby anulować starsze uruchomienia przy nowym pushu.
- **Ochrona gałęzi (`main`):** ruleset wymagający zaliczenia status checks przed mergowaniem PR.

### Artefakty i logi
- **Artefakt wyników testów:** wysyłany z warunkiem `if: always()` (również przy błędach testów) pod nazwą `test-results-${{ github.sha }}` ze ścieżki `./TestResults` i czasem retencji **7 dni**.
- **Gdzie czytać logi i raporty:** pełne logi wykonania każdego joba i kroku znajdują się w zakładce **Actions** -> wybrane uruchomienie workflow, a raport TRX można pobrać z sekcji **Artifacts** na podsumowaniu danego uruchomienia.