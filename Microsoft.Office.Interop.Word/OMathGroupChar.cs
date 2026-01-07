using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000291 RID: 657
	[TypeLibType(4288)]
	[Guid("02B17CB4-7D55-4B34-B38B-10381433441F")]
	[ComImport]
	public interface OMathGroupChar
	{
		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x06001F98 RID: 8088
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06001F99 RID: 8089
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06001F9A RID: 8090
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x06001F9B RID: 8091
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x06001F9C RID: 8092
		// (set) Token: 0x06001F9D RID: 8093
		[DispId(104)]
		short Char { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x06001F9E RID: 8094
		// (set) Token: 0x06001F9F RID: 8095
		[DispId(105)]
		bool CharTop { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x06001FA0 RID: 8096
		// (set) Token: 0x06001FA1 RID: 8097
		[DispId(106)]
		bool AlignTop { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
