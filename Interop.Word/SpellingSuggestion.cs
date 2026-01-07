using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000160 RID: 352
	[TypeLibType(4288)]
	[Guid("000209AB-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComImport]
	public interface SpellingSuggestion
	{
		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06000EEF RID: 3823
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06000EF0 RID: 3824
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06000EF1 RID: 3825
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06000EF2 RID: 3826
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
