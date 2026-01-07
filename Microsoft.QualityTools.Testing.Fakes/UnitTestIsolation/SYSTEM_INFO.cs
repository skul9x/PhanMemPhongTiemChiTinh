using System;

namespace Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation
{
	// Token: 0x0200010A RID: 266
	internal struct SYSTEM_INFO
	{
		// Token: 0x04000068 RID: 104
		public PROCESSOR_ARCHITECTURE wProcessorArchitecture;

		// Token: 0x04000069 RID: 105
		public ushort wReserved;

		// Token: 0x0400006A RID: 106
		public uint dwPageSize;

		// Token: 0x0400006B RID: 107
		public int lpMinimumApplicationAddress;

		// Token: 0x0400006C RID: 108
		public int lpMaximumApplicationAddress;

		// Token: 0x0400006D RID: 109
		public uint dwActiveProcessorMask;

		// Token: 0x0400006E RID: 110
		public uint dwNumberOfProcessors;

		// Token: 0x0400006F RID: 111
		public uint dwProcessorType;

		// Token: 0x04000070 RID: 112
		public uint dwAllocationGranularity;

		// Token: 0x04000071 RID: 113
		public ushort wProcessorLevel;

		// Token: 0x04000072 RID: 114
		public ushort wProcessorRevision;
	}
}
