using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000237 RID: 567
	[Guid("07B7CC7E-E66C-11D3-9454-00105AA31A08")]
	[TypeLibType(4288)]
	[ComImport]
	public interface StyleSheets : IEnumerable
	{
		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06001CDC RID: 7388
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06001CDD RID: 7389
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06001CDE RID: 7390
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001CDF RID: 7391
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06001CE0 RID: 7392
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E7B RID: 3707
		[DispId(0)]
		StyleSheet this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001CE2 RID: 7394
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		StyleSheet Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [In] WdStyleSheetLinkType LinkType, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [In] WdStyleSheetPrecedence Precedence);
	}
}
