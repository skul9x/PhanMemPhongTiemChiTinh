using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000179 RID: 377
	[Guid("00024430-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IHyperlinks : IEnumerable
	{
		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06001923 RID: 6435
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06001924 RID: 6436
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06001925 RID: 6437
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001926 RID: 6438
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Add([MarshalAs(UnmanagedType.IDispatch)] [In] object Anchor, [MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScreenTip, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextToDisplay);

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06001927 RID: 6439
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06001928 RID: 6440
		[DispId(170)]
		Hyperlink Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA4 RID: 2980
		[DispId(0)]
		[IndexerName("_Default")]
		Hyperlink this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600192A RID: 6442
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600192B RID: 6443
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
