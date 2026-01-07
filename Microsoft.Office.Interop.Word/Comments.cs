using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F7 RID: 247
	[TypeLibType(4288)]
	[Guid("00020940-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Comments : IEnumerable
	{
		// Token: 0x06000901 RID: 2305
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000902 RID: 2306
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000903 RID: 2307
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000904 RID: 2308
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000905 RID: 2309
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000906 RID: 2310
		// (set) Token: 0x06000907 RID: 2311
		[DispId(1003)]
		string ShowBy { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004BD RID: 1213
		[DispId(0)]
		Comment this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000909 RID: 2313
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Text);
	}
}
