using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200013D RID: 317
	[Guid("00020987-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PageNumber
	{
		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06000C64 RID: 3172
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06000C65 RID: 3173
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06000C66 RID: 3174
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06000C67 RID: 3175
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06000C68 RID: 3176
		// (set) Token: 0x06000C69 RID: 3177
		[DispId(3)]
		WdPageNumberAlignment Alignment { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C6A RID: 3178
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000C6B RID: 3179
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000C6C RID: 3180
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000C6D RID: 3181
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
