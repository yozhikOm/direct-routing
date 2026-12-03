using System.Globalization;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace DirectRouting;

internal sealed class Route
{
    public string Prefix { get; set; } = "";
    public int InterfaceIndex { get; set; }
    public string Gateway { get; set; } = "";

    [ScriptIgnore]
    public (string, int, string) Key => (Prefix, InterfaceIndex, Gateway);
}

internal sealed class RoutingRule
{
    public string Target { get; set; } = "";
    public List<Route> Routes { get; set; } = new();
}

internal sealed class RoutePlan
{
    public string Target { get; }
    public List<Route> Routes { get; } = new();
    public List<string> Unrouted { get; } = new();
    public Dictionary<int, string> InterfaceNames { get; } = new();
    private readonly (IPAddress Address, int Bits)[] destinations;

    private RoutePlan(string target, (IPAddress Address, int Bits)[] destinations)
    {
        Target = target;
        this.destinations = destinations;
    }

    public static RoutePlan Create(string input)
    {
        var target = ParseTarget(input);
        var destinations = target.Destinations ?? Dns.GetHostAddresses(target.Name)
            .Where(IsRoutable)
            .Select(address => (Address: address, Bits: HostBits(address)))
            .Distinct()
            .ToArray();

        if (destinations.Length == 0)
            throw new InvalidOperationException("Для этого имени DNS не вернул маршрутизируемых адресов.");

        return FindGateways(target.Name, destinations);
    }

    public RoutePlan RecheckGateways() => FindGateways(Target, destinations);

    private static RoutePlan FindGateways(string target, (IPAddress Address, int Bits)[] destinations)
    {
        var plan = new RoutePlan(target, destinations);
        var wifi = NetworkInterface.GetAllNetworkInterfaces()
            .Where(adapter => adapter.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 &&
                              adapter.OperationalStatus == OperationalStatus.Up)
            .ToArray();

        foreach (var family in destinations.GroupBy(item => item.Address.AddressFamily))
        {
            var isIpv4 = family.Key == AddressFamily.InterNetwork;
            var component = isIpv4 ? NetworkInterfaceComponent.IPv4 : NetworkInterfaceComponent.IPv6;
            var gateways = new List<(int Index, string Name, IPAddress Address)>();
            foreach (var adapter in wifi.Where(item => item.Supports(component)))
            {
                var properties = adapter.GetIPProperties();
                var index = isIpv4
                    ? properties.GetIPv4Properties()?.Index
                    : properties.GetIPv6Properties()?.Index;
                var gateway = properties.GatewayAddresses.Select(item => item.Address)
                    .FirstOrDefault(address => address.AddressFamily == family.Key && IsGateway(address));

                if (index > 0 && gateway != null)
                    gateways.Add((index.Value, adapter.Name, gateway));
            }

            foreach (var destination in family)
            {
                var prefix = $"{destination.Address}/{destination.Bits}";
                if (gateways.Count == 0)
                {
                    plan.Unrouted.Add(prefix);
                    continue;
                }

                var gateway = gateways.OrderBy(item => item.Index).First();
                plan.InterfaceNames[gateway.Index] = gateway.Name;
                plan.Routes.Add(new Route
                {
                    Prefix = prefix,
                    InterfaceIndex = gateway.Index,
                    Gateway = gateway.Address.ToString().Split('%')[0]
                });
            }
        }

        return plan;
    }

    internal static (string Name, (IPAddress Address, int Bits)[]? Destinations) ParseTarget(string input)
    {
        var value = input.Trim();
        var cidr = value.Split('/');
        if (cidr.Length == 2 && Regex.IsMatch(cidr[1], @"^[0-9]+$") &&
            TryParseAddress(cidr[0], out var network))
        {
            if (!int.TryParse(cidr[1], NumberStyles.None, CultureInfo.InvariantCulture, out var bits) ||
                bits < 1 || bits > HostBits(network))
            {
                throw new FormatException($"Длина префикса должна быть от 1 до {HostBits(network)}.");
            }

            var bytes = network.GetAddressBytes();
            for (var bit = bits; bit < bytes.Length * 8; bit++)
                bytes[bit / 8] &= (byte)~(1 << (7 - bit % 8));

            network = new IPAddress(bytes);
            if (!IsRoutable(network))
                throw new FormatException("Укажите маршрутизируемый IP-адрес сети.");

            return ($"{network}/{bits}", new[] { (network, bits) });
        }

        if (TryParseAddress(value, out var literal))
            return AddressTarget(literal);

        var url = value.Contains("://") ? value : $"https://{value}";
        if (value.Length == 0 || !Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
            uri.UserInfo.Length > 0 || uri.HostNameType == UriHostNameType.Unknown)
        {
            throw new FormatException("Введите адрес сайта, IP-адрес или подсеть в формате CIDR.");
        }

        var host = uri.IdnHost.TrimEnd('.');
        if (TryParseAddress(host, out var address))
            return AddressTarget(address);

        if (uri.HostNameType != UriHostNameType.Dns || !host.Contains('.'))
            throw new FormatException("Введите полное доменное имя сайта.");

        return (host.ToLowerInvariant(), null);
    }

    private static (string, (IPAddress, int)[]) AddressTarget(IPAddress address)
    {
        if (!IsRoutable(address))
            throw new FormatException("Укажите маршрутизируемый IP-адрес.");

        return (address.ToString(), new[] { (address, HostBits(address)) });
    }

    private static bool TryParseAddress(string value, out IPAddress address)
    {
        if (value.IndexOf('%') < 0 && IPAddress.TryParse(value, out var parsed) &&
            (parsed.AddressFamily == AddressFamily.InterNetworkV6 ||
             Regex.IsMatch(value, @"^\d{1,3}(\.\d{1,3}){3}$")))
        {
            address = parsed.IsIPv4MappedToIPv6 ? parsed.MapToIPv4() : parsed;
            return true;
        }

        address = IPAddress.None;
        return false;
    }

    private static int HostBits(IPAddress address) => address.GetAddressBytes().Length * 8;

    private static bool IsGateway(IPAddress address) => !address.Equals(IPAddress.Any) &&
        !address.Equals(IPAddress.IPv6Any);

    private static bool IsRoutable(IPAddress address)
    {
        if (!IsGateway(address) || IPAddress.IsLoopback(address))
            return false;

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
            return !address.IsIPv6LinkLocal && !address.IsIPv6Multicast && !address.IsIPv4MappedToIPv6;

        var bytes = address.GetAddressBytes();
        return bytes[0] > 0 && bytes[0] < 224 && !(bytes[0] == 169 && bytes[1] == 254);
    }
}
