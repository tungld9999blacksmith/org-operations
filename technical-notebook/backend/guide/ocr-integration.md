# OCR — what exists and how to plug in a real engine

**No OCR model is integrated.** The business logic around OCR is complete and depends only on the port `IDocumentOcr`. This page says what is fake and what to do when an engine is chosen (Q-06, Q-15).

## 1. Current state

| `Ocr:Provider` | Adapter | Behaviour | Where |
|---|---|---|---|
| `None` (default) | `UnavailableDocumentOcr` | Every call reports "no engine"; the new hire types the fields (NFR-AI-05); a scanned list of people returns `400` and asks for Excel or CSV | Staging, Production |
| `Fake` | `FakeDocumentOcr` | **Never opens the file.** Returns fixed sample values with a fixed confidence; the full name is taken from the case. `address`, `major`, and `jobTitle` are below the threshold on purpose | Development. The API refuses to start with `Fake` in Production |

Values from the fake adapter say nothing about the quality of OCR. Do not use them to choose the threshold.

## 2. What is already done

| Part | Location | Rule |
|---|---|---|
| Consent before the upload | `Features/UploadDocument` | BR-DOC-01 |
| Threshold: a low value is kept as `ocrValue` but not filled in | `OnboardingDocument.ApplyOcr`, `Onboarding:OcrThreshold` | BR-DOC-02, BR-DOC-11 |
| 15 seconds in the request, then the outbox continues and gives up after 10 minutes | `Common/Documents/DocumentReader`, `DocumentOcrRequested` | NFR-PERF-01, NFR-AI-05 |
| Missing, mismatched, and expired values | `Domain/Documents/DocumentChecker` (rules, no AI) | BR-DOC-04, BR-DOC-08 |
| Identity fields wait for HR Admin | `ConfirmField`, `Accept` | BR-DOC-03, BR-DOC-04 |
| Health certificate and photo never go to OCR | `DocumentCatalog` (`OcrAllowed: false`) | BR-DOC-09 |
| Scanned list of new hires | `Features/ImportProcessPeople` | BR-DOC-02 |

None of this changes when the engine changes.

## 3. Replace the fake adapter

1. Add a class next to the fake one, for example `Platform/HRM.Platform.Infrastructure/Ocr/HttpDocumentOcr.cs`, that implements `IDocumentOcr`.
2. Add its value to `OcrProvider` and its settings (endpoint, timeout) to `OcrOptions`. Read the API key from an environment variable or the secret store; never commit it.
3. Register it in `OcrServiceCollectionExtensions.AddHrmOcr`.
4. Set `Ocr:Provider` for each environment.
5. Keep `FakeDocumentOcr` for automated tests, or delete it together with the value `Fake`.

The adapter must follow these rules:

- Return only the keys in `OcrRequest.FieldKeys` (defined in `DocumentCatalog`). A field that cannot be read has the value `null` or is left out.
- Return dates as `dd/MM/yyyy` and the identity number as 12 digits. Another format becomes a flag for HR Admin.
- Return the confidence as a number from 0 to 1. If the engine uses another scale, convert it in the adapter.
- **Ignore `OcrRequest.Hints`.** The hints exist only for the fake adapter; a real engine that uses them would confirm the expected name instead of reading the document.
- Throw `OcrUnavailableException` when no engine is configured. Throw any other exception for a temporary error: the call is then repeated in the background.
- Respect the `CancellationToken`.
- Do not log field values, file names, or file content.

## 4. Decide before Production

| Topic | Why | Open item |
|---|---|---|
| Which engine, and where it runs | Identity documents may not go to an outside service without a legal basis | Q-15 |
| Threshold | 0.85 is a proposed value; measure it on real documents, by group of fields | Q-06 |
| Encryption of the identity number in the database | It is stored as plain text now | Q-14 |
| Malware scan of uploads | Not implemented; only the size and the file signature are checked | API-ONB-004-Q7 |

## 5. Check the new adapter

1. Run `dotnet test Tests/HRM.UnitTests --filter "FullyQualifiedName~Document"`: the rules around OCR must stay green.
2. Upload a sample of each type in `DocumentCatalog` as a new hire and compare `ocrValue` with the document.
3. Stop the engine and upload again: the answer is `201` with `ocrPending = true`, and after 10 minutes the fields can be typed.
