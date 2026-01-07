using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000131 RID: 305
	[DefaultMember("Name")]
	[Guid("0002097B-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface AutoCaption
	{
		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06000BCB RID: 3019
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06000BCC RID: 3020
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06000BCD RID: 3021
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06000BCE RID: 3022
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06000BCF RID: 3023
		// (set) Token: 0x06000BD0 RID: 3024
		[DispId(1)]
		bool AutoInsert { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06000BD1 RID: 3025
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06000BD2 RID: 3026
		// (set) Token: 0x06000BD3 RID: 3027
		[DispId(3)]
		object CaptionLabel { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
