using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200002F RID: 47
	[ClassInterface(0)]
	[Guid("C4EE31F3-4768-11D2-BE5C-00A0C9A83DA1")]
	[TypeLibType(18)]
	[ComImport]
	public class FileSearchBandClass : IFileSearchBand, FileSearchBand
	{
		// Token: 0x060001F4 RID: 500
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern FileSearchBandClass();

		// Token: 0x060001F5 RID: 501
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetFocus();

		// Token: 0x060001F6 RID: 502
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetSearchParameters([MarshalAs(UnmanagedType.BStr)] [In] ref string pbstrSearchID, [In] bool bNavToResults, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object pvarScope, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object pvarQueryFile);

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001F7 RID: 503
		[DispId(3)]
		public virtual extern string SearchID { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001F8 RID: 504
		[DispId(4)]
		public virtual extern object Scope { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001F9 RID: 505
		[DispId(5)]
		public virtual extern object QueryFile { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
