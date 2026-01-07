using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200014F RID: 335
	[Guid("00020999-0000-0000-C000-000000000046")]
	[DefaultMember("FormatName")]
	[TypeLibType(4288)]
	[ComImport]
	public interface FileConverter
	{
		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06000F13 RID: 3859
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06000F14 RID: 3860
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06000F15 RID: 3861
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06000F16 RID: 3862
		[DispId(0)]
		[IndexerName("FormatName")]
		string FormatName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06000F17 RID: 3863
		[DispId(1)]
		string ClassName { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06000F18 RID: 3864
		[DispId(2)]
		int SaveFormat { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06000F19 RID: 3865
		[DispId(3)]
		int OpenFormat { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06000F1A RID: 3866
		[DispId(4)]
		bool CanSave { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06000F1B RID: 3867
		[DispId(5)]
		bool CanOpen { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06000F1C RID: 3868
		[DispId(6)]
		string Path { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06000F1D RID: 3869
		[DispId(7)]
		string Name { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06000F1E RID: 3870
		[DispId(8)]
		string Extensions { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
