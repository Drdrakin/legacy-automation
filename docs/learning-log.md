# Milestones summary
___
## M0: Upgrading the .NET version

How to properly upgrade the .NET version of an entire solution with projects already created and packages installed.
### What I learned
The .NET version of the projects is ruled by the .csproj files of each of them, and can be manually changed, however it requires an overall change in all the solution's projects. The first step is upgrading my systems SDK so I can properly upgrade them, doing this in the CLI proved to be easier, though that could be a personal preference. After upgrading .csproj and the Docker file of each project, I could find the exact version of the packages by running dotnet package search 'packageName'  --exact-match, this proved to be successful. Cleaning the solution of build files and rebuilding each project worked perfectly.

### What I would do differently

I would not waste time trying to search an automatic version match of the necessary packages to upgrade nor try to upgrade the package version by hand in the csproj file, changing the framework version directly in the csproj is fine, but it does not work as well with packages, It's better to search the correct version and upgrade manually in the CLI, less margin for error and faster.

## M1: Make the endpoint work

Map the first endpoint with .NET 10 and OpenAPI
### What I learned

How to correctly map endpoints in .Net10 with dependency injection, this step proved to be simple and not significantly different from the version I'm used to work with. Per item validation proved to be better than making fields required when I'm handling batch of items in an endpoint. Also, a Created() return of an endpoint, that is, a 201, needs a GET endpoint to indicate where you can fetch the resource, not the same POST endpoint that was just used, I changed it to an Ok()/200 response. 

Also changed the ExternalId property type from an int to a string since the website Ids could be a mix between letters and numbers, and the model should reflect the real data, not the other way around.

### What I would do differently

Setting up Rider's IDE .http file with env variables from the get to, since it enabled me much easier debugging, and I bet it will pay off in the future of this project.

## M2: Worker makes Http calls

### What I learned

In .NET 10.0 an HttpClass instance acts as a collection of settings that should be reused through the lifetime of an application for all http calls. The reason the documentation explicitly orients it to be used with *the life of an application* is because the same instance pools connections together and reuses them across requests. 

This pooling has several implications in practice: First and foremost, It makes subsequential http requests faster for both the client and server since the TCP and TLS handshake process has already happened on the first call and is kept alive by default, and instead of created again, It is simply pulled from the connection pool mentioned before. So, for the sake of the argument let's say that the TCP and TLS handshake costs 50ms each, that means a 100ms if the client simply uses the right pattern.

Also everytime an instance is Diposed, the TCP connection closes and keeps the client port on a TIME_WAIT, on my fedora linux system, this TIME_WAIT is 60 seconds of the port sleeping, and with a total of 28.000 logical ports on the overall system, it brings a hard limit: 460 new connections por seconds is the limitation while not pooling connections. Even though that is a lot of ports, I have worked in systems with enough workers in a server making http requests that far surpassed this number, thankfully they pooled connections :)

As a bonus, the IHttpClientFactory interface handles of the weaknesses of the HttpClient, which is a lack of automatic DNS refreshing.

I opted for a design where the worker and API has their own objects, since I don't want their projects to share references or depend on each other to run and be deployed.

### What I would do differently

For starters, I would seriously trust the native methods for client HTTP and application/lifetime scopes, since those helped a lot and their setup proved to be intuitive and simple, much more than a standalone implementation which is what I'm used to do in older frameworks...

