using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000112 RID: 274
	[TypeLibType(4288)]
	[Guid("00020923-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListEntry
	{
		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000942 RID: 2370
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000943 RID: 2371
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000944 RID: 2372
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000945 RID: 2373
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000946 RID: 2374
		// (set) Token: 0x06000947 RID: 2375
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000948 RID: 2376
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
