using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000071 RID: 113
	[Guid("000C0330-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface BalloonLabel : _IMsoDispObj
	{
		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000439 RID: 1081
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600043A RID: 1082
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x0600043B RID: 1083
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x0600043C RID: 1084
		[DispId(1610809345)]
		string Name { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600043D RID: 1085
		[DispId(1610809346)]
		object Parent { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600043F RID: 1087
		// (set) Token: 0x0600043E RID: 1086
		[DispId(1610809347)]
		string Text { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
