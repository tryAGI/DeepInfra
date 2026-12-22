#nullable enable

using System.CommandLine;

namespace DeepInfra.CLI.Commands;

internal sealed record SandboxNetworkInOptionSet(
    Option<global::DeepInfra.SandboxNetworkMode> Mode,
                     Option<global::System.Collections.Generic.IList<string>?> Allow)
{
    public static SandboxNetworkInOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new SandboxNetworkInOptionSet(
                        Mode: new Option<global::DeepInfra.SandboxNetworkMode>($"--{normalizedPrefix}mode")
                {
                    Description = @"What the sandbox reaches: `public` is the internet, `allowlist` is the hosts in `allow` and DNS, `blocked` is nothing.",
                    Required = true,
                },
                Allow: new Option<global::System.Collections.Generic.IList<string>?>($"--{normalizedPrefix}allow")
                {
                    Description = @"The hosts an `allowlist` rule reaches. For now it must be exactly [""api.deepinfra.com""]; other modes take no list.",
                }
        );
    }
}