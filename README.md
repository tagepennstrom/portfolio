# Portfolio

My personal portfolio website, built with C# and Blazor WebAssembly (.NET 8).

**Live:** https://tagepennstrom.github.io/portfolio/

## Sections
- **About me**: bio, interests and contact
- **CV**: education, experience, skills and languages
- **Courses**: every course in my BSc in Computer Science, searchable and filterable

## Editing content
All content is in [`src/Portfolio/wwwroot/data/profile.json`](src/Portfolio/wwwroot/data/profile.json).

## Run locally
```sh
dotnet run --project src/Portfolio
```

Every push to `main` is deployed to GitHub Pages automatically.
