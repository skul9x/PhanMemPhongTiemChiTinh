using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000164 RID: 356
	[Guid("000208B1-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IWorksheets : IEnumerable
	{
		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060016FC RID: 5884
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060016FD RID: 5885
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x060016FE RID: 5886
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060016FF RID: 5887
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x06001700 RID: 5888
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06001701 RID: 5889
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001702 RID: 5890
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001703 RID: 5891
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FillAcrossSheets([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] XlFillWith Type = XlFillWith.xlFillWithAll);

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06001704 RID: 5892
		[DispId(170)]
		object Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001705 RID: 5893
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x06001706 RID: 5894
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001707 RID: 5895
		[LCIDConversion(7)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06001708 RID: 5896
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x06001709 RID: 5897
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x0600170A RID: 5898
		[DispId(1418)]
		HPageBreaks HPageBreaks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x0600170B RID: 5899
		[DispId(1419)]
		VPageBreaks VPageBreaks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x0600170C RID: 5900
		// (set) Token: 0x0600170D RID: 5901
		[DispId(558)]
		object Visible { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A7C RID: 2684
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x0600170F RID: 5903
		[LCIDConversion(8)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x06001710 RID: 5904
		[LCIDConversion(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas);
	}
}
