using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200011E RID: 286
	[Guid("10040603-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface Alerts : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06001216 RID: 4630
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06001217 RID: 4631
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06001218 RID: 4632
		// (set) Token: 0x06001219 RID: 4633
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x0600121A RID: 4634
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600121B RID: 4635
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Alert Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600121C RID: 4636
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x0600121D RID: 4637
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600121E RID: 4638
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Alert ItemByID([In] int ID);

		// Token: 0x0600121F RID: 4639
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] Alert Object);

		// Token: 0x06001220 RID: 4640
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001221 RID: 4641
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);

		// Token: 0x06001222 RID: 4642
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);
	}
}
