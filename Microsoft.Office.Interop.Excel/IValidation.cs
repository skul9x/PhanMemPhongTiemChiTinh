using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000178 RID: 376
	[Guid("0002442F-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IValidation
	{
		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06001905 RID: 6405
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06001906 RID: 6406
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06001907 RID: 6407
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001908 RID: 6408
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([In] XlDVType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlertStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06001909 RID: 6409
		[DispId(1605)]
		int AlertStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x0600190A RID: 6410
		// (set) Token: 0x0600190B RID: 6411
		[DispId(1606)]
		bool IgnoreBlank { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x0600190C RID: 6412
		// (set) Token: 0x0600190D RID: 6413
		[DispId(1607)]
		int IMEMode { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x0600190E RID: 6414
		// (set) Token: 0x0600190F RID: 6415
		[DispId(1608)]
		bool InCellDropdown { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001910 RID: 6416
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06001911 RID: 6417
		// (set) Token: 0x06001912 RID: 6418
		[DispId(1609)]
		string ErrorMessage { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06001913 RID: 6419
		// (set) Token: 0x06001914 RID: 6420
		[DispId(1610)]
		string ErrorTitle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06001915 RID: 6421
		// (set) Token: 0x06001916 RID: 6422
		[DispId(1611)]
		string InputMessage { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06001917 RID: 6423
		// (set) Token: 0x06001918 RID: 6424
		[DispId(1612)]
		string InputTitle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06001919 RID: 6425
		[DispId(1579)]
		string Formula1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x0600191A RID: 6426
		[DispId(1580)]
		string Formula2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600191B RID: 6427
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Modify([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlertStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x0600191C RID: 6428
		[DispId(797)]
		int Operator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x0600191D RID: 6429
		// (set) Token: 0x0600191E RID: 6430
		[DispId(1613)]
		bool ShowError { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x0600191F RID: 6431
		// (set) Token: 0x06001920 RID: 6432
		[DispId(1614)]
		bool ShowInput { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06001921 RID: 6433
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06001922 RID: 6434
		[DispId(6)]
		bool Value { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
