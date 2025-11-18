Instructions

FOR TASK 1:

Please create database with name CatTree on local db, or change the connection string from appsettings accordingly.

Next step to apply migration with:

dotnet ef database update -> cli command (install globally if not already)

Lastly
dotnet build
&
dotnet run

*/ After the result for both ef and sql proc, I would have preferred going with SQL Proc when dataset is singificantly greater more than 10k records, Ef would have extremely slow down
in larger dataset. For smaller dataset ef can be applied.


FOR TASK 2:

Simply check on console after dotnet run
