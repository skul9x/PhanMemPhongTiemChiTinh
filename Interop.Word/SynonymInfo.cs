using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000151 RID: 337
	[TypeLibType(4288)]
	[Guid("0002099B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SynonymInfo
	{
		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06000D2B RID: 3371
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06000D2C RID: 3372
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06000D2D RID: 3373
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06000D2E RID: 3374
		[DispId(1)]
		string Word { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06000D2F RID: 3375
		[DispId(2)]
		bool Found { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06000D30 RID: 3376
		[DispId(3)]
		int MeaningCount { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06000D31 RID: 3377
		[DispId(4)]
		object MeaningList { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06000D32 RID: 3378
		[DispId(5)]
		object PartOfSpeechList { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06000D33 RID: 3379
		[DispId(7)]
		object SynonymList { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06000D34 RID: 3380
		[DispId(8)]
		object AntonymList { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06000D35 RID: 3381
		[DispId(9)]
		object RelatedExpressionList { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06000D36 RID: 3382
		[DispId(10)]
		object RelatedWordList { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
