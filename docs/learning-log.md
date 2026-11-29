# Milestones summary
___
## M0: Upgrading the .NET version

How to properly upgrade the .NET version of an entire solution with projects already created and packages installed.
### What I learned
The .NET version of the projects is ruled by the .csproj files of each of them, and can be manually changed, however it requires an overall change in all the solution's projects. The first step is upgrading my systems SDK so I can properly upgrade them, doing this in the CLI proved to be easier, though that could be a personal preference. After upgrading .csproj and the Docker file of each project, I could find the exact version of the packages by running dotnet package search 'packageName'  --exact-match, this proved to be successful. Cleaning the solution of build files and rebuilding each project worked perfectly.

### What I'd do differently

I would not waste time trying to search an automatic version match of the necessary packages to upgrade nor try to upgrade the package version by hand in the csproj file, changing the framework version directly in the csproj is fine, but it does not work as well with packages, It's better to search the correct version and upgrade manually in the CLI, less margin for error and faster.

## M1: Make the endpoint work

Map the first endpoint with .NET 10 and OpenAPI
### What I learned

How to correctly map endpoints in .Net10 with dependency injection, this step proved to be simple and not significantly different from the version I'm used to work with. Per item validation proved to be better than making fields required when I'm handling batch of items in an endpoint. Also, a Created() return of an endpoint, that is, a 201, needs a GET endpoint to indicate where you can fetch the resource, not the same POST endpoint that was just used, I changed it to an Ok()/200 response. 

Also changed the ExternalId property type from an int to a string since the website Ids could be a mix between letters and numbers, and the model should reflect the real data, not the other way around.

### What I would do differently

Setting up Rider's IDE .http file with env variables from the get to, since it enabled me much easier debugging, and I bet it will pay off in the future of this project.