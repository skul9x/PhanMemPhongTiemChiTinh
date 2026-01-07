using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000244 RID: 580
	[TypeLibType(4112)]
	[Guid("00020A00-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface ApplicationEvents3
	{
		// Token: 0x06001D7A RID: 7546
		[TypeLibFunc(65)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x06001D7B RID: 7547
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x06001D7C RID: 7548
		[DispId(3)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentChange();

		// Token: 0x06001D7D RID: 7549
		[DispId(4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentOpen([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D7E RID: 7550
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001D7F RID: 7551
		[DispId(7)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001D80 RID: 7552
		[DispId(8)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] ref bool Cancel);

		// Token: 0x06001D81 RID: 7553
		[DispId(9)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NewDocument([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D82 RID: 7554
		[DispId(10)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001D83 RID: 7555
		[DispId(11)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001D84 RID: 7556
		[DispId(12)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);

		// Token: 0x06001D85 RID: 7557
		[DispId(13)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowBeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);

		// Token: 0x06001D86 RID: 7558
		[DispId(14)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowBeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);

		// Token: 0x06001D87 RID: 7559
		[DispId(15)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EPostagePropertyDialog([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D88 RID: 7560
		[DispId(16)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EPostageInsert([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D89 RID: 7561
		[DispId(17)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeAfterMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);

		// Token: 0x06001D8A RID: 7562
		[DispId(18)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeAfterRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D8B RID: 7563
		[DispId(19)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeBeforeMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int StartRecord, [In] int EndRecord, [In] ref bool Cancel);

		// Token: 0x06001D8C RID: 7564
		[DispId(20)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeBeforeRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001D8D RID: 7565
		[DispId(21)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeDataSourceLoad([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D8E RID: 7566
		[DispId(22)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeDataSourceValidate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Handled);

		// Token: 0x06001D8F RID: 7567
		[DispId(23)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeWizardSendToCustom([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D90 RID: 7568
		[DispId(24)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeWizardStateChange([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref int FromState, [In] ref int ToState, [In] ref bool Handled);

		// Token: 0x06001D91 RID: 7569
		[DispId(25)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowSize([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
	}
}
