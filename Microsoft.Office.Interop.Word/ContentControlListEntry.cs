using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002A9 RID: 681
	[TypeLibType(4288)]
	[DefaultMember("Text")]
	[Guid("0C6FA8CA-E65F-4FC7-AB8F-20729EECBB14")]
	[ComImport]
	public interface ContentControlListEntry
	{
		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06002090 RID: 8336
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06002091 RID: 8337
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06002092 RID: 8338
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06002093 RID: 8339
		// (set) Token: 0x06002094 RID: 8340
		[DispId(0)]
		[IndexerName("Text")]
		string Text { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x06002095 RID: 8341
		// (set) Token: 0x06002096 RID: 8342
		[DispId(104)]
		string Value { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06002097 RID: 8343
		// (set) Token: 0x06002098 RID: 8344
		[DispId(105)]
		int Index { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002099 RID: 8345
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600209A RID: 8346
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MoveUp();

		// Token: 0x0600209B RID: 8347
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MoveDown();

		// Token: 0x0600209C RID: 8348
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();
	}
}
