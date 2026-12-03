# OFilms.GreenGo

OFilms.GreenGo is a .NET library for reading, modifying, and writing GreenGo project configuration files.

## Usage

```csharp
using OFilms.GreenGo.Project;

var project = GreenGoProject.Load("project.gg5");

project.Settings.Description = "Updated project";
project.Save("project-updated.gg5");
```

A project can also be created in memory:

```csharp
var project = new GreenGoProject("My GreenGo project");
project.Save("project.gg5");
```

## Target framework

- .NET 10

## License

This package is licensed under the MIT License.
