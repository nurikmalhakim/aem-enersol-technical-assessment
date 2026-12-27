# Nur Ikmal Hakim Bin Noordin - AEM Energy Solution – Technical Assessment

## How to Run
1. Apply database migrations:
- Open powershell and run
   `dotnet ef database update`

2. Type `dotnet run` on the powershell 
- (The first run, the record will be inserted)
- (The second run, the existing record with matching Id will be updated)

3. To test schema resilience
- Comment the code in line 12 and uncomment the code in Program.cs line 14.
- Then run `dotnet run` again on the powershell.
(It confirm the app completes without throwing errors when keys are missing or extra keys are added.)

4. Run Part 2 SQL Query:
- Open Part2-SQL Query.sql in SSMS.
- Connect to (localdb)\MSSQLLocalDB using Windows Authentication.
- Select AemEnersolDb and execute the query to retrieve the last updated well for each platform.

## Time Spent

Total hours: ~1 hour

Breakdown:

Environment, Visual Studio & SQL Server LocalDB setup: ~20 mins

API inspection via Swagger & Bearer token testing: ~10 mins

EF Core Code First models, migrations & upsert logic (developed with the help of an AI platform): ~20 mins

Testing GetPlatformWellDummy resilience, Part 2 SQL query & documentation: ~10 mins
