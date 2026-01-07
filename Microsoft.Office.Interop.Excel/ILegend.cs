using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001A1 RID: 417
	[Guid("000208CD-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ILegend
	{
		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06001CC2 RID: 7362
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06001CC3 RID: 7363
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06001CC4 RID: 7364
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06001CC5 RID: 7365
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001CC6 RID: 7366
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06001CC7 RID: 7367
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001CC8 RID: 7368
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06001CC9 RID: 7369
		[DispId(146)]
		Font Font { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001CCA RID: 7370
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object LegendEntries([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06001CCB RID: 7371
		// (set) Token: 0x06001CCC RID: 7372
		[DispId(133)]
		XlLegendPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06001CCD RID: 7373
		// (set) Token: 0x06001CCE RID: 7374
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001CCF RID: 7375
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06001CD0 RID: 7376
		// (set) Token: 0x06001CD1 RID: 7377
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06001CD2 RID: 7378
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06001CD3 RID: 7379
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06001CD4 RID: 7380
		// (set) Token: 0x06001CD5 RID: 7381
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06001CD6 RID: 7382
		// (set) Token: 0x06001CD7 RID: 7383
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06001CD8 RID: 7384
		// (set) Token: 0x06001CD9 RID: 7385
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06001CDA RID: 7386
		// (set) Token: 0x06001CDB RID: 7387
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06001CDC RID: 7388
		// (set) Token: 0x06001CDD RID: 7389
		[DispId(2648)]
		bool IncludeInLayout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06001CDE RID: 7390
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
