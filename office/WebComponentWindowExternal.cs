using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000DB RID: 219
	[Guid("000CD101-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface WebComponentWindowExternal
	{
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000730 RID: 1840
		[DispId(1)]
		int InterfaceVersion { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000731 RID: 1841
		[DispId(2)]
		string ApplicationName { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000732 RID: 1842
		[DispId(3)]
		int ApplicationVersion { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000733 RID: 1843
		[DispId(4)]
		object Application { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000734 RID: 1844
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CloseWindow();

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000735 RID: 1845
		[DispId(6)]
		WebComponent WebComponent { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
