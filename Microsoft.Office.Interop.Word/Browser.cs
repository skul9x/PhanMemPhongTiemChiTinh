using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000107 RID: 263
	[Guid("0002092E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Browser
	{
		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000A15 RID: 2581
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000A16 RID: 2582
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000A17 RID: 2583
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000A18 RID: 2584
		// (set) Token: 0x06000A19 RID: 2585
		[DispId(1)]
		WdBrowseTarget Target { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A1A RID: 2586
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Next();

		// Token: 0x06000A1B RID: 2587
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Previous();
	}
}
