using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E5 RID: 229
	[Guid("000C0382-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceMembers : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060007ED RID: 2029
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060007EE RID: 2030
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007EF RID: 2031
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700042D RID: 1069
		[DispId(0)]
		SharedWorkspaceMember this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060007F1 RID: 2033
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007F2 RID: 2034
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SharedWorkspaceMember Add([MarshalAs(UnmanagedType.BStr)] [In] string Email, [MarshalAs(UnmanagedType.BStr)] [In] string DomainName, [MarshalAs(UnmanagedType.BStr)] [In] string DisplayName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Role);

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060007F3 RID: 2035
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x060007F4 RID: 2036
		[DispId(4)]
		bool ItemCountExceeded { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
