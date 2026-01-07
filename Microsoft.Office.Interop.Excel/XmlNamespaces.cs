using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002F8 RID: 760
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024477-0000-0000-C000-000000000046")]
	[ComImport]
	public interface XmlNamespaces
	{
		// Token: 0x17001F91 RID: 8081
		// (get) Token: 0x06003E87 RID: 16007
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F92 RID: 8082
		// (get) Token: 0x06003E88 RID: 16008
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F93 RID: 8083
		// (get) Token: 0x06003E89 RID: 16009
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001F94 RID: 8084
		[DispId(0)]
		[IndexerName("_Default")]
		XmlNamespace this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17001F95 RID: 8085
		// (get) Token: 0x06003E8B RID: 16011
		[DispId(170)]
		XmlNamespace Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F96 RID: 8086
		// (get) Token: 0x06003E8C RID: 16012
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F97 RID: 8087
		// (get) Token: 0x06003E8D RID: 16013
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003E8E RID: 16014
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06003E8F RID: 16015
		[DispId(2327)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void InstallManifest([MarshalAs(UnmanagedType.BStr)] [In] string Path, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object InstallForAllUsers);
	}
}
