using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200011F RID: 287
	[TypeLibType(4112)]
	[Guid("00020868-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IMenuItem
	{
		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x0600097E RID: 2430
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x0600097F RID: 2431
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000980 RID: 2432
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000981 RID: 2433
		// (set) Token: 0x06000982 RID: 2434
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000983 RID: 2435
		// (set) Token: 0x06000984 RID: 2436
		[DispId(599)]
		bool Checked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000985 RID: 2437
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000986 RID: 2438
		// (set) Token: 0x06000987 RID: 2439
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000988 RID: 2440
		// (set) Token: 0x06000989 RID: 2441
		[DispId(355)]
		int HelpContextID { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x0600098A RID: 2442
		// (set) Token: 0x0600098B RID: 2443
		[DispId(360)]
		string HelpFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x0600098C RID: 2444
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x0600098D RID: 2445
		// (set) Token: 0x0600098E RID: 2446
		[DispId(596)]
		string OnAction { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x0600098F RID: 2447
		// (set) Token: 0x06000990 RID: 2448
		[DispId(386)]
		string StatusBar { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
