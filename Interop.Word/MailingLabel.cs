using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200011E RID: 286
	[TypeLibType(4288)]
	[Guid("00020917-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MailingLabel
	{
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060009FE RID: 2558
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060009FF RID: 2559
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000A00 RID: 2560
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000A01 RID: 2561
		// (set) Token: 0x06000A02 RID: 2562
		[DispId(2)]
		bool DefaultPrintBarCode { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000A03 RID: 2563
		// (set) Token: 0x06000A04 RID: 2564
		[DispId(4)]
		WdPaperTray DefaultLaserTray { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000A05 RID: 2565
		[DispId(8)]
		CustomLabels CustomLabels { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000A06 RID: 2566
		// (set) Token: 0x06000A07 RID: 2567
		[DispId(9)]
		string DefaultLabelName { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000A08 RID: 2568
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document CreateNewDocument([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray);

		// Token: 0x06000A09 RID: 2569
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SingleLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Row, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Column);
	}
}
