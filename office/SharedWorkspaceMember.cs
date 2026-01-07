using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E4 RID: 228
	[TypeLibType(4288)]
	[DefaultMember("DomainName")]
	[Guid("000C0381-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SharedWorkspaceMember : _IMsoDispObj
	{
		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060007E5 RID: 2021
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060007E6 RID: 2022
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060007E7 RID: 2023
		[DispId(0)]
		[IndexerName("DomainName")]
		string DomainName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060007E8 RID: 2024
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060007E9 RID: 2025
		[DispId(2)]
		string Email { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060007EA RID: 2026
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060007EB RID: 2027
		[DispId(4)]
		string Id { [TypeLibFunc(64)] [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060007EC RID: 2028
		[DispId(5)]
		object Parent { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
