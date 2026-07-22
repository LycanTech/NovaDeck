# CI Pipeline Setup — NovaDeck

Runbook for configuring the Azure DevOps build pipeline for this repo
(`https://dev.azure.com/chikweazinge/NovaDeck`). The repo's C# solution
(`NovaDeck.Core`, `NovaDeck.Web` Blazor app, `NovaDeck.Core.Tests` xUnit
project, .NET 8) is the project being built. Follow the steps in order.

## 1. Self-hosted agent — status: configured and running

Agent `ChikweX` is registered in pool **`ChikwexAgent`** (pool ID 11) and
lives at `C:\azagent` (moved off the Desktop to keep it away from unrelated
personal files). It currently runs as a **foreground process** started via
`run.cmd` — enough to unblock pipeline runs, but it goes offline if that
process is closed or the machine reboots.

To make it durable, finish converting it to a Windows service from an
**elevated** PowerShell/cmd:

```cmd
cd C:\azagent
.\config.cmd remove
.\config.cmd
```

Answer the prompts as before (server URL `https://dev.azure.com/chikweazinge`,
PAT auth — create one under **User Settings → Personal Access Tokens** with
*Agent Pools (Read & manage)* scope, pool `ChikwexAgent`, agent name
`ChikweX`), but this time answer **Y** to "Run agent as service?" and supply
your Windows account password when prompted for the service logon. Then:

```powershell
Get-Service -Name "vstsagent*"
```

should show `Running`, and the pool should show **Online** in Azure DevOps
even after reboot/logout.

*(From-scratch setup on a different machine: Azure DevOps → **Organization
Settings → Agent Pools → Add pool**, then **Agents → New agent** to download
the package, extract it somewhere other than the Desktop, and run
`config.cmd` following the same prompts above.)*

## 2. Create the variable group

1. **Pipelines → Library → + Variable group**.
2. Name it e.g. `NovaDeck-Build-Vars`.
3. Add variables the pipeline needs, at minimum:
   - `buildConfiguration = Release`
   - `dotnetVersion = 8.0.x`
4. Save.

## 3. Lock down `master` with branch policies

**Repos → Branches → master → ⋯ → Branch Policies**:
- **Require a minimum number of reviewers**: on, minimum 1.
- **Automatically included reviewers**: add yourself, mark **Required**.
- (Optional) Check for linked work items / comment resolution.
- Leave **Build Validation** for now — wire it up in step 6, once the
  pipeline exists.

## 4. Add the pipeline YAML on a branch

```bash
git checkout -b feature/add-ci-pipeline
```

Create `azure-pipelines.yml` at the repo root:

```yaml
trigger:
  branches:
    include:
      - master

pr:
  branches:
    include:
      - master

pool:
  name: 'ChikwexAgent'

variables:
  - group: NovaDeck-Build-Vars

steps:
- task: UseDotNet@2
  inputs:
    packageType: 'sdk'
    version: '$(dotnetVersion)'

- task: DotNetCoreCLI@2
  displayName: 'Restore'
  inputs:
    command: 'restore'
    projects: '**/*.csproj'

- task: DotNetCoreCLI@2
  displayName: 'Build'
  inputs:
    command: 'build'
    projects: '**/*.csproj'
    arguments: '--configuration $(buildConfiguration) --no-restore'

- task: DotNetCoreCLI@2
  displayName: 'Test'
  inputs:
    command: 'test'
    projects: '**/*Tests.csproj'
    arguments: '--configuration $(buildConfiguration) --no-build'
```

The `trigger:` block is the CI (push) trigger; the `pr:` block is the
PR-validation trigger — both automatic triggers live in this one file.

```bash
git add azure-pipelines.yml
git commit -m "Add CI pipeline"
git push -u origin feature/add-ci-pipeline
```

## 5. Create the pipeline itself

**Pipelines → New Pipeline → Azure Repos Git → NovaDeck → Existing Azure
Pipelines YAML file → `/azure-pipelines.yml`** → Save. This registers the
pipeline definition; it takes full effect once merged.

## 6. Wire the pipeline into branch policy as required build validation

**Repos → Branches → master → Branch Policies → Build Validation → +**:
- Select the pipeline just created, mark **Required**, trigger = Automatic
  → Save.

## 7. Open the PR and add yourself as required reviewer

1. **Repos → Pull Requests → New Pull Request**, source =
   `feature/add-ci-pipeline`, target = `master`.
2. Under **Reviewers**, add yourself, right-click → **Make required** (on
   top of the policy from step 3).
3. The PR won't complete until the build validation succeeds on the
   self-hosted agent, and the required reviewer approves.

## 8. Approve and merge

- Watch the PR's **Checks** tab — confirm the build actually runs on the
  self-hosted agent (job shows Running, not stuck waiting for an agent).
- Approve the PR (if "disallow requestors from approving their own changes"
  is off, you can approve your own PR — for a stricter setup, enable that
  and get a second reviewer).
- **Complete** the PR to merge into `master`.

## 9. Verify triggers end-to-end

- Push a small change on a new branch, open a second PR → confirm the `pr:`
  trigger fires automatically.
- Merge it → confirm the `trigger:` (CI) build fires automatically on
  `master`.
