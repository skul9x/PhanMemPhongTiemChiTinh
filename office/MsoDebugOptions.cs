using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000A7 RID: 167
	[TypeLibType(4304)]
	[Guid("000C035A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MsoDebugOptions : _IMsoDispObj
	{
		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600062B RID: 1579
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600062C RID: 1580
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x0600062D RID: 1581
		// (set) Token: 0x0600062E RID: 1582
		[DispId(4)]
		int FeatureReports { [TypeLibFunc(64)] [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x0600062F RID: 1583
		// (set) Token: 0x06000630 RID: 1584
		[DispId(5)]
		bool OutputToDebugger { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000631 RID: 1585
		// (set) Token: 0x06000632 RID: 1586
		[DispId(6)]
		bool OutputToFile { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000633 RID: 1587
		// (set) Token: 0x06000634 RID: 1588
		[DispId(7)]
		bool OutputToMessageBox { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
