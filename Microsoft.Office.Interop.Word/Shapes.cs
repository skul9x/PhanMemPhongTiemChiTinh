using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000154 RID: 340
	[TypeLibType(4288)]
	[Guid("0002099F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Shapes : IEnumerable
	{
		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06000F55 RID: 3925
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06000F56 RID: 3926
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06000F57 RID: 3927
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06000F58 RID: 3928
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F59 RID: 3929
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700085D RID: 2141
		[DispId(0)]
		Shape this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000F5B RID: 3931
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCallout([In] MsoCalloutType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F5C RID: 3932
		[TypeLibFunc(64)]
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddConnector([In] MsoConnectorType Type, [In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x06000F5D RID: 3933
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCurve([MarshalAs(UnmanagedType.Struct)] [In] ref object SafeArrayOfPoints, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F5E RID: 3934
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLabel([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F5F RID: 3935
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLine([In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F60 RID: 3936
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPicture([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveWithDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F61 RID: 3937
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPolyline([MarshalAs(UnmanagedType.Struct)] [In] ref object SafeArrayOfPoints, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F62 RID: 3938
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddShape([In] int Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F63 RID: 3939
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextEffect([In] MsoPresetTextEffect PresetTextEffect, [MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string FontName, [In] float FontSize, [In] MsoTriState FontBold, [In] MsoTriState FontItalic, [In] float Left, [In] float Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F64 RID: 3940
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextbox([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F65 RID: 3941
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FreeformBuilder BuildFreeform([In] MsoEditingType EditingType, [In] float X1, [In] float Y1);

		// Token: 0x06000F66 RID: 3942
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Range([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000F67 RID: 3943
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x06000F68 RID: 3944
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddOLEObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F69 RID: 3945
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddOLEControl([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F6A RID: 3946
		[TypeLibFunc(64)]
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddDiagram([In] MsoDiagramType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F6B RID: 3947
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCanvas([In] float Left, [In] float Top, [In] float Width, [In] float Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F6C RID: 3948
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddChart([In] XlChartType Type = -1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);

		// Token: 0x06000F6D RID: 3949
		[DispId(28)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddSmartArt([MarshalAs(UnmanagedType.Interface)] [In] SmartArtLayout Layout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);
	}
}
