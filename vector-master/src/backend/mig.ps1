param (
    [parameter(Mandatory=$true)]
    [String]$migrationName
)

$defaultContextName = 'DefaultContext'
$projectWithMigration = 'MeisterSoft.Vector.Infrastructure'
$pathToLaunchSettings = 'MeisterSoft.Vector.Api\Properties\launchSettings.json'

$launchSettings = Get-Content $pathToLaunchSettings | Out-String | ConvertFrom-Json
ForEach ($a in $launchSettings.profiles.LOCAL.environmentVariables.PSObject.Properties | select name, value)
{
    $name = $a.name
    $value = $a.value
    Set-Item -Path Env:$name -Value ($value)
}

add-migration $migrationName -Context $defaultContextName -Project $projectWithMigration
