using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Permissions;
using System.Timers;
using NLog;
using VNS.Libs;

namespace VMS.FSW
{
	// Token: 0x02000009 RID: 9
	public class WatcherObject
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002FA0 File Offset: 0x000011A0
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002FB7 File Offset: 0x000011B7
		public string WatchedPath { get; set; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000026 RID: 38 RVA: 0x00002FC0 File Offset: 0x000011C0
		// (remove) Token: 0x06000027 RID: 39 RVA: 0x00002FFC File Offset: 0x000011FC
		public event OnChangeHandler Change;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000028 RID: 40 RVA: 0x00003038 File Offset: 0x00001238
		// (remove) Token: 0x06000029 RID: 41 RVA: 0x00003074 File Offset: 0x00001274
		public event OnRenameHandler Rename;

		// Token: 0x0600002A RID: 42 RVA: 0x000030B0 File Offset: 0x000012B0
		public WatcherObject(string resultPath)
		{
			this.WatchedPath = resultPath;
			this._watcherPathInfo = new DirectoryInfo(resultPath);
			this._myTimer.Elapsed += this._myTimer_Elapsed;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003128 File Offset: 0x00001328
		public WatcherObject(string resultPath, int intervalTime)
		{
			this.WatchedPath = resultPath;
			this._watcherPathInfo = new DirectoryInfo(resultPath);
			this._myTimer.Interval = (double)intervalTime;
			this._myTimer.Elapsed += this._myTimer_Elapsed;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000031B0 File Offset: 0x000013B0
		public WatcherObject()
		{
			this._myTimer.Elapsed += this._myTimer_Elapsed;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003214 File Offset: 0x00001414
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public void StartWatch()
		{
			try
			{
				this.MyLog.Trace("Start Watching...");
				if (Utility.Laygiatrithamsohethong("ASTM_SECURITY", "0", false) == "1")
				{
					NetworkCredential theNetworkCredential = new NetworkCredential(Utility.Laygiatrithamsohethong("ASTM_UID", "UserName", false), Utility.Laygiatrithamsohethong("ASTM_PWD", "PassWord", false));
					CredentialCache theNetcache = new CredentialCache();
					theNetcache.Add(new Uri(this.WatchedPath), "Basic", theNetworkCredential);
				}
				this._lastModifitime = this.GetlastModifiedTime();
				this._myTimer.Start();
			}
			catch (Exception ex)
			{
				this.MyLog.Error(string.Format("StartWatch.Exception-->{0}", ex.Message));
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000032EC File Offset: 0x000014EC
		private void _myTimer_Elapsed(object sender, ElapsedEventArgs e)
		{
			this._myTimer.Stop();
			try
			{
				List<string> fileList = new List<string>();
				this.MyLog.Trace(string.Format("Veryfying NetworkCredential...", new object[0]));
				if (Utility.Laygiatrithamsohethong("ASTM_SECURITY", "0", false) == "1")
				{
					NetworkCredential theNetworkCredential = new NetworkCredential(Utility.Laygiatrithamsohethong("ASTM_UID", "UserName", false), Utility.Laygiatrithamsohethong("ASTM_PWD", "PassWord", false));
					CredentialCache theNetcache = new CredentialCache();
					theNetcache.Add(new Uri(this.WatchedPath), "Basic", theNetworkCredential);
				}
				this.MyLog.Trace(string.Format("Gettings result files...", new object[0]));
				using (new NetworkConnection(this.WatchedPath, Utility.CreateCredentials(Utility.Laygiatrithamsohethong("ASTM_UID", "UserName", false), Utility.Laygiatrithamsohethong("ASTM_PWD", "PassWord", false))))
				{
					fileList = Directory.GetFiles(this.WatchedPath, "*.txt", SearchOption.TopDirectoryOnly).ToList<string>();
				}
				List<string> fileQuery = new List<string>();
				foreach (string f in fileList)
				{
					fileQuery.Add(f);
				}
				foreach (string s in fileQuery)
				{
					this.MyLog.Trace(string.Format("Invoking Analysis() method", new object[0]));
					this.Change(null, new FileSystemEventArgs(WatcherChangeTypes.Changed, this.WatchedPath, s.Substring(s.LastIndexOf('\\') + 1)));
					this._lastModifitime = new FileInfo(s).LastWriteTime;
				}
			}
			catch (Exception ex)
			{
				this.MyLog.Error(string.Format("StartWatch.Exception-->{0}", ex.Message));
			}
			finally
			{
				this._myTimer.Start();
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000035C8 File Offset: 0x000017C8
		private DateTime GetlastModifiedTime()
		{
			DateTime result;
			try
			{
				IEnumerable<FileInfo> fileList = null;
				if (Utility.Laygiatrithamsohethong("ASTM_SECURITY", "0", false) == "1")
				{
					NetworkCredential theNetworkCredential = new NetworkCredential(Utility.Laygiatrithamsohethong("ASTM_UID", "UserName", false), Utility.Laygiatrithamsohethong("ASTM_PWD", "PassWord", false));
					CredentialCache theNetcache = new CredentialCache();
					theNetcache.Add(new Uri(this.WatchedPath), "Basic", theNetworkCredential);
				}
				using (new NetworkConnection(this.WatchedPath, Utility.CreateCredentials(Utility.Laygiatrithamsohethong("ASTM_UID", "UserName", false), Utility.Laygiatrithamsohethong("ASTM_PWD", "PassWord", false))))
				{
					fileList = this._watcherPathInfo.GetFiles("*.txt", SearchOption.TopDirectoryOnly);
				}
				if (!fileList.Any<FileInfo>())
				{
					result = DateTime.Now;
				}
				else
				{
					result = (from file in fileList
					orderby file.LastWriteTime descending
					select file.LastWriteTime).FirstOrDefault<DateTime>();
				}
			}
			catch (Exception)
			{
				result = DateTime.Now;
			}
			return result;
		}

		// Token: 0x0400000B RID: 11
		private readonly Timer _myTimer = new Timer(15000.0);

		// Token: 0x0400000C RID: 12
		private readonly DirectoryInfo _watcherPathInfo;

		// Token: 0x0400000D RID: 13
		public Dictionary<string, FileSystemEventArgs> ListEvent = new Dictionary<string, FileSystemEventArgs>();

		// Token: 0x0400000E RID: 14
		public Dictionary<string, object> ListObject = new Dictionary<string, object>();

		// Token: 0x0400000F RID: 15
		private FileSystemWatcher _fileWatcher;

		// Token: 0x04000010 RID: 16
		private DateTime _lastModifitime = DateTime.Now;

		// Token: 0x04000011 RID: 17
		public Logger MyLog;
	}
}
