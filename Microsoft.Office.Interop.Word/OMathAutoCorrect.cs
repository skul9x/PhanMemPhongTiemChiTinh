using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002A0 RID: 672
	[Guid("6F9D1F68-06F7-49EF-8902-185E54EB5E87")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathAutoCorrect
	{
		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06002021 RID: 8225
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06002022 RID: 8226
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06002023 RID: 8227
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06002024 RID: 8228
		// (set) Token: 0x06002025 RID: 8229
		[DispId(103)]
		bool ReplaceText { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06002026 RID: 8230
		// (set) Token: 0x06002027 RID: 8231
		[DispId(104)]
		bool UseOutsideOMath { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06002028 RID: 8232
		[DispId(105)]
		OMathAutoCorrectEntries Entries { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06002029 RID: 8233
		[DispId(106)]
		OMathRecognizedFunctions Functions { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
