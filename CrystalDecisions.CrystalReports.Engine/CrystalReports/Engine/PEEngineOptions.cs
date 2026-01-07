using System;
using System.Runtime.InteropServices;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000013 RID: 19
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct PEEngineOptions
	{
		// Token: 0x04000012 RID: 18
		public ushort StructSize;

		// Token: 0x04000013 RID: 19
		public ushort openEngineType;

		// Token: 0x04000014 RID: 20
		public int multiThreadedClonedJobs;

		// Token: 0x04000015 RID: 21
		public int skipPerTaskInit;

		// Token: 0x04000016 RID: 22
		public int skipOleInit;

		// Token: 0x04000017 RID: 23
		public uint maxNBackgroundThreads;

		// Token: 0x04000018 RID: 24
		public int useClonedJobsToOpen;

		// Token: 0x04000019 RID: 25
		public int usePrioritizedBackgroundThread;
	}
}
