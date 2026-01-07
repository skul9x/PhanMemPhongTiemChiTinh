using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000EB RID: 235
	[Guid("000C037C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceFiles : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600081B RID: 2075
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600081C RID: 2076
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600081D RID: 2077
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700044E RID: 1102
		[DispId(0)]
		SharedWorkspaceFile this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600081F RID: 2079
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000820 RID: 2080
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SharedWorkspaceFile Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ParentFolder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OverwriteIfFileAlreadyExists, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object KeepInSync);

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000821 RID: 2081
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000822 RID: 2082
		[DispId(4)]
		bool ItemCountExceeded { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
