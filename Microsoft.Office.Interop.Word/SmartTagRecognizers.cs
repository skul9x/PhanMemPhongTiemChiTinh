using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200025F RID: 607
	[TypeLibType(4304)]
	[Guid("F2B60A10-DED5-46FB-A914-3C6F4EBB6451")]
	[ComImport]
	public interface SmartTagRecognizers : IEnumerable
	{
		// Token: 0x06001DB5 RID: 7605
		[TypeLibFunc(1088)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06001DB6 RID: 7606
		[DispId(2)]
		int Count { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06001DB7 RID: 7607
		[DispId(1000)]
		Application Application { [DispId(1000)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06001DB8 RID: 7608
		[DispId(1001)]
		int Creator { [DispId(1001)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06001DB9 RID: 7609
		[DispId(1002)]
		object Parent { [TypeLibFunc(64)] [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EE7 RID: 3815
		[DispId(0)]
		SmartTagRecognizer this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[TypeLibFunc(64)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001DBB RID: 7611
		[TypeLibFunc(64)]
		[DispId(1003)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReloadRecognizers();
	}
}
