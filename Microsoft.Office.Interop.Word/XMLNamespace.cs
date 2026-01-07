using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000270 RID: 624
	[TypeLibType(4288)]
	[Guid("B140A023-4850-4DA6-BC5F-CC459C4507BC")]
	[ComImport]
	public interface XMLNamespace
	{
		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06001E57 RID: 7767
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06001E58 RID: 7768
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06001E59 RID: 7769
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06001E5A RID: 7770
		[DispId(2)]
		string URI { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06001E5B RID: 7771
		// (set) Token: 0x06001E5C RID: 7772
		[DispId(3)]
		string Location { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06001E5D RID: 7773
		// (set) Token: 0x06001E5E RID: 7774
		[DispId(4)]
		string Alias { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06001E5F RID: 7775
		[DispId(5)]
		XSLTransforms XSLTransforms { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06001E60 RID: 7776
		// (set) Token: 0x06001E61 RID: 7777
		[DispId(6)]
		XSLTransform DefaultTransform { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06001E62 RID: 7778
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AttachToDocument([MarshalAs(UnmanagedType.Struct)] [In] ref object Document);

		// Token: 0x06001E63 RID: 7779
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
