using System;
using System.Collections.Generic;
using System.IO;
using NLog.Common;

namespace NLog.Internal
{
	/// <summary>
	/// Watches multiple files at the same time and raises an event whenever 
	/// a single change is detected in any of those files.
	/// </summary>
	// Token: 0x0200006D RID: 109
	internal class MultiFileWatcher : IDisposable
	{
		/// <summary>
		/// Occurs when a change is detected in one of the monitored files.
		/// </summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060002A0 RID: 672 RVA: 0x00008A11 File Offset: 0x00006C11
		// (remove) Token: 0x060002A1 RID: 673 RVA: 0x00008A2A File Offset: 0x00006C2A
		public event EventHandler OnChange;

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x060002A2 RID: 674 RVA: 0x00008A43 File Offset: 0x00006C43
		public void Dispose()
		{
			this.StopWatching();
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Stops the watching.
		/// </summary>
		// Token: 0x060002A3 RID: 675 RVA: 0x00008A54 File Offset: 0x00006C54
		public void StopWatching()
		{
			lock (this)
			{
				foreach (FileSystemWatcher fileSystemWatcher in this.watchers)
				{
					InternalLogger.Info("Stopping file watching for path '{0}' filter '{1}'", new object[]
					{
						fileSystemWatcher.Path,
						fileSystemWatcher.Filter
					});
					fileSystemWatcher.EnableRaisingEvents = false;
					fileSystemWatcher.Dispose();
				}
				this.watchers.Clear();
			}
		}

		/// <summary>
		/// Watches the specified files for changes.
		/// </summary>
		/// <param name="fileNames">The file names.</param>
		// Token: 0x060002A4 RID: 676 RVA: 0x00008AFC File Offset: 0x00006CFC
		public void Watch(IEnumerable<string> fileNames)
		{
			if (fileNames == null)
			{
				return;
			}
			foreach (string fileName in fileNames)
			{
				this.Watch(fileName);
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00008B48 File Offset: 0x00006D48
		internal void Watch(string fileName)
		{
			FileSystemWatcher fileSystemWatcher = new FileSystemWatcher
			{
				Path = Path.GetDirectoryName(fileName),
				Filter = Path.GetFileName(fileName),
				NotifyFilter = (NotifyFilters.Attributes | NotifyFilters.Size | NotifyFilters.LastWrite | NotifyFilters.CreationTime | NotifyFilters.Security)
			};
			fileSystemWatcher.Created += this.OnWatcherChanged;
			fileSystemWatcher.Changed += this.OnWatcherChanged;
			fileSystemWatcher.Deleted += this.OnWatcherChanged;
			fileSystemWatcher.EnableRaisingEvents = true;
			InternalLogger.Info("Watching path '{0}' filter '{1}' for changes.", new object[]
			{
				fileSystemWatcher.Path,
				fileSystemWatcher.Filter
			});
			lock (this)
			{
				this.watchers.Add(fileSystemWatcher);
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00008C10 File Offset: 0x00006E10
		private void OnWatcherChanged(object source, FileSystemEventArgs e)
		{
			lock (this)
			{
				if (this.OnChange != null)
				{
					this.OnChange(source, e);
				}
			}
		}

		// Token: 0x040000B5 RID: 181
		private List<FileSystemWatcher> watchers = new List<FileSystemWatcher>();
	}
}
