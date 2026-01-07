using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000271 RID: 625
	[TypeLibType(4288)]
	[Guid("656BBED7-E82D-4B0A-8F97-EC742BA11FFA")]
	[ComImport]
	public interface XMLNamespaces : IEnumerable
	{
		// Token: 0x06001E64 RID: 7780
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06001E65 RID: 7781
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06001E66 RID: 7782
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06001E67 RID: 7783
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06001E68 RID: 7784
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F70 RID: 3952
		[DispId(0)]
		XMLNamespace this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001E6A RID: 7786
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLNamespace Add([MarshalAs(UnmanagedType.BStr)] [In] string Path, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NamespaceURI, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Alias, [In] bool InstallForAllUsers = false);

		// Token: 0x06001E6B RID: 7787
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InstallManifest([MarshalAs(UnmanagedType.BStr)] [In] string Path, [In] bool InstallForAllUsers = false);
	}
}
