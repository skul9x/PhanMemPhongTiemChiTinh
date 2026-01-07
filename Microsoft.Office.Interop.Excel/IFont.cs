using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000FA RID: 250
	[TypeLibType(4112)]
	[Guid("0002084D-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IFont
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000161 RID: 353
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000162 RID: 354
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000163 RID: 355
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000164 RID: 356
		// (set) Token: 0x06000165 RID: 357
		[DispId(180)]
		object Background { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000166 RID: 358
		// (set) Token: 0x06000167 RID: 359
		[DispId(96)]
		object Bold { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000168 RID: 360
		// (set) Token: 0x06000169 RID: 361
		[DispId(99)]
		object Color { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600016A RID: 362
		// (set) Token: 0x0600016B RID: 363
		[DispId(97)]
		object ColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600016C RID: 364
		// (set) Token: 0x0600016D RID: 365
		[DispId(177)]
		object FontStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600016E RID: 366
		// (set) Token: 0x0600016F RID: 367
		[DispId(101)]
		object Italic { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000170 RID: 368
		// (set) Token: 0x06000171 RID: 369
		[DispId(110)]
		object Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000172 RID: 370
		// (set) Token: 0x06000173 RID: 371
		[DispId(221)]
		object OutlineFont { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000174 RID: 372
		// (set) Token: 0x06000175 RID: 373
		[DispId(103)]
		object Shadow { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000176 RID: 374
		// (set) Token: 0x06000177 RID: 375
		[DispId(104)]
		object Size { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000178 RID: 376
		// (set) Token: 0x06000179 RID: 377
		[DispId(105)]
		object Strikethrough { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600017A RID: 378
		// (set) Token: 0x0600017B RID: 379
		[DispId(179)]
		object Subscript { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600017C RID: 380
		// (set) Token: 0x0600017D RID: 381
		[DispId(178)]
		object Superscript { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600017E RID: 382
		// (set) Token: 0x0600017F RID: 383
		[DispId(106)]
		object Underline { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000180 RID: 384
		// (set) Token: 0x06000181 RID: 385
		[DispId(2365)]
		object ThemeColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000182 RID: 386
		// (set) Token: 0x06000183 RID: 387
		[DispId(2366)]
		object TintAndShade { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000184 RID: 388
		// (set) Token: 0x06000185 RID: 389
		[DispId(2367)]
		XlThemeFont ThemeFont { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
