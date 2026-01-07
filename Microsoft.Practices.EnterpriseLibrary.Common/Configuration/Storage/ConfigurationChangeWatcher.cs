using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Storage
{
	// Token: 0x0200009B RID: 155
	public abstract class ConfigurationChangeWatcher : IConfigurationChangeWatcher, IDisposable
	{
		// Token: 0x06000389 RID: 905 RVA: 0x00009FCA File Offset: 0x00008FCA
		public static void SetDefaultPollDelayInMilliseconds(int newDefaultPollDelayInMilliseconds)
		{
			ConfigurationChangeWatcher.defaultPollDelayInMilliseconds = newDefaultPollDelayInMilliseconds;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00009FD2 File Offset: 0x00008FD2
		public static void ResetDefaultPollDelay()
		{
			ConfigurationChangeWatcher.defaultPollDelayInMilliseconds = 15000;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00009FDE File Offset: 0x00008FDE
		public void SetPollDelayInMilliseconds(int newDelayInMilliseconds)
		{
			this.pollDelayInMilliseconds = newDelayInMilliseconds;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00009FE7 File Offset: 0x00008FE7
		public ConfigurationChangeWatcher()
		{
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000A010 File Offset: 0x00009010
		~ConfigurationChangeWatcher()
		{
			this.Disposing(false);
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600038E RID: 910 RVA: 0x0000A040 File Offset: 0x00009040
		// (remove) Token: 0x0600038F RID: 911 RVA: 0x0000A053 File Offset: 0x00009053
		public event ConfigurationChangedEventHandler ConfigurationChanged
		{
			add
			{
				this.eventHandlers.AddHandler(ConfigurationChangeWatcher.configurationChangedKey, value);
			}
			remove
			{
				this.eventHandlers.RemoveHandler(ConfigurationChangeWatcher.configurationChangedKey, value);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000390 RID: 912
		public abstract string SectionName { get; }

		// Token: 0x06000391 RID: 913 RVA: 0x0000A068 File Offset: 0x00009068
		public void StartWatching()
		{
			lock (this.lockObj)
			{
				if (this.pollingThread == null)
				{
					this.pollingStatus = new ConfigurationChangeWatcher.PollingStatus(true);
					this.pollingThread = new Thread(new ParameterizedThreadStart(this.Poller));
					this.pollingThread.IsBackground = true;
					this.pollingThread.Name = this.BuildThreadName();
					this.pollingThread.Start(this.pollingStatus);
				}
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000A0F4 File Offset: 0x000090F4
		public void StopWatching()
		{
			lock (this.lockObj)
			{
				if (this.pollingThread != null)
				{
					this.pollingStatus.Polling = false;
					this.pollingStatus = null;
					this.pollingThread = null;
				}
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000A14C File Offset: 0x0000914C
		public void Dispose()
		{
			this.Disposing(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000A15B File Offset: 0x0000915B
		protected virtual void Disposing(bool isDisposing)
		{
			if (isDisposing)
			{
				this.eventHandlers.Dispose();
				this.StopWatching();
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000A174 File Offset: 0x00009174
		protected virtual void OnConfigurationChanged()
		{
			ConfigurationChangedEventHandler configurationChangedEventHandler = (ConfigurationChangedEventHandler)this.eventHandlers[ConfigurationChangeWatcher.configurationChangedKey];
			ConfigurationChangedEventArgs e = this.BuildEventData();
			try
			{
				if (configurationChangedEventHandler != null)
				{
					foreach (ConfigurationChangedEventHandler configurationChangedEventHandler2 in configurationChangedEventHandler.GetInvocationList())
					{
						if (configurationChangedEventHandler2 != null)
						{
							configurationChangedEventHandler2(this, e);
						}
					}
				}
			}
			catch (Exception e2)
			{
				this.LogException(e2);
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000A1F0 File Offset: 0x000091F0
		private void LogException(Exception e)
		{
			try
			{
				EventLog.WriteEntry(this.GetEventSourceName(), Resources.ExceptionEventRaisingFailed + base.GetType().FullName + " :" + e.Message, EventLogEntryType.Error);
			}
			catch
			{
			}
		}

		// Token: 0x06000397 RID: 919
		protected abstract DateTime GetCurrentLastWriteTime();

		// Token: 0x06000398 RID: 920
		protected abstract string BuildThreadName();

		// Token: 0x06000399 RID: 921
		protected abstract ConfigurationChangedEventArgs BuildEventData();

		// Token: 0x0600039A RID: 922
		protected abstract string GetEventSourceName();

		// Token: 0x0600039B RID: 923 RVA: 0x0000A240 File Offset: 0x00009240
		private void Poller(object parameter)
		{
			this.lastWriteTime = DateTime.MinValue;
			DateTime dateTime = DateTime.MinValue;
			ConfigurationChangeWatcher.PollingStatus pollingStatus = (ConfigurationChangeWatcher.PollingStatus)parameter;
			while (pollingStatus.Polling)
			{
				dateTime = this.GetCurrentLastWriteTime();
				if (dateTime != DateTime.MinValue)
				{
					if (this.lastWriteTime.Equals(DateTime.MinValue))
					{
						this.lastWriteTime = dateTime;
					}
					else if (!this.lastWriteTime.Equals(dateTime))
					{
						this.lastWriteTime = dateTime;
						this.OnConfigurationChanged();
					}
				}
				Thread.Sleep(this.pollDelayInMilliseconds);
			}
		}

		// Token: 0x04000102 RID: 258
		private static readonly object configurationChangedKey = new object();

		// Token: 0x04000103 RID: 259
		private static int defaultPollDelayInMilliseconds = 15000;

		// Token: 0x04000104 RID: 260
		private int pollDelayInMilliseconds = ConfigurationChangeWatcher.defaultPollDelayInMilliseconds;

		// Token: 0x04000105 RID: 261
		private Thread pollingThread;

		// Token: 0x04000106 RID: 262
		private EventHandlerList eventHandlers = new EventHandlerList();

		// Token: 0x04000107 RID: 263
		private DateTime lastWriteTime;

		// Token: 0x04000108 RID: 264
		private ConfigurationChangeWatcher.PollingStatus pollingStatus;

		// Token: 0x04000109 RID: 265
		private object lockObj = new object();

		// Token: 0x0200009C RID: 156
		private class PollingStatus
		{
			// Token: 0x0600039D RID: 925 RVA: 0x0000A2DA File Offset: 0x000092DA
			public PollingStatus(bool polling)
			{
				this.polling = polling;
			}

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x0600039E RID: 926 RVA: 0x0000A2E9 File Offset: 0x000092E9
			// (set) Token: 0x0600039F RID: 927 RVA: 0x0000A2F1 File Offset: 0x000092F1
			public bool Polling
			{
				get
				{
					return this.polling;
				}
				set
				{
					this.polling = value;
				}
			}

			// Token: 0x0400010A RID: 266
			private bool polling;
		}
	}
}
