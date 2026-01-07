using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000078 RID: 120
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("10020203-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface SQLServers : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000048 RID: 72
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000049 RID: 73
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600004A RID: 74
		// (set) Token: 0x0600004B RID: 75
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600004C RID: 76
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600004D RID: 77
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_SQLServer Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600004E RID: 78
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600004F RID: 79
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000050 RID: 80
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_SQLServer ItemByID([In] int ID);
	}
}
