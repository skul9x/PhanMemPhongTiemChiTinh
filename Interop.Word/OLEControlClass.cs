using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200019C RID: 412
	[Guid("000209F2-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[ComSourceInterfaces("Word.OCXEvents\0\0")]
	[TypeLibType(18)]
	[ComImport]
	public class OLEControlClass : _OLEControl, OLEControl, OCXEvents_Event
	{
		// Token: 0x060014B8 RID: 5304
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern OLEControlClass();

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x060014B9 RID: 5305
		// (set) Token: 0x060014BA RID: 5306
		[DispId(-2147417853)]
		public virtual extern float Left { [DispId(-2147417853)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417853)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x060014BB RID: 5307
		// (set) Token: 0x060014BC RID: 5308
		[DispId(-2147417852)]
		public virtual extern float Top { [DispId(-2147417852)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x060014BD RID: 5309
		// (set) Token: 0x060014BE RID: 5310
		[DispId(-2147417851)]
		public virtual extern float Height { [DispId(-2147417851)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417851)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x060014BF RID: 5311
		// (set) Token: 0x060014C0 RID: 5312
		[DispId(-2147417850)]
		public virtual extern float Width { [DispId(-2147417850)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x060014C1 RID: 5313
		// (set) Token: 0x060014C2 RID: 5314
		[DispId(-2147418112)]
		public virtual extern string Name { [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x060014C3 RID: 5315
		[DispId(-2147417849)]
		public virtual extern object Automation { [DispId(-2147417849)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060014C4 RID: 5316
		[DispId(-2147417568)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Select();

		// Token: 0x060014C5 RID: 5317
		[DispId(-2147417560)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Copy();

		// Token: 0x060014C6 RID: 5318
		[DispId(-2147417559)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Cut();

		// Token: 0x060014C7 RID: 5319
		[DispId(-2147417520)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x060014C8 RID: 5320
		[DispId(-2147417519)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x060014C9 RID: 5321
		// (set) Token: 0x060014CA RID: 5322
		[DispId(-2147415101)]
		public virtual extern string AltHTML { [TypeLibFunc(64)] [DispId(-2147415101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(-2147415101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x060014CB RID: 5323
		// (remove) Token: 0x060014CC RID: 5324
		public virtual extern event OCXEvents_GotFocusEventHandler GotFocus;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060014CD RID: 5325
		// (remove) Token: 0x060014CE RID: 5326
		public virtual extern event OCXEvents_LostFocusEventHandler LostFocus;
	}
}
