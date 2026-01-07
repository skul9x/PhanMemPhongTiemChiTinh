using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000A9 RID: 169
	[DefaultMember("_Default")]
	[TypeIdentifier]
	[Guid("000208D5-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	[ComImport]
	public interface _Application
	{
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600071B RID: 1819
		Application Application { [DispId(148)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600071C RID: 1820
		void _VtblGap1_44();

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600071D RID: 1821
		Workbooks Workbooks { [DispId(572)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600071E RID: 1822
		void _VtblGap2_66();

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600071F RID: 1823
		// (set) Token: 0x06000720 RID: 1824
		bool DisplayAlerts { [DispId(343)] [LCIDConversion(0)] get; [LCIDConversion(0)] [DispId(343)] [param: In] set; }

		// Token: 0x06000721 RID: 1825
		void _VtblGap3_45();

		// Token: 0x06000722 RID: 1826
		[LCIDConversion(1)]
		[DispId(1087)]
		double InchesToPoints([In] double Inches);

		// Token: 0x06000723 RID: 1827
		void _VtblGap4_63();

		// Token: 0x06000724 RID: 1828
		[DispId(302)]
		void Quit();

		// Token: 0x06000725 RID: 1829
		void _VtblGap5_51();

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000726 RID: 1830
		// (set) Token: 0x06000727 RID: 1831
		bool Visible { [LCIDConversion(0)] [DispId(558)] get; [DispId(558)] [LCIDConversion(0)] [param: In] set; }
	}
}
