using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000F6 RID: 246
	[Guid("00020941-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Endnotes : IEnumerable
	{
		// Token: 0x0600076D RID: 1901
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x0600076E RID: 1902
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x0600076F RID: 1903
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000770 RID: 1904
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000771 RID: 1905
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000772 RID: 1906
		// (set) Token: 0x06000773 RID: 1907
		[DispId(100)]
		WdEndnoteLocation Location { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000774 RID: 1908
		// (set) Token: 0x06000775 RID: 1909
		[DispId(101)]
		WdNoteNumberStyle NumberStyle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000776 RID: 1910
		// (set) Token: 0x06000777 RID: 1911
		[DispId(102)]
		int StartingNumber { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000778 RID: 1912
		// (set) Token: 0x06000779 RID: 1913
		[DispId(103)]
		WdNumberingRule NumberingRule { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x0600077A RID: 1914
		[DispId(104)]
		Range Separator { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x0600077B RID: 1915
		[DispId(105)]
		Range ContinuationSeparator { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x0600077C RID: 1916
		[DispId(106)]
		Range ContinuationNotice { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600077D RID: 1917
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Endnote Item([In] int Index);

		// Token: 0x0600077E RID: 1918
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Endnote Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Reference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Text);

		// Token: 0x0600077F RID: 1919
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert();

		// Token: 0x06000780 RID: 1920
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SwapWithFootnotes();

		// Token: 0x06000781 RID: 1921
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetSeparator();

		// Token: 0x06000782 RID: 1922
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetContinuationSeparator();

		// Token: 0x06000783 RID: 1923
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetContinuationNotice();
	}
}
