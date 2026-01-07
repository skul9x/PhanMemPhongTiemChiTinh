using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace NLog.Internal
{
	/// <summary>
	/// Portable implementation of <see cref="T:NLog.Internal.ThreadIDHelper" />.
	/// </summary>
	// Token: 0x0200007E RID: 126
	internal class PortableThreadIDHelper : ThreadIDHelper
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.PortableThreadIDHelper" /> class.
		/// </summary>
		// Token: 0x06000307 RID: 775 RVA: 0x00009979 File Offset: 0x00007B79
		public PortableThreadIDHelper()
		{
			this.currentProcessID = Process.GetCurrentProcess().Id;
		}

		/// <summary>
		/// Gets current thread ID.
		/// </summary>
		/// <value></value>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00009991 File Offset: 0x00007B91
		public override int CurrentThreadID
		{
			get
			{
				return Thread.CurrentThread.ManagedThreadId;
			}
		}

		/// <summary>
		/// Gets current process ID.
		/// </summary>
		/// <value></value>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000999D File Offset: 0x00007B9D
		public override int CurrentProcessID
		{
			get
			{
				return this.currentProcessID;
			}
		}

		/// <summary>
		/// Gets current process name.
		/// </summary>
		/// <value></value>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600030A RID: 778 RVA: 0x000099A5 File Offset: 0x00007BA5
		public override string CurrentProcessName
		{
			get
			{
				this.GetProcessName();
				return this.currentProcessName;
			}
		}

		/// <summary>
		/// Gets current process name (excluding filename extension, if any).
		/// </summary>
		/// <value></value>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600030B RID: 779 RVA: 0x000099B3 File Offset: 0x00007BB3
		public override string CurrentProcessBaseName
		{
			get
			{
				this.GetProcessName();
				return this.currentProcessBaseName;
			}
		}

		/// <summary>
		/// Gets the name of the process.
		/// </summary>
		// Token: 0x0600030C RID: 780 RVA: 0x000099C4 File Offset: 0x00007BC4
		private void GetProcessName()
		{
			if (this.currentProcessName == null)
			{
				try
				{
					this.currentProcessName = Process.GetCurrentProcess().MainModule.FileName;
				}
				catch (Exception exception)
				{
					if (exception.MustBeRethrown())
					{
						throw;
					}
					this.currentProcessName = "<unknown>";
				}
				this.currentProcessBaseName = Path.GetFileNameWithoutExtension(this.currentProcessName);
			}
		}

		// Token: 0x040000C9 RID: 201
		private const string UnknownProcessName = "<unknown>";

		// Token: 0x040000CA RID: 202
		private readonly int currentProcessID;

		// Token: 0x040000CB RID: 203
		private string currentProcessName;

		// Token: 0x040000CC RID: 204
		private string currentProcessBaseName;
	}
}
