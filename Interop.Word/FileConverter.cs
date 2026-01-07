using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200014F RID: 335
	[TypeLibType(4288)]
	[Guid("00020999-0000-0000-C000-000000000046")]
	[DefaultMember("FormatName")]
	[ComImport]
	public interface FileConverter
	{
		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06000D17 RID: 3351
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06000D18 RID: 3352
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06000D19 RID: 3353
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06000D1A RID: 3354
		[DispId(0)]
		[IndexerName("FormatName")]
		string FormatName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06000D1B RID: 3355
		[DispId(1)]
		string ClassName { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06000D1C RID: 3356
		[DispId(2)]
		int SaveFormat { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06000D1D RID: 3357
		[DispId(3)]
		int OpenFormat { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06000D1E RID: 3358
		[DispId(4)]
		bool CanSave { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06000D1F RID: 3359
		[DispId(5)]
		bool CanOpen { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06000D20 RID: 3360
		[DispId(6)]
		string Path { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06000D21 RID: 3361
		[DispId(7)]
		string Name { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06000D22 RID: 3362
		[DispId(8)]
		string Extensions { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
