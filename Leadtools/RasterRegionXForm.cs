using System;

namespace Leadtools
{
	/// <summary>Provides data for translating between region coordinates and external representations of those coordinates. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>All region methods accept a null reference (Nothing in Visual Basic). In that case, no transformation occurs. The scalar fields default to
	///        1, the offsets default to 0, and the view perspective defaults to the image view perspective.</para>
	///   <para>Several of the LEADTOOLS methods for creating and working with an image region use coordinates from an external representation of the
	///        region, such as a shape drawn in a device context. To compensate for possible differences in view perspective, scaling, and display offsets,
	///        these LEADTOOLS methods require that you provide translation information in an <see cref="T:Leadtools.RasterRegionXForm" /> object.</para>
	///   <para>In most cases, the external representation of an image region is scaled and positioned relative to the display coordinates of a
	///        LEADTOOLS painting method. Therefore, the following table describes the fields to set in the <see cref="T:Leadtools.RasterRegionXForm" /> object, based on
	///        the parameters of the display methods.</para>
	///   <para>
	///        When assigning an external representation to an image, every point (Xa, Ya) in the an external representation is transformed
	///        (by <see cref="T:Leadtools.RasterRegionXForm" />) to point (Xc, Yc) in the image region as follows:</para>
	///   <para>
	///     <code>
	///        1. Add offsets:
	///             Xb = Xa + XForm.XOffset
	///             Yb = Ya + XForm.YOffset
	///
	///        2. Multiply by scalars:
	///             Xc = (Xb * XForm.XScalarNumerator) / XForm.XScalarDenominator
	///             Yc = (Yb * XForm.YScalarNumerator) / XForm.YScalarDenominator
	///
	///        3. Compensate for view perspective (updating Xc and Yc in place):
	///             PointToImage(XForm.ViewPerspective, Xc, Yc)
	///        </code>
	///   </para>
	///   <para>
	///        When retrieving an external representation from an image, every point (Xa, Ya) in the image region is transformed
	///        (by <see cref="T:Leadtools.RasterRegionXForm" />) to point (Xc, Yc) in the external region as follows:</para>
	///   <para>
	///     <code>
	///        1. Compensate for view perspective (updating Xa and Ya in place):
	///             PointFromImage(XForm.ViewPerspective, Xa, Ya)
	///
	///        2. Mulitply by scalars:
	///             Xb = (Xa * XForm.XScalarNumerator) / XForm.XScalarDenominator
	///             Yb = (Ya * XForm.YScalarNumerator) / XForm.YScalarDenominator
	///
	///        3. Add offsets:
	///             Xc = Xb + XForm.XOffset
	///             Yc = Yb + XForm.YOffset
	///        </code>
	///   </para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.TranslatingCoordinatesForARegion">Translating Coordinates for a Region.</see>.</para>
	/// </remarks>
	/// <seealso cref="T:Leadtools.Topics.CreatingaRegion">Creating an Image Region</seealso>
	/// <seealso cref="T:Leadtools.Topics.WorkingWithTheExistingRegion">Working with the Existing Image Region</seealso>
	/// <seealso cref="T:Leadtools.Topics.MethodsThatTransformTheRegionAndtheImage">Commands and Methods That Transform The Region And the Image</seealso>
	/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.Transform(Leadtools.RasterRegionXForm)">RasterRegion.Transform</see>.</example>
	// Token: 0x02000248 RID: 584
	public class RasterRegionXForm
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterRegionXForm" /> class with default values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.Transform(Leadtools.RasterRegionXForm)">RasterRegion.Transform</see>.</example>
		// Token: 0x06000610 RID: 1552 RVA: 0x00018164 File Offset: 0x00017564
		public RasterRegionXForm()
		{
			this.a = 1U;
			this.a = 1;
			this.b = 1;
			this.c = 1;
			this.d = 1;
			this.e = 0;
			this.f = 0;
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00018058 File Offset: 0x00017458
		internal RasterRegionXForm(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00018074 File Offset: 0x00017474
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_RGNXFORM* ptr = (_RGNXFORM*)value.ToPointer();
			this.a = (uint)(*(int*)ptr);
			this.a = *(int*)(ptr + 4L / (long)sizeof(_RGNXFORM));
			this.b = *(int*)(ptr + 8L / (long)sizeof(_RGNXFORM));
			this.c = *(int*)(ptr + 12L / (long)sizeof(_RGNXFORM));
			this.d = *(int*)(ptr + 16L / (long)sizeof(_RGNXFORM));
			this.e = *(int*)(ptr + 20L / (long)sizeof(_RGNXFORM));
			this.f = *(int*)(ptr + 24L / (long)sizeof(_RGNXFORM));
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x000180EC File Offset: 0x000174EC
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_RGNXFORM* ptr = (_RGNXFORM*)value.ToPointer();
			*(int*)ptr = (int)this.a;
			*(int*)(ptr + 4L / (long)sizeof(_RGNXFORM)) = this.a;
			*(int*)(ptr + 8L / (long)sizeof(_RGNXFORM)) = this.b;
			*(int*)(ptr + 12L / (long)sizeof(_RGNXFORM)) = this.c;
			*(int*)(ptr + 16L / (long)sizeof(_RGNXFORM)) = this.d;
			*(int*)(ptr + 20L / (long)sizeof(_RGNXFORM)) = this.e;
			*(int*)(ptr + 24L / (long)sizeof(_RGNXFORM)) = this.f;
		}

		/// <summary>Returns the default <see cref="T:Leadtools.RasterRegionXForm" /> values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An <see cref="T:Leadtools.RasterRegionXForm" /> initialized to the default values.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.Transform(Leadtools.RasterRegionXForm)">RasterRegion.Transform</see>.</example>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00003CF0 File Offset: 0x000030F0
		public static RasterRegionXForm Default
		{
			get
			{
				return new RasterRegionXForm();
			}
		}

		/// <summary>Creates an exact copy of this <see cref="T:Leadtools.RasterRegionXForm" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The <see cref="T:Leadtools.RasterRegionXForm" /> this method creates</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000615 RID: 1557 RVA: 0x000181A8 File Offset: 0x000175A8
		public RasterRegionXForm Clone()
		{
			return new RasterRegionXForm
			{
				a = this.a,
				a = this.a,
				b = this.b,
				c = this.c,
				d = this.d,
				e = this.e,
				f = this.f
			};
		}

		/// <summary>The view perspective of the external representation. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The view perspective of the external representation.</value>
		/// <remarks>
		///   <para>With LEADTOOLS painting methods, the view perspective is always <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.TopLeft</see>.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.TranslatingCoordinatesForARegion">Translating Coordinates for a Region</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.Transform(Leadtools.RasterRegionXForm)">RasterRegion.Transform</see>.</example>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00003D04 File Offset: 0x00003104
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x00003D18 File Offset: 0x00003118
		public RasterViewPerspective ViewPerspective
		{
			get
			{
				return (RasterViewPerspective)this.a;
			}
			set
			{
				this.a = (uint)value;
			}
		}

		/// <summary>The numerator for the X scaling factor. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The numerator for the X scaling factor.</value>
		/// <remarks>
		///   <para>When translating information from the image, you can use the width of the painting method destination rectangle for this value.</para>
		///   <para>Methods that translate in this direction are <see cref="M:Leadtools.Drawing.RasterImagePainter.PaintRegion(Leadtools.RasterImage,System.IntPtr,Leadtools.LeadRect,Leadtools.LeadRect,Leadtools.LeadRect,Leadtools.LeadRect,Leadtools.Drawing.RasterPaintProperties)" /> and <see cref="M:Leadtools.RasterImage.GetRegionBounds(Leadtools.RasterRegionXForm)" />.</para>
		///   <para>When translating information to the image, you can use the width of the painting method source rectangle for this value.
		///       (By default, it is the image width.)</para>
		///   <para>
		///       Methods that translate in this direction include:
		///       <list type="bullet"><item><description><see cref="M:Leadtools.RasterImage.AddRectangleToRegion(Leadtools.RasterRegionXForm,Leadtools.LeadRect,Leadtools.RasterRegionCombineMode)" /></description></item><item><description><see cref="M:Leadtools.RasterImage.AddRectangleToRegion(Leadtools.RasterRegionXForm,Leadtools.LeadRect,Leadtools.RasterRegionCombineMode)" /></description></item><item><description><see cref="M:Leadtools.RasterImage.AddRoundRectangleToRegion(Leadtools.RasterRegionXForm,Leadtools.LeadRect,Leadtools.LeadSize,Leadtools.RasterRegionCombineMode)" /></description></item><item><description><see cref="M:Leadtools.RasterImage.AddPolygonToRegion(Leadtools.RasterRegionXForm,Leadtools.LeadPoint[],Leadtools.LeadFillMode,Leadtools.RasterRegionCombineMode)" /></description></item><item><description><see cref="M:Leadtools.RasterImage.AddCurveToRegion(Leadtools.RasterRegionXForm,Leadtools.RasterCurve,Leadtools.RasterRegionCombineMode)" /></description></item><item><description><see cref="M:Leadtools.RasterImage.AddBeziersToRegion(Leadtools.RasterRegionXForm,Leadtools.LeadPoint[],Leadtools.LeadFillMode,Leadtools.RasterRegionCombineMode)" /></description></item></list></para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.TranslatingCoordinatesForARegion">Translating Coordinates for a Region</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.Transform(Leadtools.RasterRegionXForm)">RasterRegion.Transform</see>.</example>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00003D2C File Offset: 0x0000312C
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x00003D40 File Offset: 0x00003140
		public int XScalarNumerator
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>The denominator for the X scaling factor. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The denominator for the X scaling factor.</value>
		/// <remarks>
		///   <para>When translating information from the image, you can use the width of the painting method source rectangle for this value.
		///       (By default, it is the image width.)</para>
		///   <para>When translating information to the image, you can use the width of the painting method destination rectangle for this value.</para>
		///   <para>Refer to the <see cref="P:Leadtools.RasterRegionXForm.XScalarNumerator" /> property to see which methods translate which direction.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.TranslatingCoordinatesForARegion">Translating Coordinates for a Region</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.Transform(Leadtools.RasterRegionXForm)">RasterRegion.Transform</see>.</example>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00003D54 File Offset: 0x00003154
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x00003D68 File Offset: 0x00003168
		public int XScalarDenominator
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		/// <summary>The denominator for the Y scaling factor.<br /><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The denominator for the Y scaling factor.</value>
		/// <remarks>
		///   <para>When translating information from the image, you can use the height of the painting method destination rectangle for this value.</para>
		///   <para>When translating information to the image, you can use the height of the painting method source rectangle for this value. (By default,
		///       it is the image height.)</para>
		///   <para>Refer to the <see cref="P:Leadtools.RasterRegionXForm.XScalarNumerator" /> property to see which methods translate which direction.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.TranslatingCoordinatesForARegion">Translating Coordinates for a Region</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.Transform(Leadtools.RasterRegionXForm)">RasterRegion.Transform</see>.</example>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00003D7C File Offset: 0x0000317C
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x00003D90 File Offset: 0x00003190
		public int YScalarNumerator
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>The denominator for the Y scaling factor.<br /><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The denominator for the Y scaling factor.</value>
		/// <remarks>
		///   <para>When translating information from the image, you can use the height of the painting method source rectangle for this value.
		///       (By default, it is the image height.)</para>
		///   <para>When translating information to the image, you can use the height of the painting method destination rectangle for this value.</para>
		///   <para>Refer to the <see cref="P:Leadtools.RasterRegionXForm.XScalarNumerator" /> property to see which methods translate which direction.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.TranslatingCoordinatesForARegion">Translating Coordinates for a Region</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.Transform(Leadtools.RasterRegionXForm)">RasterRegion.Transform</see>.</example>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x00003DA4 File Offset: 0x000031A4
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x00003DB8 File Offset: 0x000031B8
		public int YScalarDenominator
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		/// <summary>The X offset of the external representation.<br /><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The X offset of the external representation.</value>
		/// <remarks>
		///   <para>When translating information from the image, you can use the left value of the painting method destination rectangle.</para>
		///   <para>When translating information to the image, you can negate the left value of the painting method destination rectangle (-left).</para>
		///   <para>Refer to the <see cref="P:Leadtools.RasterRegionXForm.XScalarNumerator" /> property to see which methods translate which direction.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.TranslatingCoordinatesForARegion">Translating Coordinates for a Region</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.Transform(Leadtools.RasterRegionXForm)">RasterRegion.Transform</see>.</example>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00003DCC File Offset: 0x000031CC
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x00003DE0 File Offset: 0x000031E0
		public int XOffset
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		/// <summary>The Y offset of the external representation.<br /><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The Y offset of the external representation.</value>
		/// <remarks>
		///   <para>When translating information from the image, you can use the top value of the painting method destination rectangle.</para>
		///   <para>When translating information to the image, you can negate the top value of the painting method destination rectangle (-top).</para>
		///   <para>Refer to the <see cref="P:Leadtools.RasterRegionXForm.XScalarNumerator" /> property to see which methods translate which direction.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.TranslatingCoordinatesForARegion">Translating Coordinates for a Region</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.Transform(Leadtools.RasterRegionXForm)">RasterRegion.Transform</see>.</example>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00003DF4 File Offset: 0x000031F4
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x00003E08 File Offset: 0x00003208
		public int YOffset
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x040007C4 RID: 1988
		private uint a;

		// Token: 0x040007C5 RID: 1989
		private int a;

		// Token: 0x040007C6 RID: 1990
		private int b;

		// Token: 0x040007C7 RID: 1991
		private int c;

		// Token: 0x040007C8 RID: 1992
		private int d;

		// Token: 0x040007C9 RID: 1993
		private int e;

		// Token: 0x040007CA RID: 1994
		private int f;
	}
}
