using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002A5 RID: 677
	[Guid("804CD967-F83B-432D-9446-C61A45CFEFF0")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ContentControls : IEnumerable
	{
		// Token: 0x06002047 RID: 8263
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06002048 RID: 8264
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06002049 RID: 8265
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x0600204A RID: 8266
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x0600204B RID: 8267
		[DispId(103)]
		int Count { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001092 RID: 4242
		[DispId(0)]
		ContentControl this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600204D RID: 8269
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ContentControl Add([In] WdContentControlType Type = WdContentControlType.wdContentControlRichText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);
	}
}
