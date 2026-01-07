using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000EA RID: 234
	[TypeLibType(4288)]
	[Guid("000C037B-0000-0000-C000-000000000046")]
	[DefaultMember("URL")]
	[ComImport]
	public interface SharedWorkspaceFile : _IMsoDispObj
	{
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000812 RID: 2066
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000813 RID: 2067
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000814 RID: 2068
		[DispId(0)]
		[IndexerName("URL")]
		string URL { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000815 RID: 2069
		[DispId(1)]
		string CreatedBy { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000816 RID: 2070
		[DispId(2)]
		object CreatedDate { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000817 RID: 2071
		[DispId(3)]
		string ModifiedBy { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000818 RID: 2072
		[DispId(4)]
		object ModifiedDate { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000819 RID: 2073
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600081A RID: 2074
		[DispId(6)]
		object Parent { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
