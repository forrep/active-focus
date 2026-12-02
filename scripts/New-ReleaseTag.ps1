$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$projectPath = 'src/ActiveFocus/ActiveFocus.csproj'

git -C $repoRoot diff --quiet HEAD -- $projectPath
if ($LASTEXITCODE -eq 1) {
    throw 'Commit the project file changes before creating a release tag.'
}
if ($LASTEXITCODE -ne 0) {
    throw 'Could not check the project file against HEAD.'
}

$commit = git -C $repoRoot rev-parse --verify HEAD
if ($LASTEXITCODE -ne 0) {
    throw 'Could not resolve the release commit.'
}

$projectXml = git -C $repoRoot show "${commit}:$projectPath"
if ($LASTEXITCODE -ne 0) {
    throw "Could not read $projectPath from the release commit."
}

[xml]$project = $projectXml -join "`n"
$versionNodes = $project.SelectNodes('/Project/PropertyGroup/Version')
if ($versionNodes.Count -ne 1) {
    throw "Expected exactly one <Version> in $projectPath."
}
$version = $versionNodes[0].InnerText.Trim()
if ($version -cnotmatch '\A(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\z') {
    throw "Expected a major.minor.patch release version, got '$version'."
}

$tag = "v$version"
git -C $repoRoot tag --annotate --message "ActiveFocus $version" -- $tag $commit
if ($LASTEXITCODE -ne 0) {
    throw "Could not create tag $tag."
}

$tag
