using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000110 RID: 272
	[DefaultMember("Valid")]
	[Guid("00020925-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DropDown
	{
		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000931 RID: 2353
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000932 RID: 2354
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000933 RID: 2355
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000934 RID: 2356
		[DispId(0)]
		[IndexerName("Valid")]
		bool Valid { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000935 RID: 2357
		// (set) Token: 0x06000936 RID: 2358
		[DispId(1)]
		int Default { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000937 RID: 2359
		// (set) Token: 0x06000938 RID: 2360
		[DispId(2)]
		int Value { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000939 RID: 2361
		[DispId(3)]
		ListEntries ListEntries { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
