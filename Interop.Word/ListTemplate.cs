using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000145 RID: 325
	[Guid("0002098F-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ListTemplate
	{
		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06000CBF RID: 3263
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06000CC0 RID: 3264
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06000CC1 RID: 3265
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06000CC2 RID: 3266
		// (set) Token: 0x06000CC3 RID: 3267
		[DispId(1)]
		bool OutlineNumbered { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06000CC4 RID: 3268
		// (set) Token: 0x06000CC5 RID: 3269
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06000CC6 RID: 3270
		[DispId(2)]
		ListLevels ListLevels { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000CC7 RID: 3271
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListTemplate Convert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);
	}
}
