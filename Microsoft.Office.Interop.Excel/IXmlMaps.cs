using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001E7 RID: 487
	[Guid("0002447C-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IXmlMaps : IEnumerable
	{
		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06002131 RID: 8497
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06002132 RID: 8498
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x06002133 RID: 8499
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002134 RID: 8500
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XmlMap Add([MarshalAs(UnmanagedType.BStr)] [In] string Schema, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RootElementName);

		// Token: 0x17001098 RID: 4248
		[DispId(0)]
		[IndexerName("_Default")]
		XmlMap this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x06002136 RID: 8502
		[DispId(170)]
		XmlMap Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x06002137 RID: 8503
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002138 RID: 8504
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
