using System;
using NLog.Targets;

namespace NLog.Internal.FileAppenders
{
	/// <summary>
	/// Interface that provides parameters for create file function.
	/// </summary>
	// Token: 0x0200005E RID: 94
	internal interface ICreateFileParameters
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000263 RID: 611
		int ConcurrentWriteAttemptDelay { get; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000264 RID: 612
		int ConcurrentWriteAttempts { get; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000265 RID: 613
		bool ConcurrentWrites { get; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000266 RID: 614
		bool CreateDirs { get; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000267 RID: 615
		bool EnableFileDelete { get; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000268 RID: 616
		int BufferSize { get; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000269 RID: 617
		Win32FileAttributes FileAttributes { get; }
	}
}
