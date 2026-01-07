using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000071 RID: 113
	[DefaultMember("Item")]
	[Guid("000C0330-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface BalloonLabel : _IMsoDispObj
	{
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600040F RID: 1039
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000410 RID: 1040
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000411 RID: 1041
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000412 RID: 1042
		[DispId(1610809345)]
		string Name { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000413 RID: 1043
		[DispId(1610809346)]
		object Parent { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000415 RID: 1045
		// (set) Token: 0x06000414 RID: 1044
		[DispId(1610809347)]
		string Text { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
