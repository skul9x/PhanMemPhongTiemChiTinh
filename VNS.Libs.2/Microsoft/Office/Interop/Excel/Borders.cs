using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000B7 RID: 183
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	[Guid("00020855-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	[TypeIdentifier]
	[ComImport]
	public interface Borders : IEnumerable
	{
		// Token: 0x06000765 RID: 1893
		void _VtblGap1_9();

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000766 RID: 1894
		// (set) Token: 0x06000767 RID: 1895
		object LineStyle { [DispId(119)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(119)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000768 RID: 1896
		void _VtblGap2_5();

		// Token: 0x170001FA RID: 506
		[IndexerName("_Default")]
		Border this[[In] XlBordersIndex Index]
		{
			[DispId(0)]
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
