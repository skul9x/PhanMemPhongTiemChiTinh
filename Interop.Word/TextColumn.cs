using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200012A RID: 298
	[TypeLibType(4288)]
	[Guid("00020974-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TextColumn
	{
		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06000AEC RID: 2796
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06000AED RID: 2797
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06000AEE RID: 2798
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06000AEF RID: 2799
		// (set) Token: 0x06000AF0 RID: 2800
		[DispId(100)]
		float Width { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06000AF1 RID: 2801
		// (set) Token: 0x06000AF2 RID: 2802
		[DispId(101)]
		float SpaceAfter { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
