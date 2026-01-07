using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200014A RID: 330
	[Guid("00020994-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ListGallery
	{
		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06000CE7 RID: 3303
		[DispId(1)]
		ListTemplates ListTemplates { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06000CE8 RID: 3304
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06000CE9 RID: 3305
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06000CEA RID: 3306
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06000CEB RID: 3307
		[DispId(101)]
		bool Modified { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000CEC RID: 3308
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset([In] int Index);
	}
}
