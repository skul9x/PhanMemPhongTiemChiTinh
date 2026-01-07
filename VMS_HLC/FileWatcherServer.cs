using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using NLog;

namespace VMS.FSW
{
	// Token: 0x02000005 RID: 5
	public abstract class FileWatcherServer : IFileWatcherServer, IFileWatcherServerHandler
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002108 File Offset: 0x00000308
		public void AddWatcher(string folderPath, int intervalTime)
		{
			try
			{
				WatcherObject watcherObject = new WatcherObject(folderPath, intervalTime);
				watcherObject.Change += this.OnChanged;
				watcherObject.Rename += this.OnRenamed;
				this._watchers.Add(watcherObject);
			}
			catch (Exception ex)
			{
				this.MyLog.Error(string.Format("AddWatcher.Exception-->{0}", ex.Message));
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000218C File Offset: 0x0000038C
		public void AddWatcher(string folderPath)
		{
			try
			{
				WatcherObject watcherObject = new WatcherObject(folderPath);
				watcherObject.Change += this.OnChanged;
				watcherObject.Rename += this.OnRenamed;
				this._watchers.Add(watcherObject);
			}
			catch (Exception ex)
			{
				this.MyLog.Error(string.Format("AddWatcher.Exception-->{0}", ex.Message));
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000220C File Offset: 0x0000040C
		public void StartServer()
		{
			try
			{
				foreach (WatcherObject watcher in this._watchers)
				{
					Thread watcherThread = new Thread(new ThreadStart(watcher.StartWatch));
					this._threads.Add(watcherThread);
					watcherThread.Start();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000229C File Offset: 0x0000049C
		public void StopServer()
		{
			try
			{
				foreach (Thread thread in this._threads)
				{
					try
					{
						thread.Abort();
					}
					catch (Exception)
					{
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000013 RID: 19
		public abstract void OnChanged(object source, FileSystemEventArgs e);

		// Token: 0x06000014 RID: 20
		public abstract void OnRenamed(object source, RenamedEventArgs e);

		// Token: 0x04000005 RID: 5
		private readonly List<WatcherObject> _watchers = new List<WatcherObject>();

		// Token: 0x04000006 RID: 6
		public Logger MyLog = LogManager.GetLogger("ASTM_AnalysisService");

		// Token: 0x04000007 RID: 7
		private readonly List<Thread> _threads = new List<Thread>();
	}
}
