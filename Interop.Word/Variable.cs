using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000CE RID: 206
	[Guid("00020966-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Value")]
	[ComImport]
	public interface Variable
	{
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600027A RID: 634
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600027B RID: 635
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600027C RID: 636
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600027D RID: 637
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600027E RID: 638
		// (set) Token: 0x0600027F RID: 639
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000280 RID: 640
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000281 RID: 641
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
