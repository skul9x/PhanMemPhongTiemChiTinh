using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001D9 RID: 473
	[Guid("000209DE-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HorizontalLineFormat
	{
		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06001554 RID: 5460
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06001555 RID: 5461
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06001556 RID: 5462
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06001557 RID: 5463
		// (set) Token: 0x06001558 RID: 5464
		[DispId(2)]
		float PercentWidth { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06001559 RID: 5465
		// (set) Token: 0x0600155A RID: 5466
		[DispId(3)]
		bool NoShade { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x0600155B RID: 5467
		// (set) Token: 0x0600155C RID: 5468
		[DispId(4)]
		WdHorizontalLineAlignment Alignment { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x0600155D RID: 5469
		// (set) Token: 0x0600155E RID: 5470
		[DispId(5)]
		WdHorizontalLineWidthType WidthType { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
