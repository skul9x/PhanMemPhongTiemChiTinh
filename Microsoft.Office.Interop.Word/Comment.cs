using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000FA RID: 250
	[Guid("0002093D-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Comment
	{
		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000918 RID: 2328
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000919 RID: 2329
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x0600091A RID: 2330
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x0600091B RID: 2331
		[DispId(1003)]
		Range Range { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x0600091C RID: 2332
		[DispId(1004)]
		Range Reference { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x0600091D RID: 2333
		[DispId(1005)]
		Range Scope { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x0600091E RID: 2334
		[DispId(1006)]
		int Index { [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x0600091F RID: 2335
		// (set) Token: 0x06000920 RID: 2336
		[DispId(1007)]
		string Author { [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000921 RID: 2337
		// (set) Token: 0x06000922 RID: 2338
		[DispId(1008)]
		string Initial { [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000923 RID: 2339
		// (set) Token: 0x06000924 RID: 2340
		[DispId(1009)]
		bool ShowTip { [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000925 RID: 2341
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000926 RID: 2342
		[DispId(1011)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Edit();

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000927 RID: 2343
		[DispId(1010)]
		DateTime Date { [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000928 RID: 2344
		[DispId(1012)]
		bool IsInk { [DispId(1012)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
