using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000148 RID: 328
	[Guid("00020992-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface List
	{
		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06000CD5 RID: 3285
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06000CD6 RID: 3286
		[DispId(2)]
		ListParagraphs ListParagraphs { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06000CD7 RID: 3287
		[DispId(3)]
		bool SingleListTemplate { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06000CD8 RID: 3288
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06000CD9 RID: 3289
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06000CDA RID: 3290
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000CDB RID: 3291
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x06000CDC RID: 3292
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x06000CDD RID: 3293
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x06000CDE RID: 3294
		[DispId(104)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplateOld([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList);

		// Token: 0x06000CDF RID: 3295
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		WdContinue CanContinuePreviousList([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate);

		// Token: 0x06000CE0 RID: 3296
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplate([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);
	}
}
