using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x020000A7 RID: 167
	[TypeLibType(4304)]
	[Guid("000C035A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MsoDebugOptions : _IMsoDispObj
	{
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060005F3 RID: 1523
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060005F4 RID: 1524
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060005F5 RID: 1525
		// (set) Token: 0x060005F6 RID: 1526
		[DispId(4)]
		int FeatureReports { [DispId(4)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
