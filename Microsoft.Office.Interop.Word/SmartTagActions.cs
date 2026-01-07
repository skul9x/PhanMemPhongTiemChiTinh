using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200025D RID: 605
	[TypeLibType(4304)]
	[Guid("CDE12CD8-767B-4757-8A31-13029A086305")]
	[ComImport]
	public interface SmartTagActions : IEnumerable
	{
		// Token: 0x06001DA6 RID: 7590
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06001DA7 RID: 7591
		[DispId(2)]
		int Count { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06001DA8 RID: 7592
		[DispId(1000)]
		Application Application { [TypeLibFunc(64)] [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06001DA9 RID: 7593
		[DispId(1001)]
		int Creator { [DispId(1001)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06001DAA RID: 7594
		[DispId(1002)]
		object Parent { [TypeLibFunc(64)] [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EDB RID: 3803
		[DispId(0)]
		SmartTagAction this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[TypeLibFunc(64)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001DAC RID: 7596
		[TypeLibFunc(64)]
		[DispId(1003)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReloadActions();
	}
}
