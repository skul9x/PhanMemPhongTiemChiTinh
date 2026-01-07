using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000C3 RID: 195
	[Guid("000C0367-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[DefaultMember("Type")]
	[ComImport]
	public interface SearchScope : _IMsoDispObj
	{
		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060006A5 RID: 1701
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060006A6 RID: 1702
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060006A7 RID: 1703
		[DispId(0)]
		[IndexerName("Type")]
		MsoSearchIn Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060006A8 RID: 1704
		[DispId(1)]
		ScopeFolder ScopeFolder { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
