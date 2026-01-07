using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200002E RID: 46
	[TypeLibType(4176)]
	[Guid("2D91EEA1-9932-11D2-BE86-00A0C9A83DA1")]
	[ComImport]
	public interface IFileSearchBand
	{
		// Token: 0x060001EF RID: 495
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFocus();

		// Token: 0x060001F0 RID: 496
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSearchParameters([MarshalAs(UnmanagedType.BStr)] [In] ref string pbstrSearchID, [In] bool bNavToResults, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object pvarScope, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object pvarQueryFile);

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001F1 RID: 497
		[DispId(3)]
		string SearchID { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001F2 RID: 498
		[DispId(4)]
		object Scope { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001F3 RID: 499
		[DispId(5)]
		object QueryFile { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
