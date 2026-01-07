using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001E7 RID: 487
	[ComSourceInterfaces("Microsoft.Office.Interop.Word.OCXEvents\0\0")]
	[Guid("000209F2-0000-0000-C000-000000000046")]
	[TypeLibType(18)]
	[ClassInterface(0)]
	[ComImport]
	public class OLEControlClass : _OLEControl, OLEControl, OCXEvents_Event
	{
		// Token: 0x06001B03 RID: 6915
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern OLEControlClass();

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06001B04 RID: 6916
		// (set) Token: 0x06001B05 RID: 6917
		[DispId(-2147417853)]
		public virtual extern float Left { [DispId(-2147417853)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417853)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06001B06 RID: 6918
		// (set) Token: 0x06001B07 RID: 6919
		[DispId(-2147417852)]
		public virtual extern float Top { [DispId(-2147417852)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06001B08 RID: 6920
		// (set) Token: 0x06001B09 RID: 6921
		[DispId(-2147417851)]
		public virtual extern float Height { [DispId(-2147417851)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417851)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06001B0A RID: 6922
		// (set) Token: 0x06001B0B RID: 6923
		[DispId(-2147417850)]
		public virtual extern float Width { [DispId(-2147417850)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06001B0C RID: 6924
		// (set) Token: 0x06001B0D RID: 6925
		[DispId(-2147418112)]
		public virtual extern string Name { [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06001B0E RID: 6926
		[DispId(-2147417849)]
		public virtual extern object Automation { [DispId(-2147417849)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001B0F RID: 6927
		[DispId(-2147417568)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Select();

		// Token: 0x06001B10 RID: 6928
		[DispId(-2147417560)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Copy();

		// Token: 0x06001B11 RID: 6929
		[DispId(-2147417559)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Cut();

		// Token: 0x06001B12 RID: 6930
		[DispId(-2147417520)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x06001B13 RID: 6931
		[DispId(-2147417519)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06001B14 RID: 6932
		// (set) Token: 0x06001B15 RID: 6933
		[DispId(-2147415101)]
		public virtual extern string AltHTML { [DispId(-2147415101)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147415101)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x140000B1 RID: 177
		// (add) Token: 0x06001B16 RID: 6934
		// (remove) Token: 0x06001B17 RID: 6935
		public virtual extern event OCXEvents_GotFocusEventHandler GotFocus;

		// Token: 0x140000B2 RID: 178
		// (add) Token: 0x06001B18 RID: 6936
		// (remove) Token: 0x06001B19 RID: 6937
		public virtual extern event OCXEvents_LostFocusEventHandler LostFocus;
	}
}
