#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace DeepInfra.CLI.Commands;

internal static partial class SandboxesCreateSandboxCommandApiCommand
{
    private static Option<string?> XiApiKey { get; } = new(
        name: @"--xi-api-key")
    {
        Description = @"",
    };

    private static Option<string?> XApiKey { get; } = new(
        name: @"--x-api-key")
    {
        Description = @"",
    };

    private static Option<string?> Plan { get; } = new(
        name: @"--plan")
    {
        Description = @"",
    };

    private static Option<global::System.Collections.Generic.Dictionary<string, string>?> Tags { get; } = new(
        name: @"--tags")
    {
        Description = @"Key/value labels: at most 32 pairs, keys up to 64 bytes, values up to 256 bytes (UTF-8).",
    };

    private static Option<int?> TimeoutSeconds { get; } = new(
        name: @"--timeout-seconds")
    {
        Description = @"",
    };

    private static Option<string?> Image { get; } = new(
        name: @"--image")
    {
        Description = @"Public container image to boot from instead of the default one, as [registry/]repository[:tag][@sha256:digest]; registries: docker.io, gcr.io, ghcr.io, mcr.microsoft.com, nvcr.io, public.ecr.aws, quay.io. It is pinned at create to the digest of its linux/amd64 manifest, which must be at most 4 GiB compressed, 20 GB unpacked and 127 layers, and must provide /bin/sh (busybox is enough). Commands run as root; its ENTRYPOINT and CMD are not run.",
    };
    private static readonly SandboxNetworkInOptionSet NetworkOptions = SandboxNetworkInOptionSet.Create(@"network");
      private static Option<string?> Input { get; } = new(@"--input")
      {
          Description = "Load request JSON from a file path, '-' for stdin, or an inline JSON object/array string.",
      };

      private static Option<string?> RequestJson { get; } = new(@"--request-json")
      {
          Description = "Request body as JSON.",
          Hidden = true,
      };

      private static Option<string?> RequestFile { get; } = new(@"--request-file")
      {
          Description = "Path to a JSON request file, or '-' for stdin.",
          Hidden = true,
      };

                    private static string FormatResponse(ParseResult parseResult, global::DeepInfra.SandboxCreateOut value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
                    {
                        string? text = null;
                        CustomizeResponseText(parseResult, value, ref text);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            return text;
                        }

                        var hints = new Dictionary<string, CliFormatHint>(StringComparer.OrdinalIgnoreCase)
                        {
                        };
                        CustomizeResponseFormatHints(hints);
                        return CliRuntime.FormatHumanReadable(value, context, truncateLongStrings, hints);
                    }

                    static partial void CustomizeResponseText(ParseResult parseResult, global::DeepInfra.SandboxCreateOut value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-sandbox", @"Create Sandbox
Create a new sandbox instance with the given plan and settings. The sandbox starts in CREATING state and transitions to RUNNING asynchronously.");
                        command.Options.Add(XiApiKey);
                        command.Options.Add(XApiKey);
                        command.Options.Add(Plan);
                        command.Options.Add(Tags);
                        command.Options.Add(TimeoutSeconds);
                        command.Options.Add(Image);                        command.Options.Add(NetworkOptions.Mode);
                        command.Options.Add(NetworkOptions.Allow);
          command.Options.Add(Input);
          command.Options.Add(RequestJson);
          command.Options.Add(RequestFile);
          command.Validators.Add(result =>
          {
              var hasInput = result.GetResult(Input) is not null;
              var hasRequestJson = result.GetResult(RequestJson) is not null;
              var hasRequestFile = result.GetResult(RequestFile) is not null;
              var specifiedCount = (hasInput ? 1 : 0) + (hasRequestJson ? 1 : 0) + (hasRequestFile ? 1 : 0);
              if (specifiedCount > 1)
              {
                  result.AddError(@"Specify at most one of --input, --request-json, or --request-file.");
              }
          });

        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::DeepInfra.SandboxCreateIn>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::DeepInfra.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var xiApiKey = parseResult.GetValue(XiApiKey);
                        var xApiKey = parseResult.GetValue(XApiKey);
                        var plan = CliRuntime.WasSpecified(parseResult, Plan) ? parseResult.GetValue(Plan) : (__requestBase is { } __PlanBaseValue ? __PlanBaseValue.Plan : default);
                        var tags = CliRuntime.WasSpecified(parseResult, Tags) ? parseResult.GetValue(Tags) : (__requestBase is { } __TagsBaseValue ? __TagsBaseValue.Tags : default);
                        var timeoutSeconds = CliRuntime.WasSpecified(parseResult, TimeoutSeconds) ? parseResult.GetValue(TimeoutSeconds) : (__requestBase is { } __TimeoutSecondsBaseValue ? __TimeoutSecondsBaseValue.TimeoutSeconds : default);
                        var image = CliRuntime.WasSpecified(parseResult, Image) ? parseResult.GetValue(Image) : (__requestBase is { } __ImageBaseValue ? __ImageBaseValue.Image : default);

                        var __NetworkBase = __requestBase is { } __NetworkBaseValue ? __NetworkBaseValue.Network : default;                        var networkMode = parseResult.GetValue(NetworkOptions.Mode);
                        var networkAllow = CliRuntime.WasSpecified(parseResult, NetworkOptions.Allow) ? parseResult.GetValue(NetworkOptions.Allow) : (__NetworkBase is { } __NetworkallowBaseValue ? __NetworkallowBaseValue.Allow : default);
                        var __NetworkSpecified = CliRuntime.WasSpecified(parseResult, NetworkOptions.Mode) || CliRuntime.WasSpecified(parseResult, NetworkOptions.Allow);
                        var network =
                            __NetworkSpecified || __NetworkBase is not null
                                ? new global::DeepInfra.SandboxNetworkIn
                                {
	                                Mode = networkMode!,
                                Allow = networkAllow,

                                }
                                : __NetworkBase;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Sandboxes.CreateSandboxAsync(
                                    xiApiKey: xiApiKey,
                                    xApiKey: xApiKey,
                                    plan: plan,
                                    tags: tags,
                                    timeoutSeconds: timeoutSeconds,
                                    image: image,
                                    network: network,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::DeepInfra.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}