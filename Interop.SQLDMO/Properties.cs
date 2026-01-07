using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000076 RID: 118
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[Guid("10020001-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface Properties : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000034 RID: 52
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000035 RID: 53
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000036 RID: 54
		// (set) Token: 0x06000037 RID: 55
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000038 RID: 56
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000039 RID: 57
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Property Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600003A RID: 58
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600003B RID: 59
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
