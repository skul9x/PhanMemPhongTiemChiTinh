using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000C2 RID: 194
	[DefaultMember("Name")]
	[Guid("000C0368-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface ScopeFolder : _IMsoDispObj
	{
		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600069F RID: 1695
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x060006A0 RID: 1696
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x060006A1 RID: 1697
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x060006A2 RID: 1698
		[DispId(2)]
		string Path { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x060006A3 RID: 1699
		[DispId(3)]
		ScopeFolders ScopeFolders { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060006A4 RID: 1700
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToSearchFolders();
	}
}
