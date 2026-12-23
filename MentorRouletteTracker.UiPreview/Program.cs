using DalamudUiPreview;
using DalamudUiPreview.Shims;
using MentorRouletteTracker;
using MentorRouletteTracker.Core.Models;
using MentorRouletteTracker.Windows;

var duties = new Dictionary<uint, string>
{
	[101] = "The Vault",
	[102] = "The Great Hunt (Extreme)",
	[103] = "The Tower at Paradigm's Breach",
	[104] = "The Dead Ends",
	[105] = "The Praetorium",
	[106] = "Castrum Meridianum",
	[107] = "The Aurum Vale",
	[108] = "The Whorleater (Extreme)",
	[109] = "The Minstrel's Ballad: Thordan's Reign",
};

var jobs = new Dictionary<uint, string>
{
	[19] = "Paladin",
	[21] = "Warrior",
	[24] = "White Mage",
	[28] = "Scholar",
	[33] = "Astrologian",
	[40] = "Sage",
	[42] = "Pictomancer",
};

var names = new GameNames(duties, jobs);

List<Run> PromoRuns() =>
[
	new Run
	{
		Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
		GameContentId = 101,
		GameClassJobId = 40,
		Cleared = true,
		Replacement = false,
		Wipes = 0,
		Deaths = 1,
		DurationSeconds = 985,
		DatePlayed = new DateTime(2026, 4, 18, 21, 15, 0, DateTimeKind.Utc),
		Status = RunStatus.NotUploaded,
	},
	new Run
	{
		Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
		GameContentId = 103,
		GameClassJobId = 24,
		Cleared = true,
		Replacement = true,
		Wipes = 1,
		Deaths = 14,
		DurationSeconds = 2418,
		DatePlayed = new DateTime(2026, 4, 18, 19, 40, 0, DateTimeKind.Utc),
		Status = RunStatus.Uploaded,
		SiteRunId = 9042,
		RunNumber = 1482,
	},
	new Run
	{
		Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
		GameContentId = 102,
		GameClassJobId = 21,
		Cleared = true,
		Replacement = false,
		Wipes = 2,
		Deaths = 6,
		DurationSeconds = 1122,
		DatePlayed = new DateTime(2026, 4, 17, 23, 10, 0, DateTimeKind.Utc),
		Status = RunStatus.Uploaded,
		SiteRunId = 9041,
		RunNumber = 1481,
	},
	new Run
	{
		Id = Guid.Parse("10000000-0000-0000-0000-000000000004"),
		GameContentId = 104,
		GameClassJobId = 42,
		Cleared = true,
		Replacement = false,
		Wipes = 0,
		Deaths = 2,
		DurationSeconds = 1084,
		DatePlayed = new DateTime(2026, 4, 17, 21, 50, 0, DateTimeKind.Utc),
		Status = RunStatus.Uploaded,
		SiteRunId = 9040,
		RunNumber = 1480,
	},
	new Run
	{
		Id = Guid.Parse("10000000-0000-0000-0000-000000000005"),
		GameContentId = 107,
		GameClassJobId = 33,
		Cleared = true,
		Replacement = false,
		Wipes = 1,
		Deaths = 4,
		DurationSeconds = 873,
		DatePlayed = new DateTime(2026, 4, 16, 20, 20, 0, DateTimeKind.Utc),
		Status = RunStatus.Uploaded,
		SiteRunId = 9039,
		RunNumber = 1479,
	},
	new Run
	{
		Id = Guid.Parse("10000000-0000-0000-0000-000000000006"),
		GameContentId = 105,
		GameClassJobId = 19,
		Cleared = true,
		Replacement = false,
		Wipes = 0,
		Deaths = 0,
		DurationSeconds = 1712,
		DatePlayed = new DateTime(2026, 4, 15, 22, 05, 0, DateTimeKind.Utc),
		Status = RunStatus.Uploaded,
		SiteRunId = 9038,
		RunNumber = 1478,
	},
	new Run
	{
		Id = Guid.Parse("10000000-0000-0000-0000-000000000007"),
		GameContentId = 108,
		GameClassJobId = 28,
		Cleared = true,
		Replacement = false,
		Wipes = 3,
		Deaths = 11,
		DurationSeconds = 1364,
		DatePlayed = new DateTime(2026, 4, 14, 21, 30, 0, DateTimeKind.Utc),
		Status = RunStatus.Uploaded,
		SiteRunId = 9037,
		RunNumber = 1477,
	},
	new Run
	{
		Id = Guid.Parse("10000000-0000-0000-0000-000000000008"),
		GameContentId = 106,
		GameClassJobId = 40,
		Cleared = true,
		Replacement = false,
		Wipes = 0,
		Deaths = 1,
		DurationSeconds = 1096,
		DatePlayed = new DateTime(2026, 4, 13, 19, 15, 0, DateTimeKind.Utc),
		Status = RunStatus.Uploaded,
		SiteRunId = 9036,
		RunNumber = 1476,
	},
	new Run
	{
		Id = Guid.Parse("10000000-0000-0000-0000-000000000009"),
		GameContentId = 109,
		GameClassJobId = 21,
		Cleared = false,
		Replacement = true,
		Wipes = 4,
		Deaths = 22,
		DurationSeconds = 2145,
		DatePlayed = new DateTime(2026, 4, 12, 23, 05, 0, DateTimeKind.Utc),
		Status = RunStatus.Uploaded,
		SiteRunId = 9035,
		RunNumber = 1475,
	},
];

List<Run> StressRuns() =>
[
	new Run
	{
		Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
		GameContentId = 109,
		GameClassJobId = 28,
		Cleared = false,
		Replacement = true,
		Wipes = 5,
		Deaths = 31,
		DurationSeconds = 3599,
		DatePlayed = new DateTime(2026, 4, 18, 22, 0, 0, DateTimeKind.Utc),
		Status = RunStatus.Failed,
		FailedReason = "The server refused this run because the duty id could not be matched to a Mentor Roulette entry.",
	},
	new Run
	{
		Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
		GameContentId = 103,
		GameClassJobId = 42,
		Cleared = true,
		Replacement = false,
		Wipes = 0,
		Deaths = 9,
		DurationSeconds = 2310,
		DatePlayed = new DateTime(2026, 4, 18, 20, 30, 0, DateTimeKind.Utc),
		Status = RunStatus.NotUploaded,
	},
	..PromoRuns().Skip(1),
];

Configuration ConnectedConfig() => new()
{
	Token = "preview-token",
	Username = "Raha",
	AutoUpload = true,
	ChatLine = true,
	ChatLinePace = true,
};

Configuration DisconnectedConfig() => new()
{
	AutoUpload = true,
	ChatLine = true,
	ChatLinePace = true,
};

var runner = new SceneRunner()
	.AddWindow(
		"promo-runs",
		() => new RunsWindow(new Tracker(ConnectedConfig(), PromoRuns(), names), static () => { }),
		new CaptureOptions { Width = 860, Height = 400 },
		group: "Promo",
		notes: "Runs window connected with uploaded runs and one run waiting to upload")
	.AddWindow(
		"promo-settings",
		() => new SettingsWindow(new Tracker(ConnectedConfig(), PromoRuns(), names), static () => { }),
		new CaptureOptions { Width = 480, Height = 270 },
		group: "Promo",
		notes: "Settings window connected with options and kept runs summary")
	.AddWindow(
		"runs-stress",
		() => new RunsWindow(
			new Tracker(
				ConnectedConfig(),
				StressRuns(),
				names,
				new PreviewUploader { Problem = "The site couldn't be reached (timed out after 15s)." }),
			static () => { }),
		new CaptureOptions { Width = 860, Height = 420 },
		group: "Runs",
		notes: "Long duty names, failed upload reason, and upload warning banner")
	.AddWindow(
		"runs-narrow",
		() => new RunsWindow(new Tracker(ConnectedConfig(), StressRuns(), names), static () => { }),
		new CaptureOptions { Width = 640, Height = 360 },
		group: "Runs",
		notes: "Narrow 640x360 layout stress test with failed, pending, and uploaded runs")
	.AddWindow(
		"runs-disabled-actions",
		() => new RunsWindow(
			new Tracker(
				DisconnectedConfig(),
				StressRuns(),
				names,
				new PreviewUploader { IsUploading = true }),
			static () => { }),
		new CaptureOptions { Width = 860, Height = 420 },
		group: "Runs",
		notes: "Disabled icon action buttons while uploading")
	.AddWindow(
		"runs-empty",
		() => new RunsWindow(new Tracker(DisconnectedConfig(), [], names), static () => { }),
		new CaptureOptions { Width = 860, Height = 300 },
		group: "Runs",
		notes: "Disconnected empty state")
	.AddWindow(
		"runs-reconnect",
		() => new RunsWindow(
			new Tracker(
				ConnectedConfig(),
				PromoRuns(),
				names,
				new PreviewUploader { NeedsReconnect = true }),
			static () => { }),
		new CaptureOptions { Width = 860, Height = 380 },
		group: "Runs",
		notes: "Revoked token reconnect warning with waiting run")
	.AddWindow(
		"runs-delete-modal",
		() => new RunsWindow(new Tracker(ConnectedConfig(), PromoRuns(), names), static () => { }),
		new CaptureOptions
		{
			Width = 860,
			Height = 400,
			Frames = 8,
			OnFrame = static (frame, input) =>
			{
				if (frame == 2)
				{
					input.MouseDown(827, 157);
				}
				else if (frame == 4)
				{
					input.MouseUp();
				}
			},
		},
		group: "Runs",
		notes: "Delete run confirmation modal opened from row action")
	.AddWindow(
		"runs-status-tooltip",
		() => new RunsWindow(
			new Tracker(
				ConnectedConfig(),
				StressRuns(),
				names,
				new PreviewUploader { Problem = "The site couldn't be reached (timed out after 15s)." }),
			static () => { }),
		new CaptureOptions
		{
			Width = 860,
			Height = 420,
			Frames = 6,
			OnFrame = static (frame, input) =>
			{
				if (frame >= 2)
				{
					input.MoveMouse(735, 178);
				}
			},
		},
		group: "Runs",
		notes: "Full failure reason tooltip on hover over Status cell")
	.AddWindow(
		"runs-delete-hover",
		() => new RunsWindow(
			new Tracker(
				ConnectedConfig(),
				StressRuns(),
				names,
				new PreviewUploader { Problem = "The site couldn't be reached (timed out after 15s)." }),
			static () => { }),
		new CaptureOptions
		{
			Width = 860,
			Height = 420,
			Frames = 6,
			OnFrame = static (frame, input) =>
			{
				if (frame >= 2)
				{
					input.MoveMouse(855, 178);
				}
			},
		},
		group: "Runs",
		notes: "Delete icon button hover tint and tooltip")
	.AddWindow(
		"settings-disconnected",
		() => new SettingsWindow(new Tracker(DisconnectedConfig(), [], names), static () => { }),
		new CaptureOptions { Width = 480, Height = 320 },
		group: "Settings",
		notes: "Disconnected setup view with Account page link and token box")
	.AddWindow(
		"settings-reconnect",
		() => new SettingsWindow(
			new Tracker(
				ConnectedConfig(),
				PromoRuns(),
				names,
				new PreviewUploader { NeedsReconnect = true }),
			static () => { }),
		new CaptureOptions { Width = 480, Height = 360 },
		group: "Settings",
		notes: "Connected settings with revoked token warning and waiting run link")
	.AddWindow(
		"settings-dev-advanced",
		() => new SettingsWindow(new Tracker(ConnectedConfig(), PromoRuns(), names, isDev: true), static () => { }),
		new CaptureOptions
		{
			Width = 480,
			Height = 380,
			Frames = 8,
			OnFrame = static (frame, input) =>
			{
				if (frame == 2)
				{
					input.MouseDown(140, 252);
				}
				else if (frame == 4)
				{
					input.MouseUp();
				}
			},
		},
		group: "Settings",
		notes: "Dev build settings with Advanced server address section expanded");

return runner.Run(args);
