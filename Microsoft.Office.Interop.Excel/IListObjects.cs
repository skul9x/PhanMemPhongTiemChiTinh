using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001DB RID: 475
	[Guid("00024470-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IListObjects : IEnumerable
	{
		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x0600208E RID: 8334
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x0600208F RID: 8335
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x06002090 RID: 8336
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002091 RID: 8337
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListObject Add([In] XlListObjectSourceType SourceType = XlListObjectSourceType.xlSrcRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkSource, [In] XlYesNoGuess XlListObjectHasHeaders = XlYesNoGuess.xlGuess, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x17001026 RID: 4134
		[DispId(0)]
		[IndexerName("_Default")]
		ListObject this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002093 RID: 8339
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x06002094 RID: 8340
		[DispId(170)]
		ListObject Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x06002095 RID: 8341
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002096 RID: 8342
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListObject AddEx([In] XlListObjectSourceType SourceType = XlListObjectSourceType.xlSrcRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkSource, [In] XlYesNoGuess XlListObjectHasHeaders = XlYesNoGuess.xlGuess, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableStyleName);
	}
}
