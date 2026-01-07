using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000272 RID: 626
	[TypeLibType(4288)]
	[Guid("E3124493-7D6A-410F-9A48-CC822C033CEC")]
	[ComImport]
	public interface XSLTransform
	{
		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06001E6C RID: 7788
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06001E6D RID: 7789
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06001E6E RID: 7790
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06001E6F RID: 7791
		// (set) Token: 0x06001E70 RID: 7792
		[DispId(2)]
		string Alias { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06001E71 RID: 7793
		// (set) Token: 0x06001E72 RID: 7794
		[DispId(3)]
		string Location { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001E73 RID: 7795
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06001E74 RID: 7796
		[DispId(102)]
		string ID { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
