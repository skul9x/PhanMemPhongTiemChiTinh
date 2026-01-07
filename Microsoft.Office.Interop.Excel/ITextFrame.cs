using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001A9 RID: 425
	[Guid("0002443D-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ITextFrame
	{
		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06001DE5 RID: 7653
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06001DE6 RID: 7654
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06001DE7 RID: 7655
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06001DE8 RID: 7656
		// (set) Token: 0x06001DE9 RID: 7657
		[DispId(1745)]
		float MarginBottom { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06001DEA RID: 7658
		// (set) Token: 0x06001DEB RID: 7659
		[DispId(1746)]
		float MarginLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06001DEC RID: 7660
		// (set) Token: 0x06001DED RID: 7661
		[DispId(1747)]
		float MarginRight { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06001DEE RID: 7662
		// (set) Token: 0x06001DEF RID: 7663
		[DispId(1748)]
		float MarginTop { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06001DF0 RID: 7664
		// (set) Token: 0x06001DF1 RID: 7665
		[DispId(134)]
		MsoTextOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001DF2 RID: 7666
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Characters Characters([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06001DF3 RID: 7667
		// (set) Token: 0x06001DF4 RID: 7668
		[DispId(136)]
		XlHAlign HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06001DF5 RID: 7669
		// (set) Token: 0x06001DF6 RID: 7670
		[DispId(137)]
		XlVAlign VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06001DF7 RID: 7671
		// (set) Token: 0x06001DF8 RID: 7672
		[DispId(614)]
		bool AutoSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06001DF9 RID: 7673
		// (set) Token: 0x06001DFA RID: 7674
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06001DFB RID: 7675
		// (set) Token: 0x06001DFC RID: 7676
		[DispId(1749)]
		bool AutoMargins { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
