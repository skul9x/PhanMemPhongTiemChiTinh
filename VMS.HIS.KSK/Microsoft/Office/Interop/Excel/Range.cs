using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000015 RID: 21
	[TypeIdentifier]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	[Guid("00020846-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	[ComImport]
	public interface Range
	{
		// Token: 0x06000083 RID: 131
		void _VtblGap1_45();

		// Token: 0x1700000D RID: 13
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnIndex]
		{
			[DispId(0)]
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.Struct)]
			get;
			[DispId(0)]
			[PreserveSig]
			[param: MarshalAs(UnmanagedType.Struct)]
			[param: In]
			[param: Optional]
			set;
		}

		// Token: 0x06000086 RID: 134
		void _VtblGap2_126();

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000087 RID: 135
		// (set) Token: 0x06000088 RID: 136
		object Value { [DispId(6)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(6)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }
	}
}
