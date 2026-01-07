using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000011 RID: 17
	[Guid("000208D5-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeIdentifier]
	[CompilerGenerated]
	[ComImport]
	public interface _Application
	{
		// Token: 0x0600006D RID: 109
		void _VtblGap1_45();

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600006E RID: 110
		Workbooks Workbooks { [DispId(572)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600006F RID: 111
		void _VtblGap2_66();

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000070 RID: 112
		// (set) Token: 0x06000071 RID: 113
		bool DisplayAlerts { [DispId(343)] [LCIDConversion(0)] get; [LCIDConversion(0)] [DispId(343)] [param: In] set; }

		// Token: 0x06000072 RID: 114
		void _VtblGap3_109();

		// Token: 0x06000073 RID: 115
		[DispId(302)]
		void Quit();

		// Token: 0x06000074 RID: 116
		void _VtblGap4_51();

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000075 RID: 117
		// (set) Token: 0x06000076 RID: 118
		bool Visible { [DispId(558)] [LCIDConversion(0)] get; [LCIDConversion(0)] [DispId(558)] [param: In] set; }
	}
}
