using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000C3 RID: 195
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("10020803-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface UserDefinedDatatypes : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000A2E RID: 2606
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000A2F RID: 2607
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000A30 RID: 2608
		// (set) Token: 0x06000A31 RID: 2609
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000A32 RID: 2610
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A33 RID: 2611
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_UserDefinedDatatype Item([MarshalAs(UnmanagedType.Struct)] [In] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x06000A34 RID: 2612
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000A35 RID: 2613
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A36 RID: 2614
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_UserDefinedDatatype ItemByID([In] int ID);

		// Token: 0x06000A37 RID: 2615
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] _UserDefinedDatatype Object);

		// Token: 0x06000A38 RID: 2616
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x06000A39 RID: 2617
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
