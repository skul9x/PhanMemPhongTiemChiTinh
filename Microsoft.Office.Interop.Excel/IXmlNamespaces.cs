using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001E2 RID: 482
	[Guid("00024477-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IXmlNamespaces : IEnumerable
	{
		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x060020F6 RID: 8438
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x060020F7 RID: 8439
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x060020F8 RID: 8440
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700106F RID: 4207
		[DispId(0)]
		[IndexerName("_Default")]
		XmlNamespace this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x060020FA RID: 8442
		[DispId(170)]
		XmlNamespace Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x060020FB RID: 8443
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x060020FC RID: 8444
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060020FD RID: 8445
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060020FE RID: 8446
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InstallManifest([MarshalAs(UnmanagedType.BStr)] [In] string Path, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object InstallForAllUsers);
	}
}
