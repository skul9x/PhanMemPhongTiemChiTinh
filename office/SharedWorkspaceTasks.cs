using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E9 RID: 233
	[TypeLibType(4288)]
	[Guid("000C037A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SharedWorkspaceTasks : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x0600080A RID: 2058
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x0600080B RID: 2059
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000440 RID: 1088
		[DispId(0)]
		SharedWorkspaceTask this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x0600080D RID: 2061
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600080E RID: 2062
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SharedWorkspaceTask Add([MarshalAs(UnmanagedType.BStr)] [In] string Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Status, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Priority, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Assignee, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DueDate);

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x0600080F RID: 2063
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000810 RID: 2064
		[DispId(4)]
		bool ItemCountExceeded { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000811 RID: 2065
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
