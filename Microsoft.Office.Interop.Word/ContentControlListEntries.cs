using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002A8 RID: 680
	[TypeLibType(4288)]
	[Guid("54F46DC4-F6A6-48CC-BD66-46C1DDEADD22")]
	[ComImport]
	public interface ContentControlListEntries : IEnumerable
	{
		// Token: 0x06002088 RID: 8328
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06002089 RID: 8329
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x0600208A RID: 8330
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x0600208B RID: 8331
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x0600208C RID: 8332
		[DispId(103)]
		int Count { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600208D RID: 8333
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x170010B8 RID: 4280
		[DispId(0)]
		ContentControlListEntry this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600208F RID: 8335
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ContentControlListEntry Add([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string Value = "", [In] int Index = 0);
	}
}
