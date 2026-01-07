using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000105 RID: 261
	[TypeLibType(4288)]
	[Guid("00020930-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Fields : IEnumerable
	{
		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060009EB RID: 2539
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060009EC RID: 2540
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060009ED RID: 2541
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060009EE RID: 2542
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060009EF RID: 2543
		// (set) Token: 0x060009F0 RID: 2544
		[DispId(2)]
		int Locked { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009F1 RID: 2545
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700054E RID: 1358
		[DispId(0)]
		Field this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060009F3 RID: 2547
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleShowCodes();

		// Token: 0x060009F4 RID: 2548
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Update();

		// Token: 0x060009F5 RID: 2549
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlink();

		// Token: 0x060009F6 RID: 2550
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateSource();

		// Token: 0x060009F7 RID: 2551
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PreserveFormatting);
	}
}
