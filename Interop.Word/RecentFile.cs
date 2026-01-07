using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000D0 RID: 208
	[Guid("00020964-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[ComImport]
	public interface RecentFile
	{
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000289 RID: 649
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600028A RID: 650
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600028B RID: 651
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600028C RID: 652
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600028D RID: 653
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600028E RID: 654
		// (set) Token: 0x0600028F RID: 655
		[DispId(2)]
		bool ReadOnly { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000290 RID: 656
		[DispId(3)]
		string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000291 RID: 657
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open();

		// Token: 0x06000292 RID: 658
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
