# Portfolio — project guide

Personal portfolio website for Tage Pennström with three sections: **About me**, **CV**, and the **courses of the BSc in Computer Science**.

- Repo: https://github.com/tagepennstrom/portfolio (public)
- Live site: https://tagepennstrom.github.io/portfolio/

## Stack
- Blazor WebAssembly, .NET 8, C# (`net8.0`). The site is static, so it can be hosted on GitHub Pages.
- Hand-written CSS in `src/Portfolio/wwwroot/css/app.css`, with light and dark themes through `prefers-color-scheme`. No Bootstrap and no CSS frameworks.
- No JavaScript beyond the Blazor runtime unless it's clearly needed.

## Content
- **All site content lives in `src/Portfolio/wwwroot/data/profile.json`.** Pages never hard-code personal content.
- Values marked `[PLACEHOLDER]` are waiting for the user's real data. Replace them when the user supplies details, and never invent facts about the user.
- `Models/Profile.cs` holds C# records that match the JSON (camelCase in JSON, PascalCase in C#). If you add a field, update both.
- CV PDF: put it at `src/Portfolio/wwwroot/cv.pdf` and set `"cvPdf": "cv.pdf"`. The Download button appears automatically.

## Structure (`src/Portfolio/`)
- `Program.cs`: DI setup (`HttpClient`, `ProfileService`)
- `Services/ProfileService.cs`: loads `data/profile.json` once and caches it
- `Components/ProfileView.razor`: wrapper that loads the profile and handles loading and error states. Each page uses `<ProfileView Context="p">`
- `Components/Timeline.razor`: education and experience timeline
- `Pages/`: `Home.razor` (`/`), `About.razor` (`/about`), `Cv.razor` (`/cv`), `Courses.razor` (`/courses`, with search, category filter, grouping by year and credit totals)
- `Layout/`: `MainLayout.razor` (header and footer), `NavMenu.razor` (responsive nav)

## Conventions
- **Links must be relative** (`href="cv"`, not `href="/cv"`). The site is served under `/portfolio/` on GitHub Pages.
- Keep the build at 0 warnings and 0 errors.

## Commands
```sh
dotnet build                               # build
dotnet run --project src/Portfolio         # run locally (URL is printed in the console)
dotnet publish src/Portfolio -c Release    # production build
```

## Workflow (always)
- After each change, run `dotnet build` and then **commit and push to `main`**. Use one focused commit per change with a clear message.
- Every push to `main` triggers `.github/workflows/deploy.yml`, which publishes the site to GitHub Pages. Check the run with `gh run watch`.

## Deployment notes
- The workflow rewrites `<base href="/">` to `/portfolio/` in the published `index.html`.
- It copies `index.html` to `404.html` so deep links such as `/portfolio/cv` load the app.
- It adds `.nojekyll` so GitHub Pages serves the `_framework/` folder.
- Pages is configured with source "GitHub Actions" (`build_type=workflow`).
