using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000165 RID: 357
	[Guid("10034103-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DistributionSubscriptions : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x060017E6 RID: 6118
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x060017E7 RID: 6119
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x060017E8 RID: 6120
		// (set) Token: 0x060017E9 RID: 6121
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x060017EA RID: 6122
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060017EB RID: 6123
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_DistributionSubscription Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060017EC RID: 6124
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x060017ED RID: 6125
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060017EE RID: 6126
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] _DistributionSubscription Object);

		// Token: 0x060017EF RID: 6127
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060017F0 RID: 6128
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
