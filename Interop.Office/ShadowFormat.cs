using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000061 RID: 97
	[TypeLibType(4304)]
	[Guid("000C031B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShadowFormat : _IMsoDispObj
	{
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060002D6 RID: 726
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060002D7 RID: 727
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060002D8 RID: 728
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060002D9 RID: 729
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetX([In] float Increment);

		// Token: 0x060002DA RID: 730
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetY([In] float Increment);

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060002DB RID: 731
		// (set) Token: 0x060002DC RID: 732
		[DispId(100)]
		ColorFormat ForeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060002DD RID: 733
		// (set) Token: 0x060002DE RID: 734
		[DispId(101)]
		MsoTriState Obscured { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060002DF RID: 735
		// (set) Token: 0x060002E0 RID: 736
		[DispId(102)]
		float OffsetX { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060002E1 RID: 737
		// (set) Token: 0x060002E2 RID: 738
		[DispId(103)]
		float OffsetY { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060002E3 RID: 739
		// (set) Token: 0x060002E4 RID: 740
		[DispId(104)]
		float Transparency { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060002E5 RID: 741
		// (set) Token: 0x060002E6 RID: 742
		[DispId(105)]
		MsoShadowType Type { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060002E7 RID: 743
		// (set) Token: 0x060002E8 RID: 744
		[DispId(106)]
		MsoTriState Visible { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
