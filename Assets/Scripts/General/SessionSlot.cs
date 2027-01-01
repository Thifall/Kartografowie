using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Kartografowie.General
{
    public sealed class SessionSlot
    {
        private readonly string path;
        public SessionSlot(string root)
        {
            path = Path.Combine(root, "Saves", "session.json");
        }

        public SlotStatus Read(out SessionData data)
        {
            data = null;
            try
            {
                var status = SessionJson.Read(File.ReadAllText(path, Encoding.UTF8), out var candidate);
                if (status != SlotStatus.Ready) return status;
                if (!SessionValidation.Valid(candidate)) return SlotStatus.Damaged;
                data = candidate;
                return SlotStatus.Ready;
            }
            catch (FileNotFoundException) { return SlotStatus.Missing; }
            catch (DirectoryNotFoundException) { return SlotStatus.Missing; }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return SlotStatus.Unavailable;
            }
        }

        public bool Write(SessionData data)
        {
            if (!SessionValidation.Valid(data)) return false;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, SessionJson.Write(data), new UTF8Encoding(false));
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }

        public bool Delete()
        {
            try { File.Delete(path); return true; }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { return false; }
        }
    }
}
