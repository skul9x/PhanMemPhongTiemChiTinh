using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000235 RID: 565
	[Guid("000209EE-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface SmartTags : IEnumerable
	{
		// Token: 0x06001CC7 RID: 7367
		[TypeLibFunc(1088)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06001CC8 RID: 7368
		[DispId(2)]
		int Count { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06001CC9 RID: 7369
		[DispId(1000)]
		Application Application { [DispId(1000)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06001CCA RID: 7370
		[DispId(1001)]
		int Creator { [TypeLibFunc(64)] [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06001CCB RID: 7371
		[DispId(1002)]
		object Parent { [TypeLibFunc(64)] [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E6D RID: 3693
		[DispId(0)]
		SmartTag this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[TypeLibFunc(64)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001CCD RID: 7373
		[DispId(5)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SmartTag Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Properties);

		// Token: 0x06001CCE RID: 7374
		[TypeLibFunc(64)]
		[DispId(1003)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SmartTags SmartTagsByType([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
