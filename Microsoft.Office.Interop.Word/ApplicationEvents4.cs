using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000277 RID: 631
	[InterfaceType(2)]
	[Guid("00020A01-0000-0000-C000-000000000046")]
	[TypeLibType(4240)]
	[ComImport]
	public interface ApplicationEvents4
	{
		// Token: 0x06001EAF RID: 7855
		[DispId(1)]
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x06001EB0 RID: 7856
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x06001EB1 RID: 7857
		[DispId(3)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentChange();

		// Token: 0x06001EB2 RID: 7858
		[DispId(4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentOpen([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001EB3 RID: 7859
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001EB4 RID: 7860
		[DispId(7)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001EB5 RID: 7861
		[DispId(8)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] [Out] ref bool Cancel);

		// Token: 0x06001EB6 RID: 7862
		[DispId(9)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NewDocument([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001EB7 RID: 7863
		[DispId(10)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001EB8 RID: 7864
		[DispId(11)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001EB9 RID: 7865
		[DispId(12)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);

		// Token: 0x06001EBA RID: 7866
		[DispId(13)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowBeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);

		// Token: 0x06001EBB RID: 7867
		[DispId(14)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowBeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] [Out] ref bool Cancel);

		// Token: 0x06001EBC RID: 7868
		[DispId(15)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EPostagePropertyDialog([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001EBD RID: 7869
		[DispId(16)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EPostageInsert([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001EBE RID: 7870
		[DispId(17)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeAfterMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);

		// Token: 0x06001EBF RID: 7871
		[DispId(18)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeAfterRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001EC0 RID: 7872
		[DispId(19)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeBeforeMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int StartRecord, [In] int EndRecord, [In] [Out] ref bool Cancel);

		// Token: 0x06001EC1 RID: 7873
		[DispId(20)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeBeforeRecordMerge([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);

		// Token: 0x06001EC2 RID: 7874
		[DispId(21)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeDataSourceLoad([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001EC3 RID: 7875
		[DispId(22)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeDataSourceValidate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Handled);

		// Token: 0x06001EC4 RID: 7876
		[DispId(23)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeWizardSendToCustom([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001EC5 RID: 7877
		[DispId(24)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeWizardStateChange([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref int FromState, [In] ref int ToState, [In] ref bool Handled);

		// Token: 0x06001EC6 RID: 7878
		[DispId(25)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowSize([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001EC7 RID: 7879
		[DispId(26)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void XMLSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode OldXMLNode, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode NewXMLNode, [In] ref int Reason);

		// Token: 0x06001EC8 RID: 7880
		[DispId(27)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void XMLValidationError([MarshalAs(UnmanagedType.Interface)] [In] XMLNode XMLNode);

		// Token: 0x06001EC9 RID: 7881
		[DispId(28)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentSync([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] MsoSyncEventType SyncEventType);

		// Token: 0x06001ECA RID: 7882
		[DispId(29)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EPostageInsertEx([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int cpDeliveryAddrStart, [In] int cpDeliveryAddrEnd, [In] int cpReturnAddrStart, [In] int cpReturnAddrEnd, [In] int xaWidth, [In] int yaHeight, [MarshalAs(UnmanagedType.BStr)] [In] string bstrPrinterName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrPaperFeed, [In] bool fPrint, [In] [Out] ref bool fCancel);

		// Token: 0x06001ECB RID: 7883
		[DispId(30)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MailMergeDataSourceValidate2([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Handled);

		// Token: 0x06001ECC RID: 7884
		[DispId(31)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ProtectedViewWindowOpen([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow);

		// Token: 0x06001ECD RID: 7885
		[DispId(32)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ProtectedViewWindowBeforeEdit([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow, [In] [Out] ref bool Cancel);

		// Token: 0x06001ECE RID: 7886
		[DispId(33)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ProtectedViewWindowBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow, [In] int CloseReason, [In] [Out] ref bool Cancel);

		// Token: 0x06001ECF RID: 7887
		[DispId(34)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ProtectedViewWindowSize([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow);

		// Token: 0x06001ED0 RID: 7888
		[DispId(35)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ProtectedViewWindowActivate([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow);

		// Token: 0x06001ED1 RID: 7889
		[DispId(36)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ProtectedViewWindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] ProtectedViewWindow PvWindow);
	}
}
