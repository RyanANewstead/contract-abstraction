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

Following the first run and migrations, you will need to create an account. 
1. From the login, click the link to Register a New Account
2. Enter your details and click Register
3. Go to your email to find the Verification link and select it
4. Login, you are now an Admin
5. Go to Setup > Admin Settings and enter the following:
Application Name: Contract Abstraction
Company Name: ReadyTech
Company Website: https://readytech.io
Recommended: Update SMTP details
Sender Name: ReadyTech
Sender Email: (match SMTP details configured)
Enable Registration: unchecked (unless you want to create other users)
Use Organisations: checked
Active Item Background Color: #26d07c
Active Item Background Hover Color: #6244bb
Item Text Color: white
OpenAI Key: (fetch this from a OpenAI platform administrator)

6. Now go to Setup > Org Settings
7. Click the "Ready Contracts" tab
8. Enter your Ready Contracts API credentials
API: https://<tenant>.openwindows.com.au
ClientID:
Secret:

9. Go to Setup > menus
10. Click Create
11. Enter the following:
Menu Name: Contracts
Menu URL: /Contracts
Order: 20
Menu Icon: fas fa-file-contract

12. You can delete the menus listed and keep:
Contracts
Dashboard

## Test it out!
Go to Contracts from the menu, click Create, follow the steps.

## The nuts and bolts
This prototype is somewhat sloppy, it is doing a very basic process of the following:
1. Extracting PDF text of contract using PdfExtractor
2. Running a hardcoded prompt to run a chat completion with OpenAI. There is a system prompt and the user prompt is passing the PDF text. The "smarts" are in the response_format where the controlled properties used to store data in this app database are defined. The AI will always return responses in this controlled format, but there is variation in how it generates values (or not) for each property.
3. There appears to be code which is removing the AI documents (a method used in Ask AI) but I don't believe this is in use here given we aren't using vector stores.


## Common Commands

Running app from terminal

    dotnet watch run --project AskAI.WebApp

Adding a migration from terminal

    dotnet ef migrations add <MigrationName> --project AskAI.DAL --startup-project AskAI.WebApp
