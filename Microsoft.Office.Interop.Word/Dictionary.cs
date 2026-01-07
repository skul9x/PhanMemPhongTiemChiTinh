using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000163 RID: 355
	[Guid("000209AD-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[ComImport]
	public interface Dictionary
	{
		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x060011B3 RID: 4531
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x060011B4 RID: 4532
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x060011B5 RID: 4533
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x060011B6 RID: 4534
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x060011B7 RID: 4535
		[DispId(1)]
		string Path { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x060011B8 RID: 4536
		// (set) Token: 0x060011B9 RID: 4537
		[DispId(2)]
		WdLanguageID LanguageID { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x060011BA RID: 4538
		[DispId(3)]
		bool ReadOnly { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x060011BB RID: 4539
		[DispId(4)]
		WdDictionaryType Type { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x060011BC RID: 4540
		// (set) Token: 0x060011BD RID: 4541
		[DispId(5)]
		bool LanguageSpecific { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060011BE RID: 4542
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
