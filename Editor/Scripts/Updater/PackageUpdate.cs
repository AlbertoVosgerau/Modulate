using System;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEditor.PackageManager;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace DandyDino.Modulate
{
    /// <summary>One package installed from git: its version here, and the newest one tagged in its repository.</summary>
    internal class PackageUpdate
    {
        private const string TAG_PREFIX = "refs/tags/";

        private readonly string _packageName;
        private string _url; // the repository, as in the manifest, without the version
        private Version _installed;
        private Version _latest;
        private string _latestTag;

        public string DisplayName { get; private set; }
        public string Status { get; private set; } = "Checking...";
        public bool CanUpdate => _latest != null && _installed != null && _latest > _installed;
        /// <summary>What the Package Manager installs to update it.</summary>
        public string UpdateId => $"{_packageName}@{_url}#{_latestTag}";

        public PackageUpdate(string packageName)
        {
            _packageName = packageName;
            DisplayName = packageName;
        }

        public async Task CheckAsync()
        {
            PackageInfo info = PackageInfo.FindForPackageName(_packageName);
            if (info == null)
            {
                Status = "Not installed as a package";
                return;
            }

            DisplayName = info.displayName;
            if (info.source != PackageSource.Git)
            {
                Status = $"{info.version} ({info.source}): only git packages update here";
                return;
            }

            _url = info.packageId.Substring(_packageName.Length + 1).Split('#')[0];
            Version.TryParse(info.version, out _installed);
            try
            {
                string repository = _url.Split('?')[0]; // ?path= is Unity's, git doesn't know it
                ReadLatest(await Task.Run(() => ListTags(repository)));
                Status = CanUpdate ? $"{info.version}  >  {_latestTag}" : $"{info.version}, up to date";
            }
            catch (Exception exception)
            {
                Status = $"{info.version}, couldn't check: {exception.Message}";
            }
        }

        // A line per tag: "hash refs/tags/0.8.0". Tags that aren't a version don't count
        private void ReadLatest(string tags)
        {
            foreach (string line in tags.Split('\n'))
            {
                int start = line.IndexOf(TAG_PREFIX, StringComparison.Ordinal);
                if (start < 0)
                {
                    continue;
                }

                string tag = line.Substring(start + TAG_PREFIX.Length).Trim();
                if (Version.TryParse(tag.TrimStart('v'), out Version version) && (_latest == null || version > _latest))
                {
                    _latest = version;
                    _latestTag = tag;
                }
            }
        }

        private static string ListTags(string repository)
        {
            var start = new ProcessStartInfo("git", $"ls-remote --tags --refs \"{repository}\"")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            start.EnvironmentVariables["GIT_TERMINAL_PROMPT"] = "0"; // fail instead of waiting for a password
            using (Process git = Process.Start(start))
            {
                string output = git.StandardOutput.ReadToEnd();
                string error = git.StandardError.ReadToEnd();
                git.WaitForExit();
                if (git.ExitCode != 0)
                {
                    throw new InvalidOperationException(error.Trim());
                }

                return output;
            }
        }
    }
}
