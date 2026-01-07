using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000116 RID: 278
	[TypeLibType(4288)]
	[Guid("0002091F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MailMergeFields : IEnumerable
	{
		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06000B30 RID: 2864
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06000B31 RID: 2865
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06000B32 RID: 2866
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000B33 RID: 2867
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06000B34 RID: 2868
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000605 RID: 1541
		[DispId(0)]
		MailMergeField this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000B36 RID: 2870
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000B37 RID: 2871
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddAsk([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Prompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultAskText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AskOnce);

		// Token: 0x06000B38 RID: 2872
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddFillIn([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Prompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFillInText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AskOnce);

		// Token: 0x06000B39 RID: 2873
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddIf([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string MergeField, [In] WdMailMergeComparison Comparison, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TrueAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TrueText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FalseAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FalseText);

		// Token: 0x06000B3A RID: 2874
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddMergeRec([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000B3B RID: 2875
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddMergeSeq([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000B3C RID: 2876
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddNext([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000B3D RID: 2877
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddNextIf([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string MergeField, [In] WdMailMergeComparison Comparison, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTo);

		// Token: 0x06000B3E RID: 2878
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddSet([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ValueText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ValueAutoText);

		// Token: 0x06000B3F RID: 2879
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddSkipIf([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string MergeField, [In] WdMailMergeComparison Comparison, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTo);
	}
}
