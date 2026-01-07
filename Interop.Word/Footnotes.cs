using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000F5 RID: 245
	[TypeLibType(4288)]
	[Guid("00020942-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public interface Footnotes : IEnumerable
	{
		// Token: 0x06000756 RID: 1878
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000757 RID: 1879
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000758 RID: 1880
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000759 RID: 1881
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x0600075A RID: 1882
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x0600075B RID: 1883
		// (set) Token: 0x0600075C RID: 1884
		[DispId(100)]
		WdFootnoteLocation Location { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x0600075D RID: 1885
		// (set) Token: 0x0600075E RID: 1886
		[DispId(101)]
		WdNoteNumberStyle NumberStyle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x0600075F RID: 1887
		// (set) Token: 0x06000760 RID: 1888
		[DispId(102)]
		int StartingNumber { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000761 RID: 1889
		// (set) Token: 0x06000762 RID: 1890
		[DispId(103)]
		WdNumberingRule NumberingRule { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000763 RID: 1891
		[DispId(104)]
		Range Separator { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000764 RID: 1892
		[DispId(105)]
		Range ContinuationSeparator { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000765 RID: 1893
		[DispId(106)]
		Range ContinuationNotice { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000766 RID: 1894
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Footnote Item([In] int Index);

		// Token: 0x06000767 RID: 1895
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Footnote Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Reference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Text);

		// Token: 0x06000768 RID: 1896
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert();

		// Token: 0x06000769 RID: 1897
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SwapWithEndnotes();

		// Token: 0x0600076A RID: 1898
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetSeparator();

		// Token: 0x0600076B RID: 1899
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetContinuationSeparator();

		// Token: 0x0600076C RID: 1900
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetContinuationNotice();
	}
}
