using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001BC RID: 444
	[Guid("10021806-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[DefaultMember("RegisteredServers")]
	[ComImport]
	public interface _ServerGroup : _IVSQLDMOStdObject
	{
		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x060022D1 RID: 8913
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x060022D2 RID: 8914
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x060022D3 RID: 8915
		// (set) Token: 0x060022D4 RID: 8916
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x060022D5 RID: 8917
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x060022D6 RID: 8918
		[DispId(0)]
		[IndexerName("RegisteredServers")]
		RegisteredServers RegisteredServers { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x060022D7 RID: 8919
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x060022D8 RID: 8920
		// (set) Token: 0x060022D9 RID: 8921
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x060022DA RID: 8922
		[DispId(16)]
		ServerGroups ServerGroups { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060022DB RID: 8923
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();
	}
}
