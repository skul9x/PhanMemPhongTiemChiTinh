using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200005E RID: 94
	[TypeLibType(4304)]
	[Guid("000C0318-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeNode : _IMsoDispObj
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060002AE RID: 686
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060002AF RID: 687
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060002B0 RID: 688
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060002B1 RID: 689
		[DispId(100)]
		MsoEditingType EditingType { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060002B2 RID: 690
		[DispId(101)]
		object Points { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060002B3 RID: 691
		[DispId(102)]
		MsoSegmentType SegmentType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
