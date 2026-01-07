using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200017F RID: 383
	[Guid("10030303-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface TransSubscriptions : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06001B11 RID: 6929
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06001B12 RID: 6930
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06001B13 RID: 6931
		// (set) Token: 0x06001B14 RID: 6932
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06001B15 RID: 6933
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001B16 RID: 6934
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_TransSubscription Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001B17 RID: 6935
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06001B18 RID: 6936
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001B19 RID: 6937
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] _TransSubscription Object);

		// Token: 0x06001B1A RID: 6938
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001B1B RID: 6939
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);

		// Token: 0x06001B1C RID: 6940
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);
	}
}
