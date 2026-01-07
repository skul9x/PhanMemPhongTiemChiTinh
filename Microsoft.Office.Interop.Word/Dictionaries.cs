using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000161 RID: 353
	[Guid("000209AC-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Dictionaries : IEnumerable
	{
		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x0600119C RID: 4508
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x0600119D RID: 4509
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x0600119E RID: 4510
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600119F RID: 4511
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x060011A0 RID: 4512
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x060011A1 RID: 4513
		[DispId(2)]
		int Maximum { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x060011A2 RID: 4514
		// (set) Token: 0x060011A3 RID: 4515
		[DispId(3)]
		Dictionary ActiveCustomDictionary { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170009A3 RID: 2467
		[DispId(0)]
		Dictionary this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060011A5 RID: 4517
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Dictionary Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x060011A6 RID: 4518
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();
	}
}
