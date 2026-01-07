using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000134 RID: 308
	[TypeLibType(4288)]
	[Guid("0002097E-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComImport]
	public interface AddIn
	{
		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06000DED RID: 3565
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06000DEE RID: 3566
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06000DEF RID: 3567
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06000DF0 RID: 3568
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06000DF1 RID: 3569
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06000DF2 RID: 3570
		[DispId(3)]
		string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06000DF3 RID: 3571
		// (set) Token: 0x06000DF4 RID: 3572
		[DispId(4)]
		bool Installed { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06000DF5 RID: 3573
		[DispId(5)]
		bool Compiled { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06000DF6 RID: 3574
		[DispId(6)]
		bool Autoload { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000DF7 RID: 3575
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
