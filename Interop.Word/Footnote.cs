using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000F8 RID: 248
	[Guid("0002093F-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Footnote
	{
		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x0600078D RID: 1933
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600078E RID: 1934
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x0600078F RID: 1935
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000790 RID: 1936
		[DispId(4)]
		Range Range { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000791 RID: 1937
		[DispId(5)]
		Range Reference { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000792 RID: 1938
		[DispId(6)]
		int Index { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000793 RID: 1939
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
