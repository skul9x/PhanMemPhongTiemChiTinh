using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000278 RID: 632
	[Guid("00020A02-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4112)]
	[ComImport]
	public interface DocumentEvents2
	{
		// Token: 0x06001ED2 RID: 7890
		[DispId(4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void New();

		// Token: 0x06001ED3 RID: 7891
		[DispId(5)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Open();

		// Token: 0x06001ED4 RID: 7892
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x06001ED5 RID: 7893
		[DispId(7)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Sync(MsoSyncEventType SyncEventType);

		// Token: 0x06001ED6 RID: 7894
		[DispId(8)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void XMLAfterInsert([MarshalAs(UnmanagedType.Interface)] [In] XMLNode NewXMLNode, [In] bool InUndoRedo);

		// Token: 0x06001ED7 RID: 7895
		[DispId(9)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void XMLBeforeDelete([MarshalAs(UnmanagedType.Interface)] [In] Range DeletedRange, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode OldXMLNode, [In] bool InUndoRedo);

		// Token: 0x06001ED8 RID: 7896
		[DispId(12)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ContentControlAfterAdd([MarshalAs(UnmanagedType.Interface)] [In] ContentControl NewContentControl, [In] bool InUndoRedo);

		// Token: 0x06001ED9 RID: 7897
		[DispId(13)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ContentControlBeforeDelete([MarshalAs(UnmanagedType.Interface)] [In] ContentControl OldContentControl, [In] bool InUndoRedo);

		// Token: 0x06001EDA RID: 7898
		[DispId(14)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ContentControlOnExit([MarshalAs(UnmanagedType.Interface)] [In] ContentControl ContentControl, [In] [Out] ref bool Cancel);

		// Token: 0x06001EDB RID: 7899
		[DispId(15)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ContentControlOnEnter([MarshalAs(UnmanagedType.Interface)] [In] ContentControl ContentControl);

		// Token: 0x06001EDC RID: 7900
		[DispId(16)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ContentControlBeforeStoreUpdate([MarshalAs(UnmanagedType.Interface)] [In] ContentControl ContentControl, [MarshalAs(UnmanagedType.BStr)] [In] [Out] ref string Content);

		// Token: 0x06001EDD RID: 7901
		[DispId(17)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ContentControlBeforeContentUpdate([MarshalAs(UnmanagedType.Interface)] [In] ContentControl ContentControl, [MarshalAs(UnmanagedType.BStr)] [In] [Out] ref string Content);

		// Token: 0x06001EDE RID: 7902
		[DispId(18)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BuildingBlockInsert([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string Category, [MarshalAs(UnmanagedType.BStr)] [In] string BlockType, [MarshalAs(UnmanagedType.BStr)] [In] string Template);
	}
}
