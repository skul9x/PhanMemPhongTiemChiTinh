using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200026E RID: 622
	[Guid("A87E00E9-3AC3-4B53-ABE3-7379653D0E82")]
	[TypeLibType(4288)]
	[DefaultMember("BaseName")]
	[ComImport]
	public interface XMLChildNodeSuggestion
	{
		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06001E4A RID: 7754
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06001E4B RID: 7755
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06001E4C RID: 7756
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06001E4D RID: 7757
		[DispId(0)]
		[IndexerName("BaseName")]
		string BaseName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06001E4E RID: 7758
		[DispId(3)]
		string NamespaceURI { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06001E4F RID: 7759
		[DispId(4)]
		XMLSchemaReference XMLSchemaReference { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001E50 RID: 7760
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLNode Insert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);
	}
}
