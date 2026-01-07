using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000141 RID: 321
	[TypeLibType(4288)]
	[Guid("0002098B-0000-0000-C000-000000000046")]
	[DefaultMember("Style")]
	[ComImport]
	public interface HeadingStyle
	{
		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06000E87 RID: 3719
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06000E88 RID: 3720
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06000E89 RID: 3721
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06000E8A RID: 3722
		// (set) Token: 0x06000E8B RID: 3723
		[DispId(0)]
		[IndexerName("Style")]
		object Style { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06000E8C RID: 3724
		// (set) Token: 0x06000E8D RID: 3725
		[DispId(2)]
		short Level { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000E8E RID: 3726
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
