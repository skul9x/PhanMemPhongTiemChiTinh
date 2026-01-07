using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000261 RID: 609
	[TypeLibType(4304)]
	[Guid("DB8E3072-E106-4453-8E7C-53056F1D30DC")]
	[ComImport]
	public interface SmartTagTypes : IEnumerable
	{
		// Token: 0x06001DC3 RID: 7619
		[DispId(-4)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06001DC4 RID: 7620
		[DispId(2)]
		int Count { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06001DC5 RID: 7621
		[DispId(1000)]
		Application Application { [DispId(1000)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06001DC6 RID: 7622
		[DispId(1001)]
		int Creator { [TypeLibFunc(64)] [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06001DC7 RID: 7623
		[DispId(1002)]
		object Parent { [DispId(1002)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EF3 RID: 3827
		[DispId(0)]
		SmartTagType this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[TypeLibFunc(64)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001DC9 RID: 7625
		[DispId(1003)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReloadAll();
	}
}
