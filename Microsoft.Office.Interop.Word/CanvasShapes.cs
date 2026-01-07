using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200023A RID: 570
	[Guid("396F9073-F9FD-11D3-8EA0-0050049A1A01")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CanvasShapes : IEnumerable
	{
		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06001CF2 RID: 7410
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06001CF3 RID: 7411
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06001CF4 RID: 7412
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06001CF5 RID: 7413
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001CF6 RID: 7414
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E8D RID: 3725
		[DispId(0)]
		Shape this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001CF8 RID: 7416
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCallout([In] MsoCalloutType Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06001CF9 RID: 7417
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddConnector([In] MsoConnectorType Type, [In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x06001CFA RID: 7418
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddCurve([MarshalAs(UnmanagedType.Struct)] [In] ref object SafeArrayOfPoints);

		// Token: 0x06001CFB RID: 7419
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLabel([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06001CFC RID: 7420
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddLine([In] float BeginX, [In] float BeginY, [In] float EndX, [In] float EndY);

		// Token: 0x06001CFD RID: 7421
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPicture([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveWithDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height);

		// Token: 0x06001CFE RID: 7422
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddPolyline([MarshalAs(UnmanagedType.Struct)] [In] ref object SafeArrayOfPoints);

		// Token: 0x06001CFF RID: 7423
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddShape([In] int Type, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06001D00 RID: 7424
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextEffect([In] MsoPresetTextEffect PresetTextEffect, [MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string FontName, [In] float FontSize, [In] MsoTriState FontBold, [In] MsoTriState FontItalic, [In] float Left, [In] float Top);

		// Token: 0x06001D01 RID: 7425
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape AddTextbox([In] MsoTextOrientation Orientation, [In] float Left, [In] float Top, [In] float Width, [In] float Height);

		// Token: 0x06001D02 RID: 7426
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FreeformBuilder BuildFreeform([In] MsoEditingType EditingType, [In] float X1, [In] float Y1);

		// Token: 0x06001D03 RID: 7427
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Range([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06001D04 RID: 7428
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();
	}
}
