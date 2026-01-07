using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000148 RID: 328
	[TypeLibType(4288)]
	[Guid("00020992-0000-0000-C000-000000000046")]
	[ComImport]
	public interface List
	{
		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06000ECF RID: 3791
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06000ED0 RID: 3792
		[DispId(2)]
		ListParagraphs ListParagraphs { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06000ED1 RID: 3793
		[DispId(3)]
		bool SingleListTemplate { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06000ED2 RID: 3794
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06000ED3 RID: 3795
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06000ED4 RID: 3796
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000ED5 RID: 3797
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x06000ED6 RID: 3798
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x06000ED7 RID: 3799
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x06000ED8 RID: 3800
		[TypeLibFunc(64)]
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplateOld([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList);

		// Token: 0x06000ED9 RID: 3801
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		WdContinue CanContinuePreviousList([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate);

		// Token: 0x06000EDA RID: 3802
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplate([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06000EDB RID: 3803
		[DispId(4)]
		string StyleName { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000EDC RID: 3804
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplateWithLevel([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLevel);
	}
}
