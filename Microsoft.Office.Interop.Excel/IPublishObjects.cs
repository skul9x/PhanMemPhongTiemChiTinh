using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001AF RID: 431
	[TypeLibType(4112)]
	[Guid("00024443-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPublishObjects : IEnumerable
	{
		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06001E45 RID: 7749
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06001E46 RID: 7750
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06001E47 RID: 7751
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E48 RID: 7752
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PublishObject Add([In] XlSourceType SourceType, [MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sheet, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HtmlType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DivID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title);

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06001E49 RID: 7753
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06001E4A RID: 7754
		[DispId(170)]
		PublishObject Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EA6 RID: 3750
		[DispId(0)]
		[IndexerName("_Default")]
		PublishObject this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001E4C RID: 7756
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001E4D RID: 7757
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001E4E RID: 7758
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Publish();
	}
}
