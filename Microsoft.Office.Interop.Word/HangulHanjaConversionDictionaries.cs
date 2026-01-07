using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000162 RID: 354
	[TypeLibType(4288)]
	[Guid("000209E0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HangulHanjaConversionDictionaries : IEnumerable
	{
		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x060011A7 RID: 4519
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x060011A8 RID: 4520
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060011A9 RID: 4521
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060011AA RID: 4522
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x060011AB RID: 4523
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060011AC RID: 4524
		[DispId(2)]
		int Maximum { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060011AD RID: 4525
		// (set) Token: 0x060011AE RID: 4526
		[DispId(3)]
		Dictionary ActiveCustomDictionary { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x060011AF RID: 4527
		[DispId(4)]
		Dictionary BuiltinDictionary { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009AB RID: 2475
		[DispId(0)]
		Dictionary this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060011B1 RID: 4529
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Dictionary Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x060011B2 RID: 4530
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();
	}
}
