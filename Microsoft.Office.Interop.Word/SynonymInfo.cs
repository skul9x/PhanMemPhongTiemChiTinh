using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000151 RID: 337
	[Guid("0002099B-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SynonymInfo
	{
		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06000F27 RID: 3879
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06000F28 RID: 3880
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06000F29 RID: 3881
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06000F2A RID: 3882
		[DispId(1)]
		string Word { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06000F2B RID: 3883
		[DispId(2)]
		bool Found { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06000F2C RID: 3884
		[DispId(3)]
		int MeaningCount { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06000F2D RID: 3885
		[DispId(4)]
		object MeaningList { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06000F2E RID: 3886
		[DispId(5)]
		object PartOfSpeechList { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06000F2F RID: 3887
		[DispId(7)]
		object SynonymList { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06000F30 RID: 3888
		[DispId(8)]
		object AntonymList { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06000F31 RID: 3889
		[DispId(9)]
		object RelatedExpressionList { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06000F32 RID: 3890
		[DispId(10)]
		object RelatedWordList { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
