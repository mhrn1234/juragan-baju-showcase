// EXCERPT from Core/SaveSystem.cs in Juragan Baju Simulator (the full file is about 850 lines).
// Shown here: the atomic write and the layered recovery on load.
// Left out: the JSON settings, the step-by-step migrations (save format versions 0 to 11, each
// with a fixture file of the old format and a test that loads it) and the sanity checks.
// Written with an AI coding assistant (Claude Code) under the project's rules, then tested.

using System;
using System.IO;
using System.Text;
using JuraganBaju.Data;

namespace JuraganBaju.Core
{
    /// <summary>
    /// Reads and writes juragan_save.json (decisions D6 and D7): plain JSON, snake_case keys, a version field,
    /// an atomic write and a backup. Takes a folder path (no Unity types), so tests use a temp folder.
    /// FROZEN once committed. Every format change: bump CurrentSaveVersion, add one migration step,
    /// add a fixture of the old file and a test that loads it.
    ///
    /// Write: temp file, flush, copy the current save to .bak, swap the temp file in (a rename).
    /// Read: main, then backup, then a leftover temp file. A file that cannot be read is set aside, never deleted.
    /// </summary>
    public static class SaveSystem
    {
        public const int CurrentSaveVersion = 11;
        public const string SaveFileName = "juragan_save.json";
        public const string BackupFileName = "juragan_save.bak";
        public const string TempFileName = "juragan_save.tmp";
        public const string CorruptFileName = "juragan_save.corrupt.json";
        public const string CorruptBackupFileName = "juragan_save.corrupt.bak";

        /// <summary>The version written in the file the last Load read, before any migration.</summary>
        public static int LoadedFileVersion { get; private set; } = CurrentSaveVersion;

        // Serialize(...) and TryParse(...) (JSON, migration to the current version, sanity checks) are left out.

        // ------------------------------------------------------------- Writing

        /// <summary>
        /// Atomic save. Temp file first, then the current save is copied to .bak, then the temp file is swapped in
        /// (File.Replace when a save exists, File.Move when it does not: both are a rename).
        /// On any failure returns false with a reason and the previous save is untouched.
        /// </summary>
        public static bool TrySave(string directoryPath, PlayerSaveState state, out string error)
        {
            error = null;
            try
            {
                Directory.CreateDirectory(directoryPath);
                string json = Serialize(state);
                string mainPath = Path.Combine(directoryPath, SaveFileName);
                string backupPath = Path.Combine(directoryPath, BackupFileName);
                string tempPath = Path.Combine(directoryPath, TempFileName);

                WriteTextAndFlush(tempPath, json);

                if (File.Exists(mainPath))
                {
                    File.Copy(mainPath, backupPath, true);
                    File.Replace(tempPath, mainPath, null);
                }
                else
                {
                    File.Move(tempPath, mainPath);
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static void WriteTextAndFlush(string path, string text)
        {
            byte[] bytes = new UTF8Encoding(false).GetBytes(text);
            using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);   // push it to the disk before the swap
            }
        }

        // ------------------------------------------------------------- Reading

        /// <summary>
        /// Loads the save. Order: main, backup, leftover temp file. A file that cannot be read is renamed
        /// (.corrupt.json / .corrupt.bak), never deleted, so later saves cannot overwrite the evidence.
        /// A save from a newer build returns NewerVersion and nothing is renamed or changed.
        /// </summary>
        public static SaveLoadResult Load(string directoryPath)
        {
            LoadedFileVersion = CurrentSaveVersion;
            string mainPath = Path.Combine(directoryPath, SaveFileName);
            string backupPath = Path.Combine(directoryPath, BackupFileName);
            string tempPath = Path.Combine(directoryPath, TempFileName);

            bool hasMain = File.Exists(mainPath);
            bool hasBackup = File.Exists(backupPath);
            bool hasTemp = File.Exists(tempPath);
            if (!hasMain && !hasBackup && !hasTemp)
            {
                return MakeResult(SaveLoadStatus.NoSaveFound, null, "No save file yet.");
            }

            PlayerSaveState state;
            string error;
            bool isNewer;
            string mainProblem = hasMain ? null : SaveFileName + " is missing.";

            if (hasMain)
            {
                if (TryReadFile(mainPath, out state, out error, out isNewer))
                {
                    return MakeResult(SaveLoadStatus.LoadedMain, state, "Loaded " + SaveFileName + ".");
                }
                if (isNewer)
                {
                    return MakeResult(SaveLoadStatus.NewerVersion, null, error);
                }
                mainProblem = SaveFileName + " could not be read (" + error + "). Set aside as " + CorruptFileName + ".";
                SetAside(mainPath, Path.Combine(directoryPath, CorruptFileName));
            }

            bool backupUnreadable = false;
            if (hasBackup)
            {
                if (TryReadFile(backupPath, out state, out error, out isNewer))
                {
                    return MakeResult(SaveLoadStatus.LoadedBackup, state, mainProblem + " Loaded " + BackupFileName + " instead.");
                }
                if (isNewer)
                {
                    return MakeResult(SaveLoadStatus.NewerVersion, null, error);
                }
                backupUnreadable = true;
            }

            if (hasTemp && TryReadFile(tempPath, out state, out error, out isNewer))
            {
                if (backupUnreadable)
                {
                    SetAside(backupPath, Path.Combine(directoryPath, CorruptBackupFileName));
                }
                return MakeResult(SaveLoadStatus.LoadedBackup, state, mainProblem + " Recovered a complete " + TempFileName + " from an interrupted save.");
            }

            if (backupUnreadable)
            {
                SetAside(backupPath, Path.Combine(directoryPath, CorruptBackupFileName));
            }
            return MakeResult(SaveLoadStatus.Failed, null, mainProblem + " No readable backup. Bad files were kept, not deleted.");
        }

        private static bool TryReadFile(string path, out PlayerSaveState state, out string error, out bool isNewer)
        {
            state = null;
            isNewer = false;
            string json;
            try
            {
                json = File.ReadAllText(path, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                error = "Cannot read file: " + ex.Message;
                return false;
            }
            int fileVersion;
            if (!TryParse(json, out state, out error, out isNewer, out fileVersion))
            {
                return false;
            }
            LoadedFileVersion = fileVersion;   // T106 W5: the file that loads, before migration
            return true;
        }

        // File.Move cannot overwrite, so an older set-aside copy is removed first.
        private static void SetAside(string path, string asidePath)
        {
            try
            {
                if (File.Exists(asidePath))
                {
                    File.Delete(asidePath);
                }
                File.Move(path, asidePath);
            }
            catch (Exception)
            {
                // Setting aside is best effort. The file stays where it is and the next save handles it.
            }
        }

        private static SaveLoadResult MakeResult(SaveLoadStatus status, PlayerSaveState state, string message)
        {
            SaveLoadResult result = new SaveLoadResult();
            result.Status = status;
            result.State = state;
            result.Message = message;
            return result;
        }
    }
}
