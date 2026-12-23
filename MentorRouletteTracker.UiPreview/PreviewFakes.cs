using MentorRouletteTracker.Core.Api;
using MentorRouletteTracker.Core.Models;
using MentorRouletteTracker.Core.Storage;

namespace MentorRouletteTracker;

internal sealed class GameNames(
	IReadOnlyDictionary<uint, string> duties,
	IReadOnlyDictionary<uint, string> jobs)
{
	public string Duty(uint contentFinderConditionId)
	{
		return duties.TryGetValue(contentFinderConditionId, out var name)
			? name
			: $"Unknown duty ({contentFinderConditionId})";
	}

	public string Job(uint classJobId)
	{
		return jobs.TryGetValue(classJobId, out var name)
			? name
			: "Unknown job";
	}
}

internal sealed class PreviewUploader
{
	public bool NeedsReconnect { get; set; }

	public string? Problem { get; set; }

	public bool IsUploading { get; set; }
}

internal sealed class PreviewKeeper
{
	public bool AutoUploading { get; set; } = true;
}

internal sealed class Tracker
{
	public Tracker(
		Configuration config,
		IEnumerable<Run> runs,
		GameNames names,
		PreviewUploader? uploader = null,
		PreviewKeeper? keeper = null,
		bool isDev = false)
	{
		Config = config;
		Log = new RunLog(runs);
		Names = names;
		Uploader = uploader ?? new PreviewUploader();
		Keeper = keeper ?? new PreviewKeeper();
		IsDev = isDev;
	}

	public Configuration Config { get; }

	public RunLog Log { get; }

	public PreviewUploader Uploader { get; }

	public PreviewKeeper Keeper { get; }

	public GameNames Names { get; }

	public bool IsDev { get; }

	public bool IsConnected => !string.IsNullOrWhiteSpace(Config.Token);

	public void SaveConfig()
	{
	}

	public void UploadAll()
	{
	}

	public void Retry(Guid id)
	{
	}

	public void Delete(Guid id)
	{
		Log.Delete(id);
	}

	public void DeleteUploaded()
	{
		Log.DeleteUploaded();
	}

	public void DeleteAll()
	{
		Log.DeleteAll();
	}

	public Task<ApiResult<string>> ConnectAsync(string token)
	{
		Config.Token = token;
		Config.Username = "Raha";
		Uploader.NeedsReconnect = false;
		Uploader.Problem = null;
		return Task.FromResult(ApiResult<string>.Ok("Raha"));
	}

	public void Disconnect()
	{
		Config.Token = null;
		Config.Username = null;
		Uploader.NeedsReconnect = false;
		Uploader.Problem = null;
	}
}
