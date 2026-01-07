using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000243 RID: 579
	[Guid("00020A00-0001-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IApplicationEvents3
	{
		// Token: 0x06001D62 RID: 7522
		[TypeLibFunc(65)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x06001D63 RID: 7523
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x06001D64 RID: 7524
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentChange();

		// Token: 0x06001D65 RID: 7525
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentOpen([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D66 RID: 7526
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001D67 RID: 7527
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001D68 RID: 7528
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] ref bool Cancel);

		// Token: 0x06001D69 RID: 7529
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewDocument([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D6A RID: 7530
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001D6B RID: 7531
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001D6C RID: 7532
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);

		// Token: 0x06001D6D RID: 7533
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);

		// Token: 0x06001D6E RID: 7534
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);

		// Token: 0x06001D6F RID: 7535
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EPostagePropertyDialog([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D70 RID: 7536
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EPostageInsert([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D71 RID: 7537
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeAfterMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);

		// Token: 0x06001D72 RID: 7538
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeAfterRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D73 RID: 7539
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeBeforeMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int StartRecord, [In] int EndRecord, [In] ref bool Cancel);

		// Token: 0x06001D74 RID: 7540
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeBeforeRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001D75 RID: 7541
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeDataSourceLoad([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D76 RID: 7542
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeDataSourceValidate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Handled);

		// Token: 0x06001D77 RID: 7543
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeWizardSendToCustom([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001D78 RID: 7544
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeWizardStateChange([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref int FromState, [In] ref int ToState, [In] ref bool Handled);

		// Token: 0x06001D79 RID: 7545
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSize([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
	}
}
