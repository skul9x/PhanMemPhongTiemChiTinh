using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000104 RID: 260
	[TypeLibType(4176)]
	[Guid("000209A4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _OLEControl
	{
		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060009D9 RID: 2521
		// (set) Token: 0x060009DA RID: 2522
		[DispId(-2147417853)]
		float Left { [DispId(-2147417853)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417853)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060009DB RID: 2523
		// (set) Token: 0x060009DC RID: 2524
		[DispId(-2147417852)]
		float Top { [DispId(-2147417852)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060009DD RID: 2525
		// (set) Token: 0x060009DE RID: 2526
		[DispId(-2147417851)]
		float Height { [DispId(-2147417851)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417851)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060009DF RID: 2527
		// (set) Token: 0x060009E0 RID: 2528
		[DispId(-2147417850)]
		float Width { [DispId(-2147417850)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060009E1 RID: 2529
		// (set) Token: 0x060009E2 RID: 2530
		[DispId(-2147418112)]
		string Name { [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060009E3 RID: 2531
		[DispId(-2147417849)]
		object Automation { [DispId(-2147417849)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060009E4 RID: 2532
		[DispId(-2147417568)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060009E5 RID: 2533
		[DispId(-2147417560)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x060009E6 RID: 2534
		[DispId(-2147417559)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x060009E7 RID: 2535
		[DispId(-2147417520)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060009E8 RID: 2536
		[DispId(-2147417519)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060009E9 RID: 2537
		// (set) Token: 0x060009EA RID: 2538
		[DispId(-2147415101)]
		string AltHTML { [TypeLibFunc(64)] [DispId(-2147415101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147415101)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
