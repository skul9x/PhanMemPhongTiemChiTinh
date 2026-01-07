using System;
using System.IO;
using System.Text;
using System.Threading;

namespace NLog.Internal
{
	/// <summary>
	/// Win32-optimized implementation of <see cref="T:NLog.Internal.ThreadIDHelper" />.
	/// </summary>
	// Token: 0x02000090 RID: 144
	internal class Win32ThreadIDHelper : ThreadIDHelper
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.Win32ThreadIDHelper" /> class.
		/// </summary>
		// Token: 0x06000345 RID: 837 RVA: 0x0000A6E4 File Offset: 0x000088E4
		public Win32ThreadIDHelper()
		{
			this.currentProcessID = NativeMethods.GetCurrentProcessId();
			StringBuilder stringBuilder = new StringBuilder(512);
			if (NativeMethods.GetModuleFileName(IntPtr.Zero, stringBuilder, stringBuilder.Capacity) == 0U)
			{
				throw new InvalidOperationException("Cannot determine program name.");
			}
			this.currentProcessName = stringBuilder.ToString();
			this.currentProcessBaseName = Path.GetFileNameWithoutExtension(this.currentProcessName);
		}

		/// <summary>
		/// Gets current thread ID.
		/// </summary>
		/// <value></value>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0000A748 File Offset: 0x00008948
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
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0000A754 File Offset: 0x00008954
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
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000A75C File Offset: 0x0000895C
		public override string CurrentProcessName
		{
			get
			{
				return this.currentProcessName;
			}
		}

		/// <summary>
		/// Gets current process name (excluding filename extension, if any).
		/// </summary>
		/// <value></value>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000A764 File Offset: 0x00008964
		public override string CurrentProcessBaseName
		{
			get
			{
				return this.currentProcessBaseName;
			}
		}

		// Token: 0x040000F8 RID: 248
		private readonly int currentProcessID;

		// Token: 0x040000F9 RID: 249
		private readonly string currentProcessName;

		// Token: 0x040000FA RID: 250
		private readonly string currentProcessBaseName;
	}
}
