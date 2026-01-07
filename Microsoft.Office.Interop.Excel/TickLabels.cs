using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002BA RID: 698
	[Guid("000208C9-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface TickLabels
	{
		// Token: 0x17001D0E RID: 7438
		// (get) Token: 0x06003A90 RID: 14992
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D0F RID: 7439
		// (get) Token: 0x06003A91 RID: 14993
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D10 RID: 7440
		// (get) Token: 0x06003A92 RID: 14994
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003A93 RID: 14995
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001D11 RID: 7441
		// (get) Token: 0x06003A94 RID: 14996
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D12 RID: 7442
		// (get) Token: 0x06003A95 RID: 14997
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001D13 RID: 7443
		// (get) Token: 0x06003A96 RID: 14998
		// (set) Token: 0x06003A97 RID: 14999
		[DispId(193)]
		string NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D14 RID: 7444
		// (get) Token: 0x06003A98 RID: 15000
		// (set) Token: 0x06003A99 RID: 15001
		[DispId(194)]
		bool NumberFormatLinked { [DispId(194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D15 RID: 7445
		// (get) Token: 0x06003A9A RID: 15002
		// (set) Token: 0x06003A9B RID: 15003
		[DispId(1097)]
		object NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001D16 RID: 7446
		// (get) Token: 0x06003A9C RID: 15004
		// (set) Token: 0x06003A9D RID: 15005
		[DispId(134)]
		XlTickLabelOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003A9E RID: 15006
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001D17 RID: 7447
		// (get) Token: 0x06003A9F RID: 15007
		// (set) Token: 0x06003AA0 RID: 15008
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D18 RID: 7448
		// (get) Token: 0x06003AA1 RID: 15009
		// (set) Token: 0x06003AA2 RID: 15010
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001D19 RID: 7449
		// (get) Token: 0x06003AA3 RID: 15011
		[DispId(1890)]
		int Depth { [DispId(1890)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D1A RID: 7450
		// (get) Token: 0x06003AA4 RID: 15012
		// (set) Token: 0x06003AA5 RID: 15013
		[DispId(254)]
		int Offset { [DispId(254)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(254)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D1B RID: 7451
		// (get) Token: 0x06003AA6 RID: 15014
		// (set) Token: 0x06003AA7 RID: 15015
		[DispId(453)]
		int Alignment { [DispId(453)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(453)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D1C RID: 7452
		// (get) Token: 0x06003AA8 RID: 15016
		// (set) Token: 0x06003AA9 RID: 15017
		[DispId(2653)]
		bool MultiLevel { [DispId(2653)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2653)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D1D RID: 7453
		// (get) Token: 0x06003AAA RID: 15018
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
