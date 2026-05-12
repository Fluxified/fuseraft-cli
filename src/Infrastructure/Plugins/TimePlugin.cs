using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace fuseraft.Infrastructure.Plugins;

/// <summary>
/// Provides a <c>time_sleep</c> tool allowing agents to pause their execution.
/// </summary>
public sealed class TimePlugin
{
    /// <summary>Name under which this plugin is registered in <see cref="PluginRegistry"/>.</summary>
    public const string PluginName = "Time";

    [Description("Pause execution for a specified number of seconds. Useful when waiting for a background service to start before testing it.")]
    public async Task<string> SleepAsync(
        [Description("The number of seconds to sleep (maximum 120).")] int seconds,
        CancellationToken ct = default)
    {
        if (seconds <= 0)
        {
            return "Sleep skipped: seconds must be greater than 0.";
        }

        bool wasCapped = false;
        int originalSeconds = seconds;

        if (seconds > 120)
        {
            seconds = 120;
            wasCapped = true;
        }

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(seconds), ct);
            return wasCapped 
                ? $"Requested sleep of {originalSeconds} seconds exceeded maximum allowed (120s). Slept for 120 seconds instead."
                : $"Slept for {seconds} seconds.";
        }
        catch (TaskCanceledException)
        {
            return "Sleep interrupted by cancellation.";
        }
    }
}
