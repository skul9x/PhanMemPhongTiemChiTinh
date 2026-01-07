using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E1 RID: 225
	[Guid("000C0372-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoEServicesDialog
	{
		// Token: 0x060007C6 RID: 1990
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close([In] bool ApplyWebComponentChanges = false);

		// Token: 0x060007C7 RID: 1991
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddTrustedDomain([MarshalAs(UnmanagedType.BStr)] [In] string Domain);

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060007C8 RID: 1992
		[DispId(1610743810)]
		string ApplicationName { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060007C9 RID: 1993
		[DispId(1610743811)]
		object Application { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060007CA RID: 1994
		[DispId(1610743812)]
		object WebComponent { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060007CB RID: 1995
		[DispId(1610743813)]
		object ClipArt { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
