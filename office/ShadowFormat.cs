using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000061 RID: 97
	[Guid("000C031B-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ShadowFormat : _IMsoDispObj
	{
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060002E4 RID: 740
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060002E5 RID: 741
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060002E6 RID: 742
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060002E7 RID: 743
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetX([In] float Increment);

		// Token: 0x060002E8 RID: 744
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetY([In] float Increment);

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060002E9 RID: 745
		// (set) Token: 0x060002EA RID: 746
		[DispId(100)]
		ColorFormat ForeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060002EB RID: 747
		// (set) Token: 0x060002EC RID: 748
		[DispId(101)]
		MsoTriState Obscured { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060002ED RID: 749
		// (set) Token: 0x060002EE RID: 750
		[DispId(102)]
		float OffsetX { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060002EF RID: 751
		// (set) Token: 0x060002F0 RID: 752
		[DispId(103)]
		float OffsetY { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060002F1 RID: 753
		// (set) Token: 0x060002F2 RID: 754
		[DispId(104)]
		float Transparency { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060002F3 RID: 755
		// (set) Token: 0x060002F4 RID: 756
		[DispId(105)]
		MsoShadowType Type { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060002F5 RID: 757
		// (set) Token: 0x060002F6 RID: 758
		[DispId(106)]
		MsoTriState Visible { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
