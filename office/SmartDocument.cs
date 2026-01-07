using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E3 RID: 227
	[TypeLibType(4288)]
	[Guid("000C0377-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SmartDocument : _IMsoDispObj
	{
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060007DD RID: 2013
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060007DE RID: 2014
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060007DF RID: 2015
		// (set) Token: 0x060007E0 RID: 2016
		[DispId(1)]
		string SolutionID { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060007E1 RID: 2017
		// (set) Token: 0x060007E2 RID: 2018
		[DispId(2)]
		string SolutionURL { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060007E3 RID: 2019
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickSolution([In] bool ConsiderAllSchemas = false);

		// Token: 0x060007E4 RID: 2020
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshPane();
	}
}
