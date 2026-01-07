using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200010D RID: 269
	[TypeLibType(4112)]
	[Guid("00020853-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IStyles : IEnumerable
	{
		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000777 RID: 1911
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000778 RID: 1912
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000779 RID: 1913
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600077A RID: 1914
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Style Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BasedOn);

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x0600077B RID: 1915
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600077C RID: 1916
		[DispId(170)]
		Style Item { [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600077D RID: 1917
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Merge([MarshalAs(UnmanagedType.Struct)] [In] object Workbook);

		// Token: 0x0600077E RID: 1918
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000321 RID: 801
		[DispId(0)]
		[IndexerName("_Default")]
		Style this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[LCIDConversion(1)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
