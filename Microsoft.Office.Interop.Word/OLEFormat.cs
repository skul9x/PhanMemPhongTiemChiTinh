using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000102 RID: 258
	[TypeLibType(4288)]
	[Guid("00020933-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OLEFormat
	{
		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060009B0 RID: 2480
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060009B1 RID: 2481
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060009B2 RID: 2482
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060009B3 RID: 2483
		// (set) Token: 0x060009B4 RID: 2484
		[DispId(2)]
		string ClassType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060009B5 RID: 2485
		// (set) Token: 0x060009B6 RID: 2486
		[DispId(3)]
		bool DisplayAsIcon { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060009B7 RID: 2487
		// (set) Token: 0x060009B8 RID: 2488
		[DispId(7)]
		string IconName { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060009B9 RID: 2489
		[DispId(8)]
		string IconPath { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060009BA RID: 2490
		// (set) Token: 0x060009BB RID: 2491
		[DispId(9)]
		int IconIndex { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060009BC RID: 2492
		// (set) Token: 0x060009BD RID: 2493
		[DispId(10)]
		string IconLabel { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060009BE RID: 2494
		[DispId(12)]
		string Label { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060009BF RID: 2495
		[DispId(14)]
		object Object { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060009C0 RID: 2496
		[DispId(22)]
		string ProgID { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060009C1 RID: 2497
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060009C2 RID: 2498
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Edit();

		// Token: 0x060009C3 RID: 2499
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open();

		// Token: 0x060009C4 RID: 2500
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoVerb([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object VerbIndex);

		// Token: 0x060009C5 RID: 2501
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel);

		// Token: 0x060009C6 RID: 2502
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateAs([MarshalAs(UnmanagedType.BStr)] [In] string ClassType);

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060009C7 RID: 2503
		// (set) Token: 0x060009C8 RID: 2504
		[DispId(112)]
		bool PreserveFormattingOnUpdate { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
