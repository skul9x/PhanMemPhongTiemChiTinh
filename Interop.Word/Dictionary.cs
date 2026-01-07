using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000163 RID: 355
	[Guid("000209AD-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Dictionary
	{
		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06000F0A RID: 3850
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06000F0B RID: 3851
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06000F0C RID: 3852
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06000F0D RID: 3853
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06000F0E RID: 3854
		[DispId(1)]
		string Path { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06000F0F RID: 3855
		// (set) Token: 0x06000F10 RID: 3856
		[DispId(2)]
		WdLanguageID LanguageID { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06000F11 RID: 3857
		[DispId(3)]
		bool ReadOnly { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06000F12 RID: 3858
		[DispId(4)]
		WdDictionaryType Type { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06000F13 RID: 3859
		// (set) Token: 0x06000F14 RID: 3860
		[DispId(5)]
		bool LanguageSpecific { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000F15 RID: 3861
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
