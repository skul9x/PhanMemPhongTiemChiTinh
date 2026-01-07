using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200010E RID: 270
	[Guid("00020927-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Valid")]
	[ComImport]
	public interface TextInput
	{
		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000919 RID: 2329
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x0600091A RID: 2330
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x0600091B RID: 2331
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600091C RID: 2332
		[DispId(0)]
		[IndexerName("Valid")]
		bool Valid { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x0600091D RID: 2333
		// (set) Token: 0x0600091E RID: 2334
		[DispId(1)]
		string Default { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600091F RID: 2335
		[DispId(2)]
		WdTextFormFieldType Type { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000920 RID: 2336
		[DispId(3)]
		string Format { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000921 RID: 2337
		// (set) Token: 0x06000922 RID: 2338
		[DispId(4)]
		int Width { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000923 RID: 2339
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x06000924 RID: 2340
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditType([In] WdTextFormFieldType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Enabled);
	}
}
