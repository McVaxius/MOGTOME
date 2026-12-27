using Dalamud.Plugin.Services;
using MOGTOME.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MOGTOME.Services;

/// <summary>
/// Service for managing run history and detailed statistics
/// Uses per-account SQLite databases to prevent multi-client conflicts
/// </summary>
public class RunHistoryService : IDisposable
{
    private readonly IPluginLog log;
    private Configuration config;
    private readonly DutyState state;
    private readonly IPlayerState playerState;
    private readonly ConfigManager configManager;
    private readonly DatabaseService databaseService;
    private readonly DeathTrackingService deathTrackingService;
    private readonly List<RunRecord> runHistory = new();
    private readonly List<RunRecord> recentRuns = new();
    private readonly object runHistoryLock = new object();
    private readonly Queue<PendingRunSave> pendingRunSaves = new();
    private readonly object pendingSaveLock = new object();
    private Task? pendingSaveWorker;
    private bool isDisposing;
    
    // Party snapshot storage - capture at duty handoff, use at completion
    private List<string> storedPartySnapshot = new List<string>();
    private bool hasPartySnapshot = false;
    private DateTime snapshotTimestamp = DateTime.MinValue;

    public RunHistoryService(
        IPluginLog log,
        Configuration config,
        DutyState state,
        IPlayerState playerState,
        ConfigManager configManager,
        DatabaseService databaseService,
        DeathTrackingService deathTrackingService)
    {
        this.log = log;
        this.config = config;
        this.state = state;
        this.playerState = playerState;
        this.configManager = configManager;
        this.databaseService = databaseService;
        this.deathTrackingService = deathTrackingService;
        
        // Note: Database operations moved to Plugin.OnFrameworkUpdate after initialization
        // Constructor is now clean - no database operations here
    }

    public void UpdateConfiguration(Configuration newConfig)
    {
        config = newConfig;
        log.Information($"[MOGTOME][RunHistory] Active account configuration applied: detailedTracking={config.EnableDetailedTracking}, showDebugRuns={config.ShowDebugRuns}");
    }

    public void Dispose()
    {
        isDisposing = true;

        Task? pendingWorker;
        lock (pendingSaveLock)
        {
            pendingWorker = pendingSaveWorker;
        }

        if (pendingWorker == null)
            return;

        try
        {
            if (!pendingWorker.Wait(TimeSpan.FromSeconds(2)))
                log.Warning("[MOGTOME][RunHistory] Timed out waiting for pending run-history saves during dispose");
        }
        catch (Exception ex)
        {
            log.Warning(ex, "[MOGTOME][RunHistory] Failed while waiting for pending run-history saves during dispose");
        }
    }

    /// <summary>
    /// Capture party snapshot when ADS takes ownership (inside duty)
    /// This stores the party composition for later use when recording the run
    /// </summary>
    public void CapturePartySnapshot()
    {
        try
        {
            var localPlayer = Plugin.ObjectTable.LocalPlayer;
            var partyList = Plugin.PartyList;
            
            log.Information($"[MOGTOME][RunHistory] Capturing party snapshot: PartyList.Length={partyList.Length}, LocalPlayer={localPlayer?.Name}");
            
            // Clear previous snapshot
            storedPartySnapshot.Clear();
            hasPartySnapshot = false;
            snapshotTimestamp = DateTime.UtcNow;
            
            // Capture party members with full format
            for (int i = 0; i < partyList.Length; i++)
            {
                var member = partyList[i];
                log.Information($"[MOGTOME][RunHistory] Snapshot processing PartyList[{i}]: {member?.Name}");
                
                if (member == null)
                {
                    log.Information($"[MOGTOME][RunHistory] Snapshot skipping PartyList[{i}] - member is NULL");
                    continue;
                }
                
                if (string.IsNullOrEmpty(member.Name.ToString()))
                {
                    log.Information($"[MOGTOME][RunHistory] Snapshot skipping PartyList[{i}] - member.Name is empty/null");
                    continue;
                }
                
                // Check ClassJob validity
                if (!member.ClassJob.IsValid)
                {
                    log.Information($"[MOGTOME][RunHistory] Snapshot skipping PartyList[{i}] - ClassJob is invalid");
                    continue;
                }
                
                var job = member.ClassJob.Value.Abbreviation.ToString();
                var level = member.Level.ToString();
                var formatted = $"{member.Name} - {job} - {level}";
                
                storedPartySnapshot.Add(formatted);
                log.Information($"[MOGTOME][RunHistory] SNAPSHOT CAPTURED PartyList[{i}]: {formatted}");
            }
            
            // Add local player if solo with full format
            if (partyList.Length == 0 && localPlayer != null)
            {
                var job = localPlayer.ClassJob.Value.Abbreviation.ToString();
                var level = localPlayer.Level.ToString();
                var formatted = $"{localPlayer.Name} - {job} - {level}";
                storedPartySnapshot.Add(formatted);
                log.Information($"[MOGTOME][RunHistory] SNAPSHOT CAPTURED solo player: {formatted}");
            }
            
            hasPartySnapshot = storedPartySnapshot.Count > 0;
            log.Information($"[MOGTOME][RunHistory] Party snapshot captured: {storedPartySnapshot.Count} members, hasSnapshot={hasPartySnapshot}");
        }
        catch (Exception ex)
        {
            log.Error(ex, "[MOGTOME][RunHistory] Failed to capture party snapshot");
        }
    }

    /// <summary>
    /// Clear party snapshot (call when starting new duty)
    /// </summary>
    public void ClearPartySnapshot()
    {
        storedPartySnapshot.Clear();
        hasPartySnapshot = false;
        snapshotTimestamp = DateTime.MinValue;
        log.Debug("[MOGTOME][RunHistory] Party snapshot cleared");
    }

    /// <summary>
    /// Get the current run history (read-only)
    /// </summary>
    public IReadOnlyList<RunRecord> RunHistory => GetVisibleRuns().AsReadOnly();
    public IReadOnlyList<RunRecord> SuccessfulRunHistory => GetVisibleRuns().Where(IsSuccessful).ToList().AsReadOnly();

    /// <summary>
    /// Load run history from the account-specific database
    /// </summary>
    public void LoadRunHistoryFromDatabase(bool bypassValidation = false)
    {
        try
        {
            // Validate ContentId before database operations (unless bypassing for stats refresh)
            var contentId = playerState.ContentId;
            if (contentId == 0 && !bypassValidation)
            {
                log.Warning("[MOGTOME][RunHistory] Skipping run history loading - ContentId not available yet (player not logged in)");
                return;
            }
            
            var accountId = contentId.ToString();
            var records = databaseService.LoadRunRecordsWithFallback(accountId);

            lock (runHistoryLock)
            {
                runHistory.Clear();
                runHistory.AddRange(records);
            }
            
            var visibleRunCount = GetVisibleRuns(records).Count;
            log.Information($"[MOGTOME][RunHistory] Loaded {records.Count} run records from database for account {accountId} ({visibleRunCount} visible in stats)");
            
            // Update JSON configuration stats from database records
            UpdateJsonStatsFromRecords(records);
            
            // Save configuration to persist JSON updates
            configManager.SaveCurrentAccount();
            
            log.Debug($"[MOGTOME][RunHistory] Updated JSON stats from {records.Count} database records");
        }
        catch (Exception ex)
        {
            log.Error(ex, "[MOGTOME][RunHistory] Failed to load run history from database");
        }
    }

    /// <summary>
    /// Update JSON configuration stats from database records
    /// </summary>
    private void UpdateJsonStatsFromRecords(List<RunRecord> records)
    {
        try
        {
            var config = configManager.GetCurrentAccount().Settings;
            var visibleRecords = GetVisibleRuns(records)
                .Where(IsSuccessful)
                .ToList();

            ResetSummaryStats(config);
            
            // DutyCounter is the live per-day Praetorium progress tracker.
            // Do not overwrite it from all visible run-history records.
            config.TotalPraes = visibleRecords.Count(r => r.IsPraetorium);
            config.TotalDecus = visibleRecords.Count(r => !r.IsPraetorium);
            
            // Separate records by duty type
            var praeRecords = visibleRecords.Where(r => r.IsPraetorium).ToList();
            var decuRecords = visibleRecords.Where(r => !r.IsPraetorium).ToList();
            
            // Praetorium stats
            if (praeRecords.Any())
            {
                config.PraeBestTime = praeRecords.Min(r => r.CompletionTime);
                config.PraeLongestRun = praeRecords.Max(r => r.CompletionTime);
                config.PraeMogtomesEarned = praeRecords.Sum(r => r.MogtomesEarned);
                config.PraeTotalDeathsSelf = praeRecords.Sum(r => r.SelfDeathCount);
                config.PraeTotalDeathsOthers = praeRecords.Sum(r => r.OtherDeathCount);
                config.PraeTotalDeathsAll = praeRecords.Sum(GetTotalDeaths);
                config.PraeMostDeathsSelf = praeRecords.Max(r => r.SelfDeathCount);
                config.PraeMostDeathsOthers = praeRecords.Max(r => r.OtherDeathCount);
                config.PraeMostDeathsAll = praeRecords.Max(GetTotalDeaths);
                
                // Praetorium best run details
                var bestPraeRun = praeRecords.OrderBy(r => r.CompletionTime).First();
                config.PraeBestTimeDate = bestPraeRun.Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
                config.PraeBestTimeParty = string.Join(", ", bestPraeRun.PartyMembers ?? new List<string>());
                
                // Praetorium longest run details
                var longestPraeRun = praeRecords.OrderByDescending(r => r.CompletionTime).First();
                config.PraeLongestRunDate = longestPraeRun.Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
                config.PraeLongestRunParty = string.Join(", ", longestPraeRun.PartyMembers ?? new List<string>());
            }
            
            // Decumana stats
            if (decuRecords.Any())
            {
                config.DecuBestTime = decuRecords.Min(r => r.CompletionTime);
                config.DecuLongestRun = decuRecords.Max(r => r.CompletionTime);
                config.DecuMogtomesEarned = decuRecords.Sum(r => r.MogtomesEarned);
                config.DecuTotalDeathsSelf = decuRecords.Sum(r => r.SelfDeathCount);
                config.DecuTotalDeathsOthers = decuRecords.Sum(r => r.OtherDeathCount);
                config.DecuTotalDeathsAll = decuRecords.Sum(GetTotalDeaths);
                config.DecuMostDeathsSelf = decuRecords.Max(r => r.SelfDeathCount);
                config.DecuMostDeathsOthers = decuRecords.Max(r => r.OtherDeathCount);
                config.DecuMostDeathsAll = decuRecords.Max(GetTotalDeaths);
                
                // Decumana best run details
                var bestDecuRun = decuRecords.OrderBy(r => r.CompletionTime).First();
                config.DecuBestTimeDate = bestDecuRun.Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
                config.DecuBestTimeParty = string.Join(", ", bestDecuRun.PartyMembers ?? new List<string>());
                
                // Decumana longest run details
                var longestDecuRun = decuRecords.OrderByDescending(r => r.CompletionTime).First();
                config.DecuLongestRunDate = longestDecuRun.Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
                config.DecuLongestRunParty = string.Join(", ", longestDecuRun.PartyMembers ?? new List<string>());
            }
            
            // Overall stats
            if (visibleRecords.Any())
            {
                config.BestTimeEver = visibleRecords.Min(r => r.CompletionTime);
                config.LongestRunEver = visibleRecords.Max(r => r.CompletionTime);
                config.TotalMogtomesEarned = visibleRecords.Sum(r => r.MogtomesEarned);
                config.TotalDeathsSelf = visibleRecords.Sum(r => r.SelfDeathCount);
                config.TotalDeathsOthers = visibleRecords.Sum(r => r.OtherDeathCount);
                config.TotalDeathsAll = visibleRecords.Sum(GetTotalDeaths);
                config.MostDeathsSelf = visibleRecords.Max(r => r.SelfDeathCount);
                config.MostDeathsOthers = visibleRecords.Max(r => r.OtherDeathCount);
                config.MostDeathsAll = visibleRecords.Max(GetTotalDeaths);
                
                // Best time details
                var bestRun = visibleRecords.OrderBy(r => r.CompletionTime).First();
                config.BestTimeDate = bestRun.Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
                config.BestTimeParty = string.Join(", ", bestRun.PartyMembers ?? new List<string>());
                
                // Longest run details
                var longestRun = visibleRecords.OrderByDescending(r => r.CompletionTime).First();
                config.LongestRunDate = longestRun.Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
                config.LongestRunParty = string.Join(", ", longestRun.PartyMembers ?? new List<string>());
            }
            
            // Daily stats (reset tracking)
            UpdateDailyStats(visibleRecords);
            
            log.Debug($"[MOGTOME][RunHistory] Updated JSON stats: {visibleRecords.Count} visible total, {config.TotalPraes} Prae, {config.TotalDecus} Decu");
        }
        catch (Exception ex)
        {
            log.Error(ex, "[MOGTOME][RunHistory] Failed to update JSON stats from records");
        }
    }

    private void ResetSummaryStats(Configuration config)
    {
        config.TotalPraes = 0;
        config.TotalDecus = 0;
        config.TotalMogtomesEarned = 0;
        config.TotalDeathsSelf = 0;
        config.TotalDeathsOthers = 0;
        config.TotalDeathsAll = 0;
        config.MostDeathsSelf = 0;
        config.MostDeathsOthers = 0;
        config.MostDeathsAll = 0;

        config.BestTimeEver = float.MaxValue;
        config.BestTimeDate = string.Empty;
        config.BestTimeParty = string.Empty;
        config.LongestRunEver = 0f;
        config.LongestRunDate = string.Empty;
        config.LongestRunParty = string.Empty;

        config.PraeBestTime = float.MaxValue;
        config.PraeBestTimeDate = string.Empty;
        config.PraeBestTimeParty = string.Empty;
        config.PraeLongestRun = 0f;
        config.PraeLongestRunDate = string.Empty;
        config.PraeLongestRunParty = string.Empty;
        config.PraeMostDeathsSelf = 0;
        config.PraeMostDeathsOthers = 0;
        config.PraeMostDeathsAll = 0;
        config.PraeTotalDeathsSelf = 0;
        config.PraeTotalDeathsOthers = 0;
        config.PraeTotalDeathsAll = 0;
        config.PraeMogtomesEarned = 0;

        config.DecuBestTime = float.MaxValue;
        config.DecuBestTimeDate = string.Empty;
        config.DecuBestTimeParty = string.Empty;
        config.DecuLongestRun = 0f;
        config.DecuLongestRunDate = string.Empty;
        config.DecuLongestRunParty = string.Empty;
        config.DecuMostDeathsSelf = 0;
        config.DecuMostDeathsOthers = 0;
        config.DecuMostDeathsAll = 0;
        config.DecuTotalDeathsSelf = 0;
        config.DecuTotalDeathsOthers = 0;
        config.DecuTotalDeathsAll = 0;
        config.DecuMogtomesEarned = 0;
    }

    private static int GetTotalDeaths(RunRecord record)
    {
        var splitTotal = record.SelfDeathCount + record.OtherDeathCount;
        return record.DeathCount > 0 ? record.DeathCount : splitTotal;
    }
    
    /// <summary>
    /// Update daily statistics from records
    /// </summary>
    private void UpdateDailyStats(List<RunRecord> records)
    {
        try
        {
            var config = configManager.GetCurrentAccount().Settings;
            var today = DateTime.UtcNow.Date;

            config.DailyDecuRuns = 0;
            config.DailyDecuBestTime = float.MaxValue;
            config.DailyDecuLongestRun = 0f;
            config.DailyDecuMogtomesEarned = 0;
            
            // Get today's Decumana runs
            var todayDecuRuns = records.Where(r => !r.IsPraetorium && r.Timestamp.Date == today).ToList();
            
            config.DailyDecuRuns = todayDecuRuns.Count;
            
            if (todayDecuRuns.Any())
            {
                config.DailyDecuBestTime = todayDecuRuns.Min(r => r.CompletionTime);
                config.DailyDecuLongestRun = todayDecuRuns.Max(r => r.CompletionTime);
                config.DailyDecuMogtomesEarned = todayDecuRuns.Sum(r => r.MogtomesEarned);
            }
            
            // Update max daily runs tracking
            if (config.DailyDecuRuns > config.MaxDailyDecuRuns)
            {
                config.MaxDailyDecuRuns = config.DailyDecuRuns;
            }
            
            if (config.DailyDecuRuns > config.AllTimeMaxDailyDecu)
            {
                config.AllTimeMaxDailyDecu = config.DailyDecuRuns;
            }
            
            log.Debug($"[MOGTOME][RunHistory] Updated daily stats: {config.DailyDecuRuns} Decu runs today");
        }
        catch (Exception ex)
        {
            log.Error(ex, "[MOGTOME][RunHistory] Failed to update daily stats");
        }
    }

    /// <summary>
    /// Record a completed duty run
    /// Thread-safe implementation with retry logic
    /// </summary>
    public RunRecord? RecordRun(RunOutcome outcome = RunOutcome.Successful, string abortReason = "", float? completionTime = null)
    {
        if (!config.EnableDetailedTracking && outcome == RunOutcome.Successful)
            return null;

        lock (runHistoryLock)
        {
            try
            {
                var runRecord = CreateRunRecord(outcome, abortReason, completionTime);
                
                // Add to in-memory history
                runHistory.Add(runRecord);
                
                // Maintain history size limit
                MaintainHistorySize();

                UpdateJsonStatsFromRecords(runHistory.ToList());
                configManager.SaveCurrentAccount();
                
                // Validate ContentId before database operations
                var contentId = playerState.ContentId;
                if (contentId == 0)
                {
                    log.Warning("[MOGTOME][RunHistory] Skipping run recording - ContentId not available yet (player not logged in)");
                    return runRecord;
                }
                
                // Persist off-thread so duty completion is not held on SQLite retries.
                var accountId = contentId.ToString();
                QueueRunSave(accountId, runRecord);
                
                log.Debug($"[MOGTOME][RunHistory] Recorded run: {runRecord.PlayerName} ({GetJobName(runRecord.JobId)}) - {runRecord.CompletionTime:F1}s");
                return runRecord;
            }
            catch (Exception ex)
            {
                log.Error(ex, "[MOGTOME][RunHistory] Failed to record run");
                // Don't rethrow - we don't want to break the duty completion flow
                return null;
            }
        }
    }

    /// <summary>
    /// Save run record with retry logic to handle database conflicts
    /// </summary>
    private void QueueRunSave(string accountId, RunRecord runRecord)
    {
        if (isDisposing)
        {
            log.Warning("[MOGTOME][RunHistory] Skipping queued run save during dispose for account {AccountId}", accountId);
            return;
        }

        lock (pendingSaveLock)
        {
            pendingRunSaves.Enqueue(new PendingRunSave(accountId, runRecord));

            if (pendingSaveWorker == null || pendingSaveWorker.IsCompleted)
                pendingSaveWorker = Task.Run(ProcessPendingRunSavesAsync);
        }
    }

    private async Task ProcessPendingRunSavesAsync()
    {
        while (true)
        {
            PendingRunSave? pendingSave = null;

            lock (pendingSaveLock)
            {
                if (pendingRunSaves.Count > 0)
                {
                    pendingSave = pendingRunSaves.Dequeue();
                }
                else
                {
                    pendingSaveWorker = null;
                    return;
                }
            }

            try
            {
                await SaveRunWithRetryAsync(pendingSave.AccountId, pendingSave.RunRecord).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                log.Error(ex, "[MOGTOME][RunHistory] Background save failed for account {AccountId}", pendingSave.AccountId);
            }
        }
    }

    private async Task SaveRunWithRetryAsync(string accountId, RunRecord runRecord)
    {
        const int maxRetries = 3;
        const int retryDelayMs = 50;
        
        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                databaseService.AddRunRecord(accountId, runRecord);
                log.Debug($"[MOGTOME][RunHistory] Save successful on attempt {attempt} for account {accountId}");
                return;
            }
            catch (Exception ex) when (attempt < maxRetries && IsDatabaseConflict(ex))
            {
                log.Warning($"[MOGTOME][RunHistory] Save attempt {attempt} failed (database conflict), retrying in {retryDelayMs}ms...: {ex.Message}");
                await Task.Delay(retryDelayMs).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                log.Error(ex, $"[MOGTOME][RunHistory] Save failed on attempt {attempt} for account {accountId}");
                if (attempt < maxRetries)
                    await Task.Delay(retryDelayMs).ConfigureAwait(false);
            }
        }

        log.Warning("[MOGTOME][RunHistory] All direct save attempts failed for account {AccountId}; moving run record into fallback storage", accountId);
        databaseService.AddRunRecordWithFallback(accountId, runRecord);
    }

    private static bool IsDatabaseConflict(Exception ex)
    {
        var message = ex.Message;
        return message.Contains("database is locked", StringComparison.OrdinalIgnoreCase) ||
               message.Contains("used by another process", StringComparison.OrdinalIgnoreCase) ||
               message.Contains("being used", StringComparison.OrdinalIgnoreCase) ||
               message.Contains("file is in use", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Clear all run history for the current account
    /// </summary>
    public void ClearRunHistory()
    {
        try
        {
            // Clear in-memory history
            lock (runHistoryLock)
            {
                runHistory.Clear();
            }
            
            // Validate ContentId before database operations
            var contentId = playerState.ContentId;
            if (contentId == 0)
            {
                log.Warning("[MOGTOME][RunHistory] Skipping run history clearing - ContentId not available yet (player not logged in)");
                return;
            }
            
            // Clear from database
            var accountId = contentId.ToString();
            databaseService.ClearRunRecords(accountId);
            
            log.Information($"[MOGTOME][RunHistory] Cleared all run history for account {accountId}");
        }
        catch (Exception ex)
        {
            log.Error(ex, "[MOGTOME][RunHistory] Failed to clear run history");
        }
    }

    /// <summary>
    /// Maintain history size limit
    /// </summary>
    private void MaintainHistorySize()
    {
        if (runHistory.Count > config.MaxHistorySize)
        {
            var excessCount = runHistory.Count - config.MaxHistorySize;
            runHistory.RemoveRange(0, excessCount);
            log.Debug($"[MOGTOME][RunHistory] Removed {excessCount} old records to maintain size limit");
        }
    }

    /// <summary>
    /// Create a RunRecord from current state
    /// </summary>
    private RunRecord CreateRunRecord(RunOutcome outcome, string abortReason, float? completionTime)
    {
        var localPlayer = Plugin.ObjectTable.LocalPlayer;
        var partyList = Plugin.PartyList;
        var isPrae = state.DutyStartTerritory == DutyState.PraetoriumTerritoryId;
        
        // Validate territory
        if (state.DutyStartTerritory != 1044 && state.DutyStartTerritory != 1048)
        {
            log.Warning($"[MOGTOME][RunHistory] Invalid territory {state.DutyStartTerritory}, expected 1044 (Prae) or 1048 (Decu)");
            log.Debug($"[MOGTOME][RunHistory] CurrentTerritory={state.CurrentTerritory}, DutyStartTerritory={state.DutyStartTerritory}");
        }
        
        // Capture party members - use stored snapshot if available, otherwise current PartyList
        var partyMembers = new List<string>();
        
        if (hasPartySnapshot)
        {
            // Use stored snapshot captured at duty handoff
            partyMembers.AddRange(storedPartySnapshot);
            log.Information($"[MOGTOME][RunHistory] Using stored party snapshot: {partyMembers.Count} members captured at {snapshotTimestamp:HH:mm:ss}");
            log.Information($"[MOGTOME][RunHistory] Stored snapshot members: {string.Join(", ", partyMembers)}");
        }
        else
        {
            // Fallback: capture current PartyList (solo case or snapshot not taken)
            log.Information($"[MOGTOME][RunHistory] No party snapshot available, using current PartyList as fallback");
            
            // Debug party detection - enhanced logging
            log.Information($"[MOGTOME][RunHistory] Party detection: PartyList.Length={partyList.Length}, LocalPlayer={localPlayer?.Name}");
            log.Information($"[MOGTOME][RunHistory] LocalPlayer Address: {localPlayer?.Address:X16}");
            
            for (int i = 0; i < partyList.Length; i++)
            {
                var member = partyList[i];
                if (member == null)
                {
                    log.Information($"[MOGTOME][RunHistory] PartyList[{i}]: NULL");
                    continue;
                }
                
                var memberName = member.Name.ToString();
                var memberAddress = member.Address.ToString("X16");
                var isLocalPlayer = localPlayer != null && member.Address == localPlayer.Address;
                var classJob = member.ClassJob.IsValid ? member.ClassJob.Value.Abbreviation.ToString() : "INVALID";
                var level = member.Level;
                
                log.Information($"[MOGTOME][RunHistory] PartyList[{i}]: Name={memberName}, Address={memberAddress}, IsLocalPlayer={isLocalPlayer}, Job={classJob}, Level={level}");
            }
            
            // Capture party members with full format
            for (int i = 0; i < partyList.Length; i++)
            {
                var member = partyList[i];
                log.Information($"[MOGTOME][RunHistory] Processing PartyList[{i}] for capture: member={member?.Name}");
                
                if (member == null)
                {
                    log.Information($"[MOGTOME][RunHistory] Skipping PartyList[{i}] - member is NULL");
                    continue;
                }
                
                if (string.IsNullOrEmpty(member.Name.ToString()))
                {
                    log.Information($"[MOGTOME][RunHistory] Skipping PartyList[{i}] - member.Name is empty/null");
                    continue;
                }
                
                // Check ClassJob validity
                if (!member.ClassJob.IsValid)
                {
                    log.Information($"[MOGTOME][RunHistory] Skipping PartyList[{i}] - ClassJob is invalid");
                    continue;
                }
                
                var job = member.ClassJob.Value.Abbreviation.ToString();
                var level = member.Level.ToString();
                var formatted = $"{member.Name} - {job} - {level}";
                
                partyMembers.Add(formatted);
                log.Information($"[MOGTOME][RunHistory] CAPTURED PartyList[{i}]: {formatted}");
            }
            
            // Add local player if solo with full format
            if (partyList.Length == 0 && localPlayer != null)
            {
                var job = localPlayer.ClassJob.Value.Abbreviation.ToString();
                var level = localPlayer.Level.ToString();
                var formatted = $"{localPlayer.Name} - {job} - {level}";
                partyMembers.Add(formatted);
            }
        }
        
        log.Information($"[MOGTOME][RunHistory] Captured {partyMembers.Count} party members: {string.Join(", ", partyMembers)}");
        var recordedPartySize = partyMembers.Count;
        if (recordedPartySize == 0)
        {
            recordedPartySize = partyList.Length;
        }

        if (recordedPartySize == 0 && localPlayer != null)
        {
            recordedPartySize = 1;
        }

        var deathSnapshot = deathTrackingService.CaptureSnapshot($"{outcome} run record");
        
        return new RunRecord
        {
            Timestamp = DateTime.UtcNow,
            PlayerName = localPlayer?.Name.ToString() ?? "Unknown",
            PlayerWorld = GetPlayerWorld(),
            ContentId = playerState.ContentId,
            JobId = localPlayer?.ClassJob.IsValid == true ? (byte)localPlayer.ClassJob.Value.RowId : (byte)0,
            Level = (byte)(localPlayer?.Level ?? 0),
            TerritoryId = state.DutyStartTerritory,
            CompletionTime = completionTime ?? state.LastCompletionDuration,
            DeathCount = deathSnapshot.TotalDeathCount,
            SelfDeathCount = deathSnapshot.SelfDeathCount,
            OtherDeathCount = deathSnapshot.OtherDeathCount,
            MogtomesEarned = outcome == RunOutcome.Successful ? (isPrae ? 7 : 3) : 0,
            IsPraetorium = isPrae,
            WasSuccessful = outcome == RunOutcome.Successful,
            Outcome = outcome,
            AbortReason = abortReason ?? string.Empty,
            PartySize = (byte)Math.Clamp(recordedPartySize, 0, byte.MaxValue),
            PartyMembers = partyMembers,
            IsDebugRun = config.TestingModeUnsynced
        };
    }

    /// <summary>
    /// Get party members for a specific run
    /// </summary>
    public List<string> GetPartyMembersForRun(RunRecord run)
    {
        return run.PartyMembers ?? new List<string>();
    }

    /// <summary>
    /// Get player world name
    /// </summary>
    private string GetPlayerWorld()
    {
        try
        {
            var localPlayer = Plugin.ObjectTable.LocalPlayer;
            if (localPlayer != null)
            {
                var homeWorld = Plugin.DataManager.GetExcelSheet<Lumina.Excel.Sheets.World>()?
                    .GetRowOrDefault((uint)localPlayer.HomeWorld.RowId);
                return homeWorld?.Name.ToString() ?? "Unknown";
            }
        }
        catch
        {
            // Ignore errors
        }
        return "Unknown";
    }

    /// <summary>
    /// Get job statistics across all runs
    /// </summary>
    public Dictionary<byte, JobStats> GetJobStatistics()
    {
        return GetVisibleRuns()
            .Where(IsSuccessful)
            .GroupBy(x => x.JobId)
            .ToDictionary(
                g => g.Key,
                g => new JobStats
                {
                    TotalRuns = g.Count(),
                    AverageTime = g.Average(x => x.CompletionTime),
                    BestTime = g.Min(x => x.CompletionTime),
                    WorstTime = g.Max(x => x.CompletionTime),
                    TotalDeaths = g.Sum(GetTotalDeaths),
                    SuccessfulRuns = g.Count(),
                    PraetoriumRuns = g.Count(x => x.IsPraetorium),
                    DecumanaRuns = g.Count(x => !x.IsPraetorium),
                    TotalMogtomes = g.Sum(x => x.MogtomesEarned),
                    LastRun = g.Max(x => x.Timestamp)
                }
            );
    }

    /// <summary>
    /// Get player statistics across all runs
    /// </summary>
    public Dictionary<ulong, PlayerStats> GetPlayerStatistics()
    {
        return GetVisibleRuns()
            .Where(IsSuccessful)
            .GroupBy(x => x.ContentId)
            .ToDictionary(
                g => g.Key,
                g => new PlayerStats
                {
                    PlayerName = g.First().PlayerName,
                    WorldName = g.First().PlayerWorld,
                    IsLocalPlayer = g.First().ContentId == playerState.ContentId,
                    TotalRuns = g.Count(),
                    PraetoriumRuns = g.Count(x => x.IsPraetorium),
                    DecumanaRuns = g.Count(x => !x.IsPraetorium),
                    AverageTime = g.Average(x => x.CompletionTime),
                    BestTime = g.Min(x => x.CompletionTime),
                    TotalDeaths = g.Sum(GetTotalDeaths),
                    BestStreak = CalculateBestStreak(g.ToList()),
                    CurrentStreak = CalculateCurrentStreak(g.ToList()),
                    LastRun = g.Max(x => x.Timestamp),
                    MostPlayedJob = g.GroupBy(x => x.JobId).OrderByDescending(x => x.Count()).First().Key,
                    TotalMogtomes = g.Sum(x => x.MogtomesEarned)
                }
            );
    }

    /// <summary>
    /// Calculate best streak of successful runs
    /// </summary>
    private int CalculateBestStreak(List<RunRecord> runs)
    {
        int bestStreak = 0;
        int currentStreak = 0;
        
        foreach (var run in runs.OrderByDescending(x => x.Timestamp))
        {
            if (IsSuccessful(run))
            {
                currentStreak++;
                bestStreak = Math.Max(bestStreak, currentStreak);
            }
            else
            {
                currentStreak = 0;
            }
        }
        
        return bestStreak;
    }

    /// <summary>
    /// Calculate current streak of successful runs
    /// </summary>
    private int CalculateCurrentStreak(List<RunRecord> runs)
    {
        int currentStreak = 0;
        
        foreach (var run in runs.OrderByDescending(x => x.Timestamp))
        {
            if (IsSuccessful(run))
            {
                currentStreak++;
            }
            else
            {
                break;
            }
        }
        
        return currentStreak;
    }

    /// <summary>
    /// Get recent runs
    /// </summary>
    public List<RunRecord> GetRecentRuns()
    {
        return GetVisibleRuns().AsEnumerable().Reverse().ToList();
    }

    public List<RunRecord> GetRecentRuns(int count)
    {
        return GetVisibleRuns().TakeLast(count).Reverse().ToList();
    }

    private List<RunRecord> GetVisibleRuns()
    {
        lock (runHistoryLock)
        {
            return GetVisibleRuns(runHistory.ToList());
        }
    }

    private List<RunRecord> GetVisibleRuns(IEnumerable<RunRecord> records)
    {
        var visibleRuns = config.ShowDebugRuns
            ? records
            : records.Where(r => !r.IsDebugRun);

        return visibleRuns
            .OrderBy(r => r.Timestamp)
            .ToList();
    }

    public static bool IsSuccessful(RunRecord run)
        => run.Outcome == RunOutcome.Successful;

    /// <summary>
    /// Get job name from ID
    /// </summary>
    private string GetJobName(byte jobId)
    {
        return jobId switch
        {
            1 => "GLA", 2 => "PGL", 3 => "MRD", 4 => "LNC", 5 => "ARC", 6 => "CNJ", 7 => "THM", 8 => "BLU",
            9 => "CRP", 10 => "BSM", 11 => "ARM", 12 => "GSM", 13 => "LTW", 14 => "WVR", 15 => "ALC", 16 => "CUL",
            17 => "MIN", 18 => "BTN", 19 => "FSH", 20 => "PLD", 21 => "MNK", 22 => "WAR", 23 => "DRG", 24 => "BRD",
            25 => "NIN", 26 => "SMN", 27 => "SCH", 28 => "RDM", 29 => "BLM", 30 => "WHM", 31 => "DRK", 32 => "AST", 33 => "SAM",
            34 => "MCH", 35 => "DNC", 36 => "RPR", 37 => "SGE", 38 => "VPR", 39 => "PCT",
            _ => "Unknown"
        };
    }

    private sealed record PendingRunSave(string AccountId, RunRecord RunRecord);
}
