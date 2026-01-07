using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000165 RID: 357
	[Guid("000209AF-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ReadabilityStatistic
	{
		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x060011C5 RID: 4549
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x060011C6 RID: 4550
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x060011C7 RID: 4551
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x060011C8 RID: 4552
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x060011C9 RID: 4553
		[DispId(1)]
		float Value { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
