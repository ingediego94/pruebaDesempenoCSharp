# README
- Presented by: Diego Vallejo Zapata
- Doc: 1085310892
- Clan: Hopper | Riwi

## Project
The fictional company TalentoPlus S.A.S. is modernizing its Human Resources department. Until now, employee information has been managed in Excel files that are shared by email, often containing repeated, outdated, or incomplete data. Whenever someone needs information about an employee, the HR team has to open several files, search for the data manually, and prepare the documents one by one.

Management decided that this situation cannot continue. For this reason, they are requesting the development of a solution that includes a web application and a REST API, both built with ASP.NET Core and connected to a PostgreSQL database, which will centralize and automate employee management.

The administrator must be able to create, edit, list, and delete employees, linking them to a department according to the data in the Excel file you will receive. This CRUD is required.

The Excel file you will receive with this document includes employees with all their information.

Your web application must:

Allow uploading the Excel file

Validate its structure and content

Process it

Register or update employees in the database

The Excel file is the main source of your model. Based on it, you must define your entities, relationships, and internal structure.
## Instructions
How to clone the project:
For cloning this project you must:

1) Copying the link of this repo on GitHub.
2) Open your Terminal or Console (Windows / Linux) in the desire location.
3) Writing on the console "git clone + repo'sUrl" => enter
4) Entering to the folder's project writing its name on the terminal.
5) Executing the project with "rider ." (if you are using Rider) or "code ." (if you prefer using VSCode).
You are ready to watch the entire project on an IDE.

Last but not least, you can execute the project with dotnet run --project -p projCSharp.Api/

## Installing:
Is not mandatory, but it's better to install the next nuggets:

### Project 'projCSharp.Api' has the following package references
```
> AutoMapper                                               12.0.1 
> AutoMapper.Extensions.Microsoft.DependencyInjection      12.0.1
> Microsoft.AspNetCore.Authentication.JwtBearer            9.0.0 
> Microsoft.EntityFrameworkCore.Design                     9.0.0    
> Swashbuckle.AspNetCore                                   9.0.0   
> Swashbuckle.AspNetCore.SwaggerGen                        9.0.0  
> Swashbuckle.AspNetCore.SwaggerUI                         9.0.0
```

### Project 'projCSharp.Application' has the following package references
```
> AutoMapper                                               12.0.1 
> AutoMapper.Extensions.Microsoft.DependencyInjection      12.0.1 
> BCrypt.Net-Next                                          4.0.3 
> Microsoft.Extensions.Configuration                       10.0.0 
> Microsoft.Extensions.Configuration.Abstractions          10.0.0  
> System.IdentityModel.Tokens.Jwt                          8.15.0   

```
### Project 'projCSharp.Domain' has the following package references
```
> Microsoft.EntityFrameworkCore             9.0.0  
> Microsoft.EntityFrameworkCore.Design      9.0.0   
> Pomelo.EntityFrameworkCore.MySql          9.0.0   
```

By terminal, you need to do the next steps:
```
# Install dotnet EF (if you don't have installed EF): 
dotnet tool install --global dotnet-ef 

# Command to do a migration:
dotnet ef migrations add InitialCreate --project projCSharp.Infrastructure/ --startup-project projCSharp.Api/

# Comand to create or update the DB according with the migration:
dotnet ef database update --project projCSharp.Infrastructure/ --startup-project projCSharp.Api/
```

### Special notes:

- Before you start the migration, it is mandatory that you change the password and user in "DefaultConnection" (appsettings.json) with your own credentials of MySql or change/add the appsettings.json inside projCSharp.Api.
- This project is not a minimal Api, forthermore, we it's mandatory to remove openApi from nugets packages, instead of that, we are using: Swashbuckle.AspNetCore
- The secury aspect is managed with JWT (Jason Web Token) according roles.
- There is a folder named "Documentation", inside you will find UML and Use Cases Diagrams, additionally, inside are the screenshoots which are the evidence of the correct use of the application.



## Architecture
This project was developed with a layered architecture DDD (Domain Driven Design). 
This architectures is very used currently due to manage responsabilities in better way because each layer (project) contains specific logic:
- Domain: Contains Entities, Enums, Interfaces for Repositories.
- Infrastructure: Contains all related with database, for instance Data (AppDbContext), Migrations and Repositories.
- Application: Contanins business logic such as DTO's, Services Interfaces and Services.
- Api: Contains Controllers and the Program file (the orchester).


![ER model](Documentation/Images/Diagrams/ER-Diagram.png)

![Use Cases](Documentation/Images/Diagrams/Case Uses-Diagram.png)

## Correct use of this project
Here you can see some screenshoots related with the correct use of this app:


![Test 1](Documentation/Images/Screenshoots/Imagen pegada.png)

![Test 2](Documentation/Images/Screenshoots/Imagen pegada-2.png)

![Test 3](Documentation/Images/Screenshoots/Imagen pegada-3.png)

![Test 4](Documentation/Images/Screenshoots/Imagen pegada-4.png)

![Test 5](Documentation/Images/Screenshoots/Imagen pegada-5.png)

![Test 6](Documentation/Images/Screenshoots/Imagen pegada-6.png)