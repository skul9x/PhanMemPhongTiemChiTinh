using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001D8 RID: 472
	[Guid("000209DD-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Email
	{
		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06001550 RID: 5456
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06001551 RID: 5457
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06001552 RID: 5458
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06001553 RID: 5459
		[DispId(105)]
		EmailAuthor CurrentEmailAuthor { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
