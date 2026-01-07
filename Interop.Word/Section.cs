using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000DE RID: 222
	[TypeLibType(4288)]
	[DefaultMember("Range")]
	[Guid("00020959-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Section
	{
		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000457 RID: 1111
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000458 RID: 1112
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000459 RID: 1113
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600045A RID: 1114
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600045B RID: 1115
		// (set) Token: 0x0600045C RID: 1116
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600045D RID: 1117
		[DispId(121)]
		HeadersFooters Headers { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600045E RID: 1118
		[DispId(122)]
		HeadersFooters Footers { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600045F RID: 1119
		// (set) Token: 0x06000460 RID: 1120
		[DispId(123)]
		bool ProtectedForForms { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000461 RID: 1121
		[DispId(124)]
		int Index { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000462 RID: 1122
		// (set) Token: 0x06000463 RID: 1123
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
