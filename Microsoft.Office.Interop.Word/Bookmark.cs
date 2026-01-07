using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000CC RID: 204
	[TypeLibType(4288)]
	[Guid("00020968-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComImport]
	public interface Bookmark
	{
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600035A RID: 858
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600035B RID: 859
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600035C RID: 860
		[DispId(2)]
		bool Empty { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600035D RID: 861
		// (set) Token: 0x0600035E RID: 862
		[DispId(3)]
		int Start { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600035F RID: 863
		// (set) Token: 0x06000360 RID: 864
		[DispId(4)]
		int End { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000361 RID: 865
		[DispId(5)]
		bool Column { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000362 RID: 866
		[DispId(6)]
		WdStoryType StoryType { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000363 RID: 867
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000364 RID: 868
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000365 RID: 869
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000366 RID: 870
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000367 RID: 871
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000368 RID: 872
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Bookmark Copy([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
