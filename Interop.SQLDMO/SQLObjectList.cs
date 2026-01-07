using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200008F RID: 143
	[Guid("10022806-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface SQLObjectList : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000509 RID: 1289
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600050A RID: 1290
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600050B RID: 1291
		// (set) Token: 0x0600050C RID: 1292
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600050D RID: 1293
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600050E RID: 1294
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_IVSQLDMOStdObject Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600050F RID: 1295
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000510 RID: 1296
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000511 RID: 1297
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();
	}
}
