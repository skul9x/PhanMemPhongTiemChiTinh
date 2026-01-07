using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000116 RID: 278
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("0002091F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MailMergeFields : IEnumerable
	{
		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000992 RID: 2450
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000993 RID: 2451
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000994 RID: 2452
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000995 RID: 2453
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000996 RID: 2454
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000997 RID: 2455
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField Item([In] int Index);

		// Token: 0x06000998 RID: 2456
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000999 RID: 2457
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddAsk([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Prompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultAskText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AskOnce);

		// Token: 0x0600099A RID: 2458
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddFillIn([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Prompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFillInText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AskOnce);

		// Token: 0x0600099B RID: 2459
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddIf([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string MergeField, [In] WdMailMergeComparison Comparison, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TrueAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TrueText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FalseAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FalseText);

		// Token: 0x0600099C RID: 2460
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddMergeRec([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x0600099D RID: 2461
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddMergeSeq([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x0600099E RID: 2462
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddNext([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x0600099F RID: 2463
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddNextIf([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string MergeField, [In] WdMailMergeComparison Comparison, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTo);

		// Token: 0x060009A0 RID: 2464
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddSet([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ValueText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ValueAutoText);

		// Token: 0x060009A1 RID: 2465
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddSkipIf([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string MergeField, [In] WdMailMergeComparison Comparison, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTo);
	}
}
