$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$WarningPreference = 'SilentlyContinue'
$utf8 = [Text.UTF8Encoding]::new($false)
[Console]::OutputEncoding = $utf8

function Get-StoreRoutes($store) {
    try {
        Get-NetRoute -PolicyStore $store
    } catch {
        if ($_.CategoryInfo.Category -ne 'ObjectNotFound') {
            throw
        }
    }
}

try {
    $request = ConvertFrom-Json -InputObject $env:DIRECT_ROUTING_REQUEST
    switch ($request.Action) {
        'List' {
            $rows = foreach ($store in 'ActiveStore', 'PersistentStore') {
                Get-StoreRoutes $store | ForEach-Object {
                    [pscustomobject]@{
                        Prefix = $_.DestinationPrefix
                        InterfaceIndex = $_.InterfaceIndex
                        Gateway = $_.NextHop
                        Metric = $_.RouteMetric
                        IsManagedProtocol = ($_.Protocol -eq 'NetMgmt')
                        Store = $store
                    }
                }
            }
            ConvertTo-Json -InputObject @($rows | Where-Object { $null -ne $_ }) -Compress
        }
        'Add' {
            foreach ($entry in $request.Entries) {
                $arguments = @{
                    DestinationPrefix = $entry.Route.Prefix
                    InterfaceIndex = $entry.Route.InterfaceIndex
                    NextHop = $entry.Route.Gateway
                    RouteMetric = $entry.Metric
                }
                if ($entry.ActiveOnly) {
                    $arguments.PolicyStore = 'ActiveStore'
                }
                New-NetRoute @arguments | Out-Null
            }
        }
        'Remove' {
            $stores = @('ActiveStore')
            if (!$request.ActiveOnly) {
                $stores = @('PersistentStore', 'ActiveStore')
            }
            foreach ($store in $stores) {
                $existing = @(Get-StoreRoutes $store | Where-Object {
                    $_.Protocol -eq 'NetMgmt' -and $_.RouteMetric -eq $request.Metric
                })
                foreach ($entry in $request.Entries) {
                    $matches = $existing | Where-Object {
                        $_.DestinationPrefix -eq $entry.Prefix -and
                        $_.InterfaceIndex -eq $entry.InterfaceIndex -and
                        ($_.NextHop -split '%', 2)[0] -eq $entry.Gateway
                    }
                    if ($matches) {
                        Remove-NetRoute -PolicyStore $store -DestinationPrefix $entry.Prefix `
                            -InterfaceIndex $entry.InterfaceIndex -NextHop $matches.NextHop `
                            -Protocol NetMgmt -RouteMetric $request.Metric -Confirm:$false
                    }
                }
            }
        }
        'Check' {
            $different = foreach ($entry in $request.Entries) {
                $ip, $length = $entry.Prefix.Split('/')
                if (($ip.Contains(':') -and $length -ne '128') -or
                    (!$ip.Contains(':') -and $length -ne '32')) {
                    continue
                }
                $best = Find-NetRoute -RemoteIPAddress $ip -ErrorAction SilentlyContinue |
                    Where-Object { $_.PSObject.Properties['DestinationPrefix'] } |
                    Select-Object -First 1
                if ($null -eq $best -or $best.InterfaceIndex -ne $entry.InterfaceIndex) {
                    $entry.Prefix
                }
            }
            ConvertTo-Json -InputObject @($different | Where-Object { $null -ne $_ }) -Compress
        }
        default { throw 'Unknown routing operation.' }
    }
} catch {
    [Console]::Error.WriteLine($_.Exception.Message)
    exit 1
}
