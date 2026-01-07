using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000134 RID: 308
	[TypeLibType(4288)]
	[Guid("0002097E-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComImport]
	public interface AddIn
	{
		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06000BF9 RID: 3065
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06000BFA RID: 3066
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06000BFB RID: 3067
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06000BFC RID: 3068
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06000BFD RID: 3069
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06000BFE RID: 3070
		[DispId(3)]
		string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06000BFF RID: 3071
		// (set) Token: 0x06000C00 RID: 3072
		[DispId(4)]
		bool Installed { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06000C01 RID: 3073
		[DispId(5)]
		bool Compiled { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06000C02 RID: 3074
		[DispId(6)]
		bool Autoload { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C03 RID: 3075
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
