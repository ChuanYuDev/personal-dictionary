# Architecture
## UI
### Design
- 390 * 844

    ![](../images/ui_design.png)

### Home page
- `>` -> Chevron_right
- Disable Create button when the dictionary is creating, and enable it after creating or encountering errors
- There is a maximum length for the dictionary name displayed on the Home page (TO DO)

- Search is case-insensitive (TO DO)
- Leave some extra space at the bottom of the list, even when the user scrolls all the way to the bottom, the last entry can still scroll above the button (TO DO)

### Home page -- Entry cards
- Browse all the entries with pagination (TO DO)
- Making the entire card clickable so that clicking anywhere on the card opens Entry Details, rather than making only the term clickable (TO DO)
- Entry cards order is based on last edited time for version 1 (TO DO)
- Use middle dot `&middot` (TO DO)

### Manage dictionary
- The modal dialog should have a backdrop (TO DO)

- Disconnect/ open/ create modal dialog (TO DO)

- Display the full dictionary name on the Manage Dictionary page (TO DO)
    - Place the pencil icon at the far right of the last line of the dictionary name (TO DO)

### Create Entry
- Add existing entries (TO DO)
    - Search is case-insensitive and only search for exactly same entry

- The error is shown under each input (TO DO)

### Entry form
- Term
    - Only `Sentence` to change `input` to `textarea`

- Category
    - `Word`
    - `Phrase`
    - `Sentence`

- Part of speech
    - Only `Word`

- Pronunciation
    - `Word`
    - `Phrase`

- Meaning
- Notes
Design Sentence category UI
Remove pronunciation

### Entry details
- Use middle dot `&middot` (TO DO)

- The error is shown under each input (TO DO)

### Update Entry
- Add a light top border to the delete section (`border-top`) (TO DO)

- Delete modal dialog (TO DO)

## Workflow
### `DictionariesController`
- Download
    - Get `dbId` from `DictionaryContext`
    - If `dbId` is empty, return bad request
    - Create backup stream, get result
    - If result is successful, return a file
    - If result is failed, return dictionary not found

### `EntriesController` 
- CreateAsync
    - Get `dbId` from `DictionaryContext`
    - If `dbId` is empty, return bad request
    - Create the entry, get result
    - If result is successful, return 201 created
    - If result is failed, return dictionary not found

## Features
### Pipeline
- Pipeline

    ![](../images/pipeline.png)

### Dictionary state
- We use the singleton `DictionaryService` to store `dictionaryState` signal, therefore we only retore `dictionaryState` when we reload the application

- Use signals for variables which are related to UI change

    ```ts
    dictionaryState = signal<DictionaryState | null>(null);
    ```

### Load the home page
- Retore `dictionaryState` when we reload the application
    - If `localStorage` contains `dbId` and `dbName`, set `dictionaryState` when `AppComponent` is initiated

- If `dictionaryState` is not `null`, ask the backend whether the corresponding working database based on `dbId` still exists (TO DO)
    - If the database doesn't exist (status = 404), clear the stale `dbId` and `dbName` from `localStorage` and reset the `dictionaryState`

    - **Because we have dictionary not found error in the home page entries list and other places, there might be no need to have this feature**


- Based on current `dictionaryState`, load the corresponding page

### Recover the home page query string
- We have some search options in the home page and navigate to other page
    - When we come back to the home page, we need to recover the search options

- Save the query string in the session storage
- When we initialize the home page
    - If there is not query string, we get the query string stored in the session storage

    - Otherwise, we remain the query string

### Home page
- No `dbId`
- `DictionaryState` is `null`
- Open / Create / Connect
- `DictionaryState` is not `null`
- Load metadata

### Connect dictionary
- If there is `db-id` header, interceptor does nothing
- Add input `dbId` to header and send request to `connect` endpoint
- If there is not error, store dictionary state
- Otherwise, display errors in the dialog

### Disconnect Dictionary
- Remove `localStorage`
- Set `dictionaryState` as `null`
- Do not manipulate the corresponding backend database and wait for TTL module to clean it up

### Connection string
- The connection string depends on `DbId`

- Extract `dbId` from Http header when handling requests related to entries (TO DO)

### Search conditions
- Conditions
    - `Term`, `ExactMatch`
    - Modified time order: `ModifiedAt` in descending order
    - Term order: order by `Term`, `CategoryId`, `PartOfSpeech`, `Id`

- `Term` Search rules
    - If `Term` is `null`, `Term = ""`
    - If `ExactMatch == true`, search entries with `Term` exactly equal to `Term`
    - Else, search entries with `Term` which contains `Term`

- Order rules
    - If `Term == "" && ExactMath != true && IsFavorite != true && Category is null`, sort by modified time order
    - Else, Sort them in Term order

### Error handling -- Backend
- Unexpected exception: Use a global exception handler to log and use `/api/error` to send `ProblemDetails` response
- Exception exception: use `Result` pattern

### Error handling -- Frontend 
- Handle cases where the backend server is unavailable
- Handle expected failures
- Handle unexpected server errors

- Use shared `extractErrorMessages` function to handle connection error, validation errors, expected and unexpected errors
    - `extractErrors(err: HttpErrorResponse): string[] | null`

    - If `status` is 0, connection error, return `["Unable to connect to the server, please try again later"]`

    - Validation error
    - Expected and unexpected errors 

    - Unexpected error response

### E2E testing
- Create Dictionary > Add Entry > Edit Entry > Download Dictionary
- Open Dictionary > Entries restored

- Playwright?

### Log with timestamp
- `appsettings.json`

    ```json
    {
        "Logging": {
            "LogLevel": {
                "Default": "Information",
                "Microsoft.AspNetCore": "Warning"
            },
            "Console": {
                "FormatterName": "simple",
                "FormatterOptions": {
                    "TimestampFormat": "yyyy-MM-dd HH:mm:ss ",
                    "UseUtcTimestamp": true
                }
            }
        }
    }
    ```

### Miscellaneous
- Directly save dictionary name in SQLite database

    ```
    The connected dictionary: dictionary name
    ```

- How do we know there are changes before the database is downloaded (TO DO)

    ```ts
    localStorage.setItem('hasUndownloadedChanges', 'true');
    ```

### Constants
- `dbId` key in the window local storage: `db-id`
- `dbId` key in the request header: `db-id`
- Total count key in the response header: `total-count`

### Existing entries
- `term` with `id`
- Create 
    - Existing entries in the dictionary

- Update
    - Existing entries with the same `term` but excluding the term with `id`
    - However, the `id` may not be in the existing entries because we can change term
    - Check if `entryIndex >= 0`

### Cancellation token
- https://andrewlock.net/using-cancellationtokens-in-asp-net-core-mvc-controllers/

- https://stackoverflow.com/questions/50329618/should-i-always-add-cancellationtoken-to-my-controller-actions

- We should not always add Cancellation token to controllers

- **Should we add??**

- Add to `BlobClient.UploadAsync` and `BlobClient.DownloadToAsync`??

## Dictionaries backup
### Automatic dictionary backup 
- Backup process
    - Generate SQLite backup
    - Use `FileOptions.DeleteOnClose` to delete the backup when uploaded
    - Upload to Azure storage

- Automatic backup
    - Single app service instance, single background service worker

    - Every time the dictionary is modified, the background service will schedule the backup process based on `DbId`

### Automatic recovery
- When the dictionary with `DbId` doesn’t exist in the temporary directory, recover it from azure storage

- Use a lock to avoid multiple devices to download the same dictionary
    - Use `BlobClient.DownloadToAsync` method
    - Download to the `Databases` directory as `{dbId}.db.partial`

    - When the download is finished, rename as `{dbId}.db`

### Backup process with status
- Backup process
    - Generate SQLite backup
    - Read Revision
    - Upload to Azure storage
    - Update LastSavedRevision

### Multiple backup workers with DbId semaphore

## Create a new dictionary
### Workflow
- Create a dictionary and download it to local

    Frontend | Backend
    -|-
    Create a dictionary request |
    ||Generate `dbId` 
    ||Create SQLite database
    ||Send `dbId` and `dbName` to Frontend
    Save `dbId` and `dbName` in the browser local storage and `dictionaryState`|

### `DictionaryDbManager`
- Backend
- Logging (TO DO, create dictionary log?)

### Error handling -- Backend
- Unexpected exception: `PersonalDictionary` folder doesn't exist
    - Return 500 response

### Error handling -- Frontend
- Status = 0, server unavailable > "Unable to connect to the server. Please try again."
- Status = 500, server error > "Unable to create the dictionary. Please try again."
- Other statuses > "An unexpected error occurred. Please connect the administer."

### Tests -- Backend
- A small number of integration tests often provide more value for this kind of application than a large number of heavily mocked unit tests
    - They catch problems involving SQLite, EF Core migrations, routing, dependency injection, middleware, and the actual HTTP pipeline—things that isolated unit tests often cannot detect

- `DictionaryService` unit test
    - `CreateAsync_ShouldCreateDictionaryWithDefaultName`

- `DictionaryDbManager` class integration test
    - `CreateAsync_ShouldCreateValidDictionaryDatabase`
    - SQLite database is created
    - Category and Metadata table are created and their data are correct

- Create dictionary API integration test
    - `Create_ShouldReturnCreatedDictionary`
    - `POST /api/dictionaries/create` returns 200 OK
    - The response body can be deserialized into `DictionaryDto`
    - `dbId` is a valid non-empty Guid
    - `dbName` is "Untitled Dictionary"
    - The database file corresponding to the returned `dbId` exists

- Create dictionary API integration errors test
    - `Create_Returns500InternalServerErrorWithProblemDetails_WhenUnexpectedExceptionOccurs`
    - Create database failure > 500 ProblemDetails
    - `POST /api/dictionaries/create` returns 500 Internal Server Error
    - The response error can be deserialized into `ProblemDetails`
    - `statusCode` is `StatusCodes.Status500InternalServerError`
    - `title` is `"An unexpected error occurred."`

### Tests -- Backend -- Case A
- Someone changes:

    ```cs
    private const string DefaultName = "Untitled Dictionary";
    ```

- to:

    ```cs
    "Dictionary"
    ```

- Your test: `CreateAsync_ShouldCreateDictionaryWithDefaultName` will fail

- This test has value because it verifies an actual business requirement: a newly created dictionary should have the expected default name

### Tests -- Backend -- Case B
- Someone removes:

    ```cs
    await dictionaryDbContext.Database.MigrateAsync();
    ```

- Your real SQLite integration test will fail

- This test has value because it verifies that creating a dictionary actually creates a usable database with the required schema
    - A mocked unit test could easily miss this problem

### Tests -- Backend -- Case C
- Someone removes:

    ```cs
    dictionaryDbContext.Metadata.Add(...);
    ```

- The integration test will fail

- This test has value because the application expects a newly created dictionary to contain its initial metadata
    - The test verifies the observable result in the database rather than merely checking whether `Add()` was called

### Tests -- Backend -- Case D
- Someone changes the controller route from:

    ```cs
    [HttpPost("create")]
    ```

- to:

    ```cs
    [HttpGet("create")]
    ```

- A controller unit test may not notice this, because it usually calls the controller method directly
    - But an API integration test that sends: `POST /api/dictionaries/create` will fail

- This test has value because it verifies the real HTTP contract between your Angular frontend and ASP.NET Core backend, including routing and the HTTP method

### Tests -- Backend -- Case E
- Someone changes the `DictionaryService` constructor or its dependency configuration in a way that breaks dependency injection

- For example:

    ```cs
    public DictionaryService(...)
    ```
    - can no longer be constructed by ASP.NET Core DI

- A unit test that manually creates the controller or service may not notice the problem
    - An API integration test will fail when ASP.NET Core tries to build or resolve the real application dependencies

-  This test has value because it verifies that the application is actually wired together correctly

### Tests -- Frontend
- `extractErrorMessages()` unit test

- `DictionaryService.create()` unit test
    - `it ('should create the service')`

    - `it ('should issue a POST request to create a dictionary')`
        - Get result

            ```
            {
                dbId: '...',
                name: 'Untitled Dictionary'
            }
            ```

        - Confirm `dictionaryState` is updated
        - Confirm `window.localStorage.setItem` is invoked with the arguments

    - `it ('should not update the dictionary state when the creation fails')`
        - Confirm `dictionaryState` not updated
        - Confirm `window.localStorage.setItem` is not invoked

- `CreateDictionaryComponent` unit test
    - `it('should disable the button and show Creating... when a dictionary is being created')`
        - Button disabled / `Creating...` displayed

    - `it('should emit created output and reset the button when creation succeeds')`
        - Click Create > DictionaryService.create()
        - Success - emit `created`

    - `it('should set errors, reset the button, and not emit created output when creation fails')`
        
        ```ts
        dictionaryService.create.and.returnValue(
            throwError(() => new HttpErrorResponse({
                status: 500
            }))
        );
        ```

## Download a dictionary
### Workflow
- Download a dictionary to local

    Frontend | Backend
    -|-
    Download a dictionary request |
    ||Send db with `DbId` to Frontend
    Allow users to save the database|

### Implementations
- `DictionaryDbManager` creates SQLite backup to include `-wal` latest data
    - Return the backup path

    ```
    PersonalDictionary/
    ├── Databases/
    │   ├── {dbId}.db
    │   └── ...
    └── Backups/
        ├── {dbId}-{guid}.db
        └── ...
    ```

- Extract `dbId` from Http header using middleware
    - Design an interface with `get` method only and an implementation to which we write the actual value

    - Except for the middleware, we use `IDictionaryContext` to get `dbId` to prevent from accidentally overwriting the value of it

    ```cs
    public interface IDictionaryContext
    {
        Guid? DbId { get; }
    }

    public sealed class DictionaryContext : IDictionaryContext
    {
        public Guid? DbId { get; set; }
    }
    ```

    ```cs
    builder.Services.AddScoped<DictionaryContext>();

    builder.Services.AddScoped<IDictionaryContext>(
        sp => sp.GetRequiredService<DictionaryContext>());
    ```

    - If we register `DictionaryContext` like this
        - We have the interface only, and we have to put `set` method to it in order to write a value

    ```cs
    builder.Services.AddScoped<IDictionaryContext, DictionaryContext>();
    ```

- `DictionariesController` return file
    - If the `DbId` is invalid, the middleware simply doesn’t assign it
        - Then the controller detects that there is no valid DbId and returns the corresponding error, such as “DbId is missing or invalid,” using `ProblemDetails`
    
    - No need to expose `Content-Disposition` header, because the filename is already stored in frontend `DictionaryState()`

- Http interceptor

- `DictionaryService`

- `DownloadDictionaryComponent`
    - If an error occurs, extract the error and display it
    - Get the filename from `DictionaryState()`

### Error handling -- Backend
- Expected failure: Dictionary with `dbId` doesn't exist
    - Result pattern

- For expected failure like `dbId` is missing or the database doesn't exist, there is no need to log them because they belongs to normal workflow

### Tests -- Backend
- `DictionaryDbManager` Integration test
    - `CreateBackup_ShouldCreateValidBackup`

- `DictionaryService` unit test
    - `Download_ShouldReturnBackupStream`

    - `Download_ShouldDeleteBackup_WhenStreamIsDisposed`

- `DictionariesController` Integration test
    - `Download_ShouldDownloadDictionary_WhenDictionaryWithDbIdExists`
        - Create `dbId`
        - Create a dictionary
        - `HttpRequestMessage` with `dbId` header
        - Send the request to the test server
        - `ResponseHeadersRead`
        - Assert Content-type media type is `application/vnd.sqlite3`
        - Create a stream from response
        - Save the content into a file
        - Read the file to check if Metadata and Category are correct
        - Delete files
    
    - Filename assertion?? (TO DO)

        ```cs
        Assert.Equal("attachment; filename=dictionary.db", httpResponseMessage.Content.Headers.ContentDisposition?.ToString());
        ```

### Tests -- Frontend
- `DictionaryService`
    - Test if the response body is blob

        ```ts
        expect(httpResponse.body).toBe(blob);
        ```

    - If these two blobs are not the same object, use following conditions
    - Test if the received value is an instance of blob
    - Test if the received value has the same size as expected blob

        ```ts
        expect(response.body).toBeInstanceOf(Blob);
        expect(response.body?.size).toBe(blob.size);
        ```

- `DownloadDictionaryComponent`
    - Because `extractErrorMessage` is an async function, even we use `await fixture.whenStable()`, when we use `blob` as an error of `HttpErrorResponse`, the test always failed

    ```ts
    it('should log error, set errors, and reset the button when download fails', async () => {
        const errorBlob = new Blob([JSON.stringify({
            detail: "test detail"
        })]);
        
        mockDictionaryService.download.and.returnValue(throwError(() => new HttpErrorResponse({status: 500, error: errorBlob})));
        
        spyOn(console, "error");
        
        // Act
        buttonElement.click();
        
        // Assert
        await fixture.whenStable();
        fixture.detectChanges();
        
        expect(console.error).toHaveBeenCalledWith("Failed to download the dictionary", "error response: ", jasmine.anything());
        
        expect(component.isDownloading()).toBeFalse();
        expect(buttonElement.disabled).toBeFalse();
        
        expect(component.errors()).toEqual(["test detail"]);
    });
    ```

    - **We change the error as object instead of blob, but is there a reasonable way to test blob error response??**

    - Maybe useful
    1. https://jasmine.github.io/tutorials/async

## Open a dictionary  (TO DO)
### Workflow
- Open a dictionary

    Frontend | Backend
    -|-
    Send SQLite database to Backend|
    ||Generate `DbId` 
    ||Send `dbId` and `dbName` to Frontend
    Save `dbId` and `dbName` in the browser local storage and `dictionaryState`|

### Implementations
- Users upload a SQLite database to backend
- Copy it as a working copy and move to the working directory
- Apply migration at runtime to working copy

### Error handling -- Backend 
- Expected failure: the file is not a valid SQLite database
    - Throw `SqliteException`

- Expected failure: Metadata is missing 

## Entry
### `EntryRepository` (TO DO)
- Get entries based on `DbId`
- Create entries based on `DbId`
- Update entries based on `DbId`
- Delete entries based on `DbId`

### Update entries
- Create `isFavorite` writable signal
- Set its value when `ngOnInit` is executed
- Two-way binding with `isFavorite` in `FavoriteComponent` 
- When save changes, update `EntryCreateDto.isFavorite` with `isFavorite`

### `EntrySummaryDto` `EntryDetailsDto` `Category` property
- Because `EntryCreationDto` has `CategoryId` property, the frontend form group must have `categoryId` field
    - In order to update entries, `EntryDetailsDto` has got to have `CategoryId` property to patch the form

- `EntrySummaryDto` has
    - `CategoryName` (for entry card component checking)

- `EntryDetailsDto` has
    - `CategoryId` (for form patch)
    - `CategoryName` (for entry details component checking)

## Search
### Load search Url
- Read Url
- If `pageString` is valid, set `page`
- Else set `page` 1
- Http request
- Get `totalCount`
- Calculate `pageCount`
- If `page` > `pageCount`, set `page` as `pageCount`
- Http request

### Search
- Search
- `page` set 1
- Http request

### Pagination
- Validate `page`
- Http request

## TTL (time to live) cleanup (TO DO)
### TTL
- Get the database last accessed time, cleanup the database that is idle for 24 hours

### Cold start
- App cold start -> CleanupExpiredDatabases() -> start API -> BackgroundService cleans up temporary dictionary periodically

## Progress
### Phases (TO DO)
- Phase 1: Implement the dictionary lifecycle with the real frontend and backend

- Phase 2: Build the Entry UI using dummy data

- Phase 3: Implement the Entry API with EF Core

- Phase 4: Replace the dummy `EntryService` with HTTP calls

## SQLite
### Category
- Schema
    - Id
    - Name

- Insert "Word", "Phrase" directly

### Entry
- Schema
    - Id
    - Term
    - Pronunciation
    - PartOfSpeech
    - Meaning
    - Notes
    - IsFavorite
    - CategoryId
    - CreatedAt

- The relationship between `Category` and `Entry` is one-to-many, therefore `Category` is the principal entity, `Entry` is the dependent entity

### Metadata
- Schema
    - Id
    - Name
    - CreatedAt

## User system (TO DO)
### Central metadata (`TemporaryDictionaries`)
- Schema
    - DbId
    - OwnerUserId
    - TemporaryPath
    - ExpiresAt

## Production
### Deployment
- Remove disconnect dictionary button?
- Version specification
- Production log level

## Verson 2
### Add category
- Add CRUD category operations

### Sort Entry Card

### Filename
- Backend sanitizes the filename before downloading

### Log
- Log event id?

### Test
- Add WAL-specific test when downloading a dictionary?
- `DictionaryDbManager` test, add a new entry into the database during `CreateBackup` and `SaveAsync` arrange stage?

## Major bugs
### Cannot download dictionary when deployed to Azure
- https://github.com/ChuanYuDev/personal-dictionary/issues/69

- Refer to https://github.com/dotnet/efcore/issues/26369?utm_source=chatgpt.com

- Because SQLite connections are now pooled since Microsoft.Data.Sqlite 6.0, even we dispose `SqliteConnection`, there are still file handles connecting to the database

- Fix: turn off SQLite connection pooling with `Pooling=False` in connection strings

- This problem is also because the operating system is Windows, when there are connections, the access is denied

- Fix: considering the price and the above problem, we migrate our App services from Windows to Linux
    - Downloading function works as expected when using original codes

### VSTest error
- Refer to https://github.com/ChuanYuDev/personal-dictionary/issues/71

- We use `pool.vmImage: windows-latest` and check `initialize job > Runner Image`, the image is `windows-2025-vs2026` 

    ![](../images/vstest_error.png)

- `VSTest@2` searches up to Visual Studio 2022 (17.x)
    - The range [17.0, 18.0) excludes Visual Studio 2026 (18.x)

- Fix: Use `VSTest@3`

- However, even we use Visual Studio 2026, the same problems occur, the access by process is denied

- Fix: Use Linux instead of Windows

## To do
### To do
- 后端优先测这些：
    - Open dictionary 对合法 / 非法 SQLite 文件的处理
    - Entry CRUD
    - expected error 是否返回正确 status / ProblemDetails
    - 重要的数据持久化行为