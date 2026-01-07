using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200012D RID: 301
	[Guid("00020977-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TableOfAuthoritiesCategory
	{
		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06000BA6 RID: 2982
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06000BA7 RID: 2983
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06000BA8 RID: 2984
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06000BA9 RID: 2985
		// (set) Token: 0x06000BAA RID: 2986
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06000BAB RID: 2987
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
