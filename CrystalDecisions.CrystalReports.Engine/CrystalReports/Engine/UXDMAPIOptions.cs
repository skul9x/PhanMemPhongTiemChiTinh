using System;
using System.Runtime.InteropServices;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000039 RID: 57
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct UXDMAPIOptions
	{
		// Token: 0x0400006A RID: 106
		public ushort structSize;

		// Token: 0x0400006B RID: 107
		public string toList;

		// Token: 0x0400006C RID: 108
		public string ccList;

		// Token: 0x0400006D RID: 109
		public string subject;

		// Token: 0x0400006E RID: 110
		public string message;

		// Token: 0x0400006F RID: 111
		public ushort nRecipients;

		// Token: 0x04000070 RID: 112
		public IntPtr recipients;

		// Token: 0x04000071 RID: 113
		public string userName;

		// Token: 0x04000072 RID: 114
		public string password;

		// Token: 0x04000073 RID: 115
		public ushort nEncodedBytes;
	}
}
