using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000116 RID: 278
	[Guid("10021B03-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface ConfigValues : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001149 RID: 4425
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x0600114A RID: 4426
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x0600114B RID: 4427
		// (set) Token: 0x0600114C RID: 4428
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x0600114D RID: 4429
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600114E RID: 4430
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ConfigValue Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600114F RID: 4431
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06001150 RID: 4432
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001151 RID: 4433
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ConfigValue ItemByID([In] int ID);

		// Token: 0x06001152 RID: 4434
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();
	}
}
