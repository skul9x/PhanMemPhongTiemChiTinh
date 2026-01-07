using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001D5 RID: 469
	[Guid("000209D7-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface EmailAuthor
	{
		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06001537 RID: 5431
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06001538 RID: 5432
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06001539 RID: 5433
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x0600153A RID: 5434
		[DispId(103)]
		Style Style { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
