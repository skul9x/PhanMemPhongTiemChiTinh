using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001F0 RID: 496
	[Guid("00024485-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IWorkbookConnection
	{
		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x06002183 RID: 8579
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06002184 RID: 8580
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x06002185 RID: 8581
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06002186 RID: 8582
		// (set) Token: 0x06002187 RID: 8583
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06002188 RID: 8584
		// (set) Token: 0x06002189 RID: 8585
		[DispId(218)]
		string Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x0600218A RID: 8586
		// (set) Token: 0x0600218B RID: 8587
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x0600218C RID: 8588
		[DispId(108)]
		XlConnectionType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x0600218D RID: 8589
		[DispId(2697)]
		OLEDBConnection OLEDBConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x0600218E RID: 8590
		[DispId(2698)]
		ODBCConnection ODBCConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x0600218F RID: 8591
		[DispId(2699)]
		Ranges Ranges { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002190 RID: 8592
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06002191 RID: 8593
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();
	}
}
