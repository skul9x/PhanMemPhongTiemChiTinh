using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200026D RID: 621
	[Guid("356B06EC-4908-42A4-81FC-4B5A51F3483B")]
	[TypeLibType(4288)]
	[ComImport]
	public interface XMLSchemaReferences : IEnumerable
	{
		// Token: 0x06001E38 RID: 7736
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06001E39 RID: 7737
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06001E3A RID: 7738
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06001E3B RID: 7739
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06001E3C RID: 7740
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06001E3D RID: 7741
		// (set) Token: 0x06001E3E RID: 7742
		[DispId(3)]
		bool AutomaticValidation { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06001E3F RID: 7743
		// (set) Token: 0x06001E40 RID: 7744
		[DispId(4)]
		bool AllowSaveAsXMLWithoutValidation { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06001E41 RID: 7745
		// (set) Token: 0x06001E42 RID: 7746
		[DispId(5)]
		bool HideValidationErrors { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06001E43 RID: 7747
		// (set) Token: 0x06001E44 RID: 7748
		[DispId(6)]
		bool IgnoreMixedContent { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06001E45 RID: 7749
		// (set) Token: 0x06001E46 RID: 7750
		[DispId(7)]
		bool ShowPlaceholderText { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F58 RID: 3928
		[DispId(0)]
		XMLSchemaReference this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001E48 RID: 7752
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Validate();

		// Token: 0x06001E49 RID: 7753
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLSchemaReference Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NamespaceURI, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Alias, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [In] bool InstallForAllUsers = false);
	}
}
