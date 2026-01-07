using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000107 RID: 263
	[Guid("0002092E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Browser
	{
		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000892 RID: 2194
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000893 RID: 2195
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000894 RID: 2196
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000895 RID: 2197
		// (set) Token: 0x06000896 RID: 2198
		[DispId(1)]
		WdBrowseTarget Target { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000897 RID: 2199
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Next();

		// Token: 0x06000898 RID: 2200
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Previous();
	}
}
