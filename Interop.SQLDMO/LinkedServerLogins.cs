using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001B1 RID: 433
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("10023403-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface LinkedServerLogins : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x060021BE RID: 8638
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x060021BF RID: 8639
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x060021C0 RID: 8640
		// (set) Token: 0x060021C1 RID: 8641
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x060021C2 RID: 8642
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060021C3 RID: 8643
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LinkedServerLogin Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060021C4 RID: 8644
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x060021C5 RID: 8645
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060021C6 RID: 8646
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] LinkedServerLogin Object);

		// Token: 0x060021C7 RID: 8647
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060021C8 RID: 8648
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
