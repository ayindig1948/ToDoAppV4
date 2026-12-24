# ToDoVar4Lb

A to-do list API: ASP.NET Core minimal API (`TodoApi`), Dapper data access (`Dataibrary`) and a SQL Server database (`ToDoDB`).

## AI task suggestions (optional)

`POST /api/ai/tasks/suggest` uses Claude to break a goal down into tasks. It only returns suggestions;
save the ones you want with `POST /api/tasks`. `GET /api/ai/status` tells a client whether the feature is on.

It is off by default. To turn it on for local development, run this in the `TodoApi` folder:

```
dotnet user-secrets set "AI:Enabled" "true"
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

On a server, set the environment variables `AI__Enabled=true` and `ANTHROPIC_API_KEY`.
Don't put the key in `appsettings.json`.

| Setting | Default | Meaning |
|---|---|---|
| `AI:Enabled` | `false` | Turns the feature on |
| `AI:ApiKey` | none | Optional alternative to `ANTHROPIC_API_KEY`, for user secrets |
| `AI:Model` | `claude-opus-5-6` | Claude model to use |
| `AI:RequestsPerMinute` | `10` | Limit shared by all callers of this server |

Good to know:

- Each request is billed to your Anthropic account. The API has no sign-in, so the limit above is the only
  thing that stops callers from running up costs. Add authentication before exposing it publicly.
- Only the text of the goal is sent to Anthropic, not worker names or saved tasks.
