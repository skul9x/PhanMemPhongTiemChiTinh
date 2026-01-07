using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000BE RID: 190
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[Guid("10020A03-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface Rules : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060009C7 RID: 2503
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060009C8 RID: 2504
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060009C9 RID: 2505
		// (set) Token: 0x060009CA RID: 2506
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060009CB RID: 2507
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060009CC RID: 2508
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_Rule Item([MarshalAs(UnmanagedType.Struct)] [In] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x060009CD RID: 2509
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060009CE RID: 2510
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060009CF RID: 2511
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_Rule ItemByID([In] int ID);

		// Token: 0x060009D0 RID: 2512
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] _Rule Object);

		// Token: 0x060009D1 RID: 2513
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x060009D2 RID: 2514
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
