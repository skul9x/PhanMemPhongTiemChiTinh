using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200011E RID: 286
	[Guid("00020917-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailingLabel
	{
		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06000BBE RID: 3006
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06000BBF RID: 3007
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06000BC0 RID: 3008
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06000BC1 RID: 3009
		// (set) Token: 0x06000BC2 RID: 3010
		[DispId(2)]
		bool DefaultPrintBarCode { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06000BC3 RID: 3011
		// (set) Token: 0x06000BC4 RID: 3012
		[DispId(4)]
		WdPaperTray DefaultLaserTray { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06000BC5 RID: 3013
		[DispId(8)]
		CustomLabels CustomLabels { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06000BC6 RID: 3014
		// (set) Token: 0x06000BC7 RID: 3015
		[DispId(9)]
		string DefaultLabelName { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000BC8 RID: 3016
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document CreateNewDocument2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray);

		// Token: 0x06000BC9 RID: 3017
		[DispId(102)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SingleLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Row, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Column);

		// Token: 0x06000BCA RID: 3018
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LabelOptions();

		// Token: 0x06000BCB RID: 3019
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document CreateNewDocument([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintEPostageLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Vertical);

		// Token: 0x06000BCC RID: 3020
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SingleLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Row, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Column, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintEPostageLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Vertical);

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06000BCD RID: 3021
		// (set) Token: 0x06000BCE RID: 3022
		[DispId(10)]
		bool Vertical { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BCF RID: 3023
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document CreateNewDocumentByID([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LabelID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintEPostageLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Vertical);

		// Token: 0x06000BD0 RID: 3024
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutByID([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LabelID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LaserTray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SingleLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Row, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Column, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintEPostageLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Vertical);
	}
}
