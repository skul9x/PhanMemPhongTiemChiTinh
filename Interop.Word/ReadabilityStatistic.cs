using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000165 RID: 357
	[TypeLibType(4288)]
	[Guid("000209AF-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComImport]
	public interface ReadabilityStatistic
	{
		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06000F1C RID: 3868
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06000F1D RID: 3869
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06000F1E RID: 3870
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06000F1F RID: 3871
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06000F20 RID: 3872
		[DispId(1)]
		float Value { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
