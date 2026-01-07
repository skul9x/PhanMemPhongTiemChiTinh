using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000CD RID: 205
	[TypeLibType(4304)]
	[DefaultMember("Item")]
	[Guid("10020C03-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface Groups : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000B4C RID: 2892
		[DispId(1)]
		Application Application { [TypeLibFunc(64)] [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000B4D RID: 2893
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000B4E RID: 2894
		// (set) Token: 0x06000B4F RID: 2895
		[DispId(3)]
		int UserData { [DispId(3)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000B50 RID: 2896
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B51 RID: 2897
		[DispId(0)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Group Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000B52 RID: 2898
		[DispId(-4)]
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000B53 RID: 2899
		[DispId(5)]
		int Count { [DispId(5)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B54 RID: 2900
		[TypeLibFunc(64)]
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Group ItemByID([In] int ID);

		// Token: 0x06000B55 RID: 2901
		[TypeLibFunc(64)]
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] Group Object);

		// Token: 0x06000B56 RID: 2902
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000B57 RID: 2903
		[DispId(102)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
