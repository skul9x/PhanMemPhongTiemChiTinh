using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002F1 RID: 753
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024470-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListObjects
	{
		// Token: 0x17001F48 RID: 8008
		// (get) Token: 0x06003E1F RID: 15903
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F49 RID: 8009
		// (get) Token: 0x06003E20 RID: 15904
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F4A RID: 8010
		// (get) Token: 0x06003E21 RID: 15905
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003E22 RID: 15906
		[TypeLibFunc(1088)]
		[DispId(2085)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListObject Add([In] XlListObjectSourceType SourceType = XlListObjectSourceType.xlSrcRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkSource, [In] XlYesNoGuess XlListObjectHasHeaders = XlYesNoGuess.xlGuess, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x17001F4B RID: 8011
		[DispId(0)]
		[IndexerName("_Default")]
		ListObject this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003E24 RID: 15908
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001F4C RID: 8012
		// (get) Token: 0x06003E25 RID: 15909
		[DispId(170)]
		ListObject Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F4D RID: 8013
		// (get) Token: 0x06003E26 RID: 15910
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003E27 RID: 15911
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListObject AddEx([In] XlListObjectSourceType SourceType = XlListObjectSourceType.xlSrcRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkSource, [In] XlYesNoGuess XlListObjectHasHeaders = XlYesNoGuess.xlGuess, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableStyleName);
	}
}
