using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000ED RID: 237
	[Guid("000C037E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceFolders : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000828 RID: 2088
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000829 RID: 2089
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600082A RID: 2090
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000458 RID: 1112
		[DispId(0)]
		SharedWorkspaceFolder this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600082C RID: 2092
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600082D RID: 2093
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SharedWorkspaceFolder Add([MarshalAs(UnmanagedType.BStr)] [In] string FolderName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ParentFolder);

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600082E RID: 2094
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x0600082F RID: 2095
		[DispId(4)]
		bool ItemCountExceeded { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
