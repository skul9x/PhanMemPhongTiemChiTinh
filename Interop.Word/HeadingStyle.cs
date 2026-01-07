using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000141 RID: 321
	[TypeLibType(4288)]
	[DefaultMember("Style")]
	[Guid("0002098B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HeadingStyle
	{
		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06000C8F RID: 3215
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06000C90 RID: 3216
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06000C91 RID: 3217
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06000C92 RID: 3218
		// (set) Token: 0x06000C93 RID: 3219
		[DispId(0)]
		[IndexerName("Style")]
		object Style { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06000C94 RID: 3220
		// (set) Token: 0x06000C95 RID: 3221
		[DispId(2)]
		short Level { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C96 RID: 3222
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
