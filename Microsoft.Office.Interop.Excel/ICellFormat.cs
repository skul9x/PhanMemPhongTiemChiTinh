using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001BB RID: 443
	[TypeLibType(4112)]
	[Guid("00024450-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ICellFormat
	{
		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06001F37 RID: 7991
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06001F38 RID: 7992
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06001F39 RID: 7993
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06001F3A RID: 7994
		// (set) Token: 0x06001F3B RID: 7995
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06001F3C RID: 7996
		// (set) Token: 0x06001F3D RID: 7997
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06001F3E RID: 7998
		// (set) Token: 0x06001F3F RID: 7999
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06001F40 RID: 8000
		// (set) Token: 0x06001F41 RID: 8001
		[DispId(193)]
		object NumberFormat { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06001F42 RID: 8002
		// (set) Token: 0x06001F43 RID: 8003
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06001F44 RID: 8004
		// (set) Token: 0x06001F45 RID: 8005
		[DispId(1063)]
		object AddIndent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06001F46 RID: 8006
		// (set) Token: 0x06001F47 RID: 8007
		[DispId(201)]
		object IndentLevel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06001F48 RID: 8008
		// (set) Token: 0x06001F49 RID: 8009
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06001F4A RID: 8010
		// (set) Token: 0x06001F4B RID: 8011
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06001F4C RID: 8012
		// (set) Token: 0x06001F4D RID: 8013
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06001F4E RID: 8014
		// (set) Token: 0x06001F4F RID: 8015
		[DispId(209)]
		object ShrinkToFit { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06001F50 RID: 8016
		// (set) Token: 0x06001F51 RID: 8017
		[DispId(276)]
		object WrapText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06001F52 RID: 8018
		// (set) Token: 0x06001F53 RID: 8019
		[DispId(269)]
		object Locked { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06001F54 RID: 8020
		// (set) Token: 0x06001F55 RID: 8021
		[DispId(262)]
		object FormulaHidden { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06001F56 RID: 8022
		// (set) Token: 0x06001F57 RID: 8023
		[DispId(208)]
		object MergeCells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06001F58 RID: 8024
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();
	}
}
