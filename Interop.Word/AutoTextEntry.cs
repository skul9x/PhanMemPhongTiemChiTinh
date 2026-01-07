using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000100 RID: 256
	[Guid("00020936-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Value")]
	[ComImport]
	public interface AutoTextEntry
	{
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x0600080D RID: 2061
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x0600080E RID: 2062
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x0600080F RID: 2063
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000810 RID: 2064
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000811 RID: 2065
		// (set) Token: 0x06000812 RID: 2066
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000813 RID: 2067
		[DispId(3)]
		string StyleName { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000814 RID: 2068
		// (set) Token: 0x06000815 RID: 2069
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000816 RID: 2070
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000817 RID: 2071
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Insert([MarshalAs(UnmanagedType.Interface)] [In] Range Where, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RichText);
	}
}
