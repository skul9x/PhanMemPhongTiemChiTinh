using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001A2 RID: 418
	[Guid("10031103-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface MergePullSubscriptions : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06002022 RID: 8226
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06002023 RID: 8227
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06002024 RID: 8228
		// (set) Token: 0x06002025 RID: 8229
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06002026 RID: 8230
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002027 RID: 8231
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_MergePullSubscription Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06002028 RID: 8232
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x06002029 RID: 8233
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600202A RID: 8234
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] _MergePullSubscription Object);

		// Token: 0x0600202B RID: 8235
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600202C RID: 8236
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);

		// Token: 0x0600202D RID: 8237
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);
	}
}
