# Overview
This is a simple prototype to enable a user to extract the content of a contract document after uploading it, options are shown if the user wants to load the data extracted from the contract to an existing contract, or if they want to create a new contract. After processing, the user is shown a preview of the extracted information and when ready they can publish into Ready Contracts. 
This process uses AI to extract the content of the contracts into a structured format. Stores this data within the local database, and then uses the Ready Contracts API to post the data for publishing.

##  Setup

Follow these steps to get going

 1. Pull the repo
 2. Run the following

Running app from terminal

    dotnet watch run --project AskAI.WebApp


## First Run Create Database

On first run the app will check if the database configured within appsettings.json is created already. This is just a test of the connection string so modify it before running if you need alterations.
A UI is presented to populate the relevant settings to create the database, set the server, database name and other connection properties. Tip: these must match your appsettings.json database connection settings.

The Database will now be created and you will be prompted to run the migrations to get the database from empty to fully aligned to the logical schema.

Whenever a new migration is added to the DAL project, on next run the app will prompt to re-run migrations. 

## Common Commands

Running app from terminal

    dotnet watch run --project AskAI.WebApp

Adding a migration from terminal

    dotnet ef migrations add <MigrationName> --project AskAI.DAL --startup-project AskAI.WebApp
