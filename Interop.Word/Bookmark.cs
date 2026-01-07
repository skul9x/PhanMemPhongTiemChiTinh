using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000CC RID: 204
	[Guid("00020968-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Bookmark
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600025F RID: 607
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000260 RID: 608
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000261 RID: 609
		[DispId(2)]
		bool Empty { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000262 RID: 610
		// (set) Token: 0x06000263 RID: 611
		[DispId(3)]
		int Start { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000264 RID: 612
		// (set) Token: 0x06000265 RID: 613
		[DispId(4)]
		int End { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000266 RID: 614
		[DispId(5)]
		bool Column { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000267 RID: 615
		[DispId(6)]
		WdStoryType StoryType { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000268 RID: 616
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000269 RID: 617
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600026A RID: 618
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600026B RID: 619
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x0600026C RID: 620
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600026D RID: 621
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Bookmark Copy([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
