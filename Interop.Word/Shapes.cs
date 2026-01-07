using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000154 RID: 340
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("0002099F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Shapes : IEnumerable
	{
		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06000D59 RID: 3417
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06000D5A RID: 3418
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06000D5B RID: 3419
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06000D5C RID: 3420
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000D5D RID: 3421
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000D5E RID: 3422
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000D5F RID: 3423
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCallout([In] MsoCalloutType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000D60 RID: 3424
		[TypeLibFunc(64)]
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddConnector([In] MsoConnectorType Type, [In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x06000D61 RID: 3425
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCurve([MarshalAs(UnmanagedType.Struct)] [In] ref object SafeArrayOfPoints, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000D62 RID: 3426
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLabel([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000D63 RID: 3427
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLine([In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000D64 RID: 3428
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPicture([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveWithDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000D65 RID: 3429
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPolyline([MarshalAs(UnmanagedType.Struct)] [In] ref object SafeArrayOfPoints, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000D66 RID: 3430
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddShape([In] int Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000D67 RID: 3431
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextEffect([In] MsoPresetTextEffect PresetTextEffect, [MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string FontName, [In] float FontSize, [In] MsoTriState FontBold, [In] MsoTriState FontItalic, [In] float Left, [In] float Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000D68 RID: 3432
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextbox([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000D69 RID: 3433
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FreeformBuilder BuildFreeform([In] MsoEditingType EditingType, [In] float X1, [In] float Y1);

		// Token: 0x06000D6A RID: 3434
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Range([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000D6B RID: 3435
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x06000D6C RID: 3436
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddOLEObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000D6D RID: 3437
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddOLEControl([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);
	}
}
