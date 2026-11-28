# Milestones summary
___
## M0: Upgrading the .Net version

How to properly upgrade the .Net version of an entire solution with projects already created and packages installed.
### What I learned
The .Net version of the projects is ruled by the .csproj files of each of them, and can be manually changed, however it requires an overall change in all the solution's projects. The first step is upgrading my systems SDK so I can properly upgrade them, doing this in the CLI proved to be easier, though that could be a personal preference. After upgrading .csproj and the Docker file of each project, I could find the exact version of the packages by running dotnet package search 'packageName'  --exact-match, this proved to be successful. Cleaning the solution of build files and rebuilding each project worked perfectly.

### What I'd do differently

I would not waste time trying to search an automatic version match of the necessary packages to upgrade nor try to upgrade the package version by hand in the csproj file, changing the framework version directly in the csproj is fine, but it does not work as well with packages, It's better to search the correct version and upgrade manually in the CLI, less margin for error and faster.