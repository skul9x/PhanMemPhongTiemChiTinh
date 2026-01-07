using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000276 RID: 630
	[TypeLibType(4112)]
	[Guid("00020A01-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IApplicationEvents4
	{
		// Token: 0x06001E8C RID: 7820
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x06001E8D RID: 7821
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x06001E8E RID: 7822
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentChange();

		// Token: 0x06001E8F RID: 7823
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentOpen([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001E90 RID: 7824
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001E91 RID: 7825
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001E92 RID: 7826
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] [Out] ref bool Cancel);

		// Token: 0x06001E93 RID: 7827
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewDocument([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001E94 RID: 7828
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001E95 RID: 7829
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001E96 RID: 7830
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);

		// Token: 0x06001E97 RID: 7831
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);

		// Token: 0x06001E98 RID: 7832
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);

		// Token: 0x06001E99 RID: 7833
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EPostagePropertyDialog([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001E9A RID: 7834
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EPostageInsert([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001E9B RID: 7835
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeAfterMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);

		// Token: 0x06001E9C RID: 7836
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeAfterRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001E9D RID: 7837
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeBeforeMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int StartRecord, [In] int EndRecord, [In] [Out] ref bool Cancel);

		// Token: 0x06001E9E RID: 7838
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeBeforeRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001E9F RID: 7839
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeDataSourceLoad([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001EA0 RID: 7840
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeDataSourceValidate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Handled);

		// Token: 0x06001EA1 RID: 7841
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeWizardSendToCustom([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001EA2 RID: 7842
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeWizardStateChange([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref int FromState, [In] ref int ToState, [In] ref bool Handled);

		// Token: 0x06001EA3 RID: 7843
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSize([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001EA4 RID: 7844
		[MethodImpl(MethodImplOptions.InternalCall)]
		void XMLSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode OldXMLNode, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode NewXMLNode, [In] ref int Reason);

		// Token: 0x06001EA5 RID: 7845
		[MethodImpl(MethodImplOptions.InternalCall)]
		void XMLValidationError([MarshalAs(UnmanagedType.Interface)] [In] XMLNode XMLNode);

		// Token: 0x06001EA6 RID: 7846
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentSync([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] MsoSyncEventType SyncEventType);

		// Token: 0x06001EA7 RID: 7847
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EPostageInsertEx([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int cpDeliveryAddrStart, [In] int cpDeliveryAddrEnd, [In] int cpReturnAddrStart, [In] int cpReturnAddrEnd, [In] int xaWidth, [In] int yaHeight, [MarshalAs(UnmanagedType.BStr)] [In] string bstrPrinterName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrPaperFeed, [In] bool fPrint, [In] [Out] ref bool fCancel);

		// Token: 0x06001EA8 RID: 7848
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MailMergeDataSourceValidate2([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Handled);

		// Token: 0x06001EA9 RID: 7849
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ProtectedViewWindowOpen([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow);

		// Token: 0x06001EAA RID: 7850
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ProtectedViewWindowBeforeEdit([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow, [In] [Out] ref bool Cancel);

		// Token: 0x06001EAB RID: 7851
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ProtectedViewWindowBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow, [In] int CloseReason, [In] [Out] ref bool Cancel);

		// Token: 0x06001EAC RID: 7852
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ProtectedViewWindowSize([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow);

		// Token: 0x06001EAD RID: 7853
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ProtectedViewWindowActivate([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow);

		// Token: 0x06001EAE RID: 7854
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ProtectedViewWindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow);
	}
}
