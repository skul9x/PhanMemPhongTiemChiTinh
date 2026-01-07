using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200013E RID: 318
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("10041509-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface OperatorCategories : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x060014C7 RID: 5319
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060014C8 RID: 5320
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060014C9 RID: 5321
		// (set) Token: 0x060014CA RID: 5322
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x060014CB RID: 5323
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060014CC RID: 5324
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Category Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060014CD RID: 5325
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x060014CE RID: 5326
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060014CF RID: 5327
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Category ItemByID([In] int ID);

		// Token: 0x060014D0 RID: 5328
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] Category Object);

		// Token: 0x060014D1 RID: 5329
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060014D2 RID: 5330
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
