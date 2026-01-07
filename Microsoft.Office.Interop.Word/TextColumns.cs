using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000129 RID: 297
	[Guid("00020973-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextColumns : IEnumerable
	{
		// Token: 0x06000CA9 RID: 3241
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06000CAA RID: 3242
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06000CAB RID: 3243
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06000CAC RID: 3244
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06000CAD RID: 3245
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06000CAE RID: 3246
		// (set) Token: 0x06000CAF RID: 3247
		[DispId(100)]
		int EvenlySpaced { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06000CB0 RID: 3248
		// (set) Token: 0x06000CB1 RID: 3249
		[DispId(101)]
		int LineBetween { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06000CB2 RID: 3250
		// (set) Token: 0x06000CB3 RID: 3251
		[DispId(102)]
		float Width { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06000CB4 RID: 3252
		// (set) Token: 0x06000CB5 RID: 3253
		[DispId(103)]
		float Spacing { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006DB RID: 1755
		[DispId(0)]
		TextColumn this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000CB7 RID: 3255
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextColumn Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Spacing, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EvenlySpaced);

		// Token: 0x06000CB8 RID: 3256
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCount([In] int NumColumns);

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06000CB9 RID: 3257
		// (set) Token: 0x06000CBA RID: 3258
		[DispId(104)]
		WdFlowDirection FlowDirection { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
