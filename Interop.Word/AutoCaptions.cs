using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000130 RID: 304
	[Guid("0002097A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface AutoCaptions : IEnumerable
	{
		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06000BC4 RID: 3012
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06000BC5 RID: 3013
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06000BC6 RID: 3014
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000BC7 RID: 3015
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06000BC8 RID: 3016
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000BC9 RID: 3017
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AutoCaption Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000BCA RID: 3018
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAutoInsert();
	}
}
