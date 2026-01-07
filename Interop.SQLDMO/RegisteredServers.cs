using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001BD RID: 445
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("10021903-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface RegisteredServers : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x060022DC RID: 8924
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x060022DD RID: 8925
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x060022DE RID: 8926
		// (set) Token: 0x060022DF RID: 8927
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x060022E0 RID: 8928
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060022E1 RID: 8929
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RegisteredServer Item([MarshalAs(UnmanagedType.Struct)] [In] object ItemIndex);

		// Token: 0x060022E2 RID: 8930
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x060022E3 RID: 8931
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060022E4 RID: 8932
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] RegisteredServer Object);

		// Token: 0x060022E5 RID: 8933
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060022E6 RID: 8934
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
