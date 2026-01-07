using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001F4 RID: 500
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("10022E13-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface LogFiles2 : LogFiles
	{
		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x06002BCE RID: 11214
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x06002BCF RID: 11215
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x06002BD0 RID: 11216
		// (set) Token: 0x06002BD1 RID: 11217
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x06002BD2 RID: 11218
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002BD3 RID: 11219
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_LogFile Item([MarshalAs(UnmanagedType.Struct)] [In] object ItemIndex);

		// Token: 0x06002BD4 RID: 11220
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x06002BD5 RID: 11221
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002BD6 RID: 11222
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_LogFile ItemByID([In] int ID);

		// Token: 0x06002BD7 RID: 11223
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] _LogFile Object);

		// Token: 0x06002BD8 RID: 11224
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);

		// Token: 0x06002BD9 RID: 11225
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);
	}
}
