using System;
using Leadtools.Internal;

namespace Leadtools
{
	/// <summary>Defines a curve. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.RasterCurve" /> class defines the curve to be used with the <see cref="M:Leadtools.RasterImage.AddCurveToRegion(Leadtools.RasterRegionXForm,Leadtools.RasterCurve,Leadtools.RasterRegionCombineMode)" /> method to 
	///       draw a curve using an array of <see cref="T:Leadtools.LeadPoint" /> objects. The <see cref="M:Leadtools.RasterCurve.ToBezierPoints" /> method is used to convert a
	///       curve to a Bezier. The <see cref="T:Leadtools.RasterCurve" /> class can define two types of curves, <see cref="T:Leadtools.RasterCurveType">RasterCurveType.Standard</see> and
	///       <see cref="T:Leadtools.RasterCurveType">RasterCurveType.Bezier</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This sample creates a smooth region that goes through five points, and inverts the region.</para>
	///   <code lang="VB">        Public Sub RasterCurveExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    ' load an image
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_curveinverted.bmp")
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' create a new curve object
	///    Dim curve As RasterCurve = New RasterCurve()
	///
	///    ' define the the curve
	///    curve.Points.Add(New LeadPoint(30, 30))
	///    curve.Points.Add(New LeadPoint(30, 200))
	///    curve.Points.Add(New LeadPoint(130, 130))
	///    curve.Points.Add(New LeadPoint(75, 75))
	///    curve.Points.Add(New LeadPoint(130, 30))
	///
	///    curve.Type = RasterCurveType.Standard
	///    curve.FillMode = LeadFillMode.Winding
	///    curve.Tension = 0.5
	///    curve.Close = RasterCurveClose.Close
	///
	///    image.AddCurveToRegion(Nothing, curve, RasterRegionCombineMode.Set)
	///
	///    ' do something with the region
	///    Dim cmd As InvertCommand = New InvertCommand()
	///    cmd.Run(image)
	///
	///    ' save the image back to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' Cleanup
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterCurveExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    // load an image
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_curveinverted.bmp");
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // create a new curve object
	///    RasterCurve curve = new RasterCurve();
	///
	///    // define the the curve
	///    curve.Points.Add(new LeadPoint(30, 30));
	///    curve.Points.Add(new LeadPoint(30, 200));
	///    curve.Points.Add(new LeadPoint(130, 130));
	///    curve.Points.Add(new LeadPoint(75, 75));
	///    curve.Points.Add(new LeadPoint(130, 30));
	///
	///    curve.Type = RasterCurveType.Standard;
	///    curve.FillMode = LeadFillMode.Winding;
	///    curve.Tension = 0.5;
	///    curve.Close = RasterCurveClose.Close;
	///
	///    image.AddCurveToRegion(null, curve, RasterRegionCombineMode.Set);
	///
	///    // do something with the region
	///    InvertCommand cmd = new InvertCommand();
	///    cmd.Run(image);
	///
	///    // save the image back to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24);
	///
	///    // Cleanup
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x0200025E RID: 606
	public class RasterCurve
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterCurve" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterCurve" />.
		///       </example>
		// Token: 0x0600076E RID: 1902 RVA: 0x00013C58 File Offset: 0x00013058
		public RasterCurve()
		{
			this.a = 1;
			this.a = 1U;
			this.a = 0.5;
			this.b = 1;
			this.c = 0;
			this.a = new RasterCollection<LeadPoint>();
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00013AB0 File Offset: 0x00012EB0
		internal RasterCurve(IntPtr value)
		{
			this.a = new RasterCollection<LeadPoint>();
			this.FromUnmanaged(value);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00013AD8 File Offset: 0x00012ED8
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_CURVE* ptr = (_CURVE*)value.ToPointer();
			this.a = *(int*)(ptr + 4L / (long)sizeof(_CURVE));
			this.a = (uint)(*(int*)(ptr + 20L / (long)sizeof(_CURVE)));
			this.a = *(double*)(ptr + 24L / (long)sizeof(_CURVE));
			this.b = *(int*)(ptr + 32L / (long)sizeof(_CURVE));
			this.c = *(int*)(ptr + 36L / (long)sizeof(_CURVE));
			this.a.Clear();
			IntPtr src = new IntPtr(*(long*)(ptr + 12L / (long)sizeof(_CURVE)));
			GeneralConverter.ConvertPoint(src, *(int*)(ptr + 8L / (long)sizeof(_CURVE)), this.a);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00013B68 File Offset: 0x00012F68
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_CURVE* ptr = (_CURVE*)value.ToPointer();
			*(int*)ptr = 40;
			*(int*)(ptr + 4L / (long)sizeof(_CURVE)) = this.a;
			*(int*)(ptr + 20L / (long)sizeof(_CURVE)) = (int)this.a;
			*(double*)(ptr + 24L / (long)sizeof(_CURVE)) = this.a;
			*(int*)(ptr + 32L / (long)sizeof(_CURVE)) = this.b;
			*(int*)(ptr + 36L / (long)sizeof(_CURVE)) = this.c;
			int count = this.a.Count;
			*(int*)(ptr + 8L / (long)sizeof(_CURVE)) = count;
			if (count > 0)
			{
				ulong num = (ulong)((long)count);
				tagPOINT* ptr2 = <Module>.new[]((num > 2305843009213693951UL) ? ulong.MaxValue : (num * 8UL), ref <Module>.std.nothrow);
				if (ptr2 != null)
				{
					<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr2, 43, (char*)(&<Module>.??_C@_1DC@EHNIADNM@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAC?$AAu?$AAr?$AAv?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				*(long*)(ptr + 12L / (long)sizeof(_CURVE)) = ptr2;
				if (ptr2 == null)
				{
					throw new RasterException(RasterExceptionCode.NoMemory);
				}
				IntPtr dest = new IntPtr((void*)ptr2);
				GeneralConverter.ConvertPoint(this.a, dest);
			}
			else
			{
				*(long*)(ptr + 12L / (long)sizeof(_CURVE)) = 0L;
			}
		}

		/// <summary>Gets or sets a value that indicates the type of curve being defined. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterCurveType" /> enumeration value that indicates the type of curve being defined.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterCurve" />.
		///       </example>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x000061D0 File Offset: 0x000055D0
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x000061E4 File Offset: 0x000055E4
		public RasterCurveType Type
		{
			get
			{
				return (RasterCurveType)this.a;
			}
			set
			{
				this.a = (int)value;
			}
		}

		/// <summary>The curve points. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A collection of <see cref="T:Leadtools.LeadPoint" /> objects that define the curve points.</value>
		/// <remarks>
		///       The number of points in the <see cref="P:Leadtools.RasterCurve.Points" /> collection obey the following rules:
		///       <list type="bullet"><item><description>If <see cref="P:Leadtools.RasterCurve.Type" /> is <see cref="T:Leadtools.RasterCurveType">RasterCurveType.Bezier</see>, the number of points in <see cref="P:Leadtools.RasterCurve.Points" /> must be
		///       3n + 1, where n &gt;= 1. For example, the number of points can be 4, 7, 10, 13, and so on.</description></item><item><description>If <see cref="P:Leadtools.RasterCurve.Type" /> is <see cref="T:Leadtools.RasterCurveType">RasterCurveType.Standard</see>, the number of points in <see cref="P:Leadtools.RasterCurve.Points" /> must be
		///       greater than or equal to 3. For example, the number of points can be 3, 4, 5, 6, and so on.</description></item></list></remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterCurve" />.
		///       </example>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x000061F8 File Offset: 0x000055F8
		public RasterCollection<LeadPoint> Points
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets or sets a value that indicates how to handle complex crossing lines. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.LeadFillMode" /> enumeration value that indicates how to handle complex crossing lines.</value>
		/// <remarks>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.LeadFillMode">LeadFillMode.Winding</see>
		///         </term>
		///         <description>All pixels that are inside the resulting exterior lines are in the region.</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.LeadFillMode">LeadFillMode.Alternate</see>
		///         </term>
		///         <description>The region includes the area between odd-numbered and even-numbered polygon sides on each scan line.</description>
		///       </item>
		///     </list>
		///   </para>
		///   <para>
		///     <img src="CurveFillMode.gif" />
		///   </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterCurve" />.
		///       </example>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x0000620C File Offset: 0x0000560C
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x00006228 File Offset: 0x00005628
		public LeadFillMode FillMode
		{
			get
			{
				return (this.a == 0U) ? LeadFillMode.Winding : LeadFillMode.Alternate;
			}
			set
			{
				int num = (value == LeadFillMode.Winding) ? 0 : 1;
				this.a = (uint)num;
			}
		}

		/// <summary>Gets or sets a value that indicates how straight to make the curves that connect points. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An <see cref="T:System.Double" /> value that indicates how straight to make the curves that connect points.  Valid
		///       values are between 0.0 and 1.0.</value>
		/// <remarks>
		///   <para>This value is used only when <see cref="P:Leadtools.RasterCurve.Type" /> is <see cref="T:Leadtools.RasterCurveType">RasterCurveType.Standard</see>. Valid values are between 0.0 and 1.0, where 0.0
		///       indicates straight lines, and 1.0 indicates lines with the highest curvature. A typical value for dTension is 0.5.</para>
		///   <para>
		///     <img src="CurveTension.gif" />
		///   </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterCurve" />.
		///       </example>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x00006248 File Offset: 0x00005648
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x0000625C File Offset: 0x0000565C
		public double Tension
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

		/// <summary>Gets or sets a value that indicates how the curve is closed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterCurveClose" /> enumeration value that indicates how the curve is closed.</value>
		/// <remarks>
		///   <para>Refer to <see cref="T:Leadtools.RasterCurveClose" /> for more information.</para>
		///   <para>In the following diagram, the resulting region is shown in gray:</para>
		///   <para>
		///     <img src="CurveClose.gif" />
		///   </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterCurve" />.
		///       </example>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x00006270 File Offset: 0x00005670
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x00006284 File Offset: 0x00005684
		public RasterCurveClose Close
		{
			get
			{
				return (RasterCurveClose)this.b;
			}
			set
			{
				this.b = (int)value;
			}
		}

		/// <summary>Converts the curve points to an array of Bezier points. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>An array of <see cref="T:Leadtools.LeadPoint" /> values that contain the Bezier points.</returns>
		/// <keywords>Bezier curves|Bezier splines</keywords>
		/// <remarks>
		///   <para>This method is used to convert a standard curve to an array of Bezier control points. A 
		///       standard curve (<see cref="T:Leadtools.RasterCurveType">RasterCurveType.Standard</see>)
		///       is defined by the current <see cref="T:Leadtools.RasterCurve" />. The standard curve passes through all of 
		///       the points in the <see cref="P:Leadtools.RasterCurve.Points" />
		///       collection, and is continuous at each point. This method can be used to draw a curve by 
		///       converting it to an array of Bezier points,
		///       using <see cref="M:System.Drawing.Graphics.DrawBeziers(System.Drawing.Pen,System.Drawing.PointF[])">System.Drawing.Graphics.DrawBeziers</see> to draw the equivalent 
		///       Bezier(s).</para>
		/// </remarks>
		/// <example>
		///   <para>This sample draws a smooth closed curve on a graphics that goes through five points.</para>
		///   <code lang="VB">        Public Sub ToBezierPointsExample()
		///    ' Define the curve
		///    Dim curve As RasterCurve = New RasterCurve()
		///
		///    curve.Points.Add(New LeadPoint(130, 130))
		///    curve.Points.Add(New LeadPoint(130, 300))
		///    curve.Points.Add(New LeadPoint(230, 230))
		///    curve.Points.Add(New LeadPoint(175, 175))
		///    curve.Points.Add(New LeadPoint(230, 130))
		///
		///    curve.Type = RasterCurveType.Standard
		///    curve.FillMode = LeadFillMode.Winding
		///    curve.Tension = 0.5
		///    curve.Close = RasterCurveClose.Close
		///
		///    ' convert this curve into bezier points
		///    Dim bezierPoints As LeadPoint() = curve.ToBezierPoints()
		///
		///    ' Draw this curve on a bitmap
		///    Using btmp As New System.Drawing.Bitmap(400, 400)
		///       Using g As System.Drawing.Graphics = System.Drawing.Graphics.FromImage(btmp)
		///          g.FillRectangle(System.Drawing.Brushes.White, New System.Drawing.Rectangle(0, 0, 400, 400))
		///
		///          ' Convert the LeadPoint array to a Point array
		///          Dim pts(bezierPoints.Length - 1) As System.Drawing.Point
		///          For i As Integer = 0 To bezierPoints.Length - 1
		///             pts(i) = New System.Drawing.Point(bezierPoints(i).X, bezierPoints(i).Y)
		///          Next
		///
		///          g.DrawBeziers(System.Drawing.Pens.Black, pts)
		///       End Using
		///
		///       ' save this image to disk
		///       Dim fileName As String = Path.Combine(LEAD_VARS.ImagesDir, "ToBezierPoints.bmp")
		///       btmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Bmp)
		///
		///    End Using
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void ToBezierPointsExample()
		/// {
		///    // Define the curve
		///    RasterCurve curve = new RasterCurve();
		///
		///    curve.Points.Add(new LeadPoint(130, 130));
		///    curve.Points.Add(new LeadPoint(130, 300));
		///    curve.Points.Add(new LeadPoint(230, 230));
		///    curve.Points.Add(new LeadPoint(175, 175));
		///    curve.Points.Add(new LeadPoint(230, 130));
		///
		///    curve.Type = RasterCurveType.Standard;
		///    curve.FillMode = LeadFillMode.Winding;
		///    curve.Tension = 0.5;
		///    curve.Close = RasterCurveClose.Close;
		///
		///    // convert this curve into bezier points
		///    LeadPoint[] bezierPoints = curve.ToBezierPoints();
		///
		///    // Draw this curve on a bitmap
		///    using(System.Drawing.Bitmap btmp = new System.Drawing.Bitmap(400, 400))
		///    {
		///       using(System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(btmp))
		///       {
		///          g.FillRectangle(System.Drawing.Brushes.White, new System.Drawing.Rectangle(0, 0, 400, 400));
		///
		///          // Convert the LeadPoint array to a Point array
		///          System.Drawing.Point[] pts = new System.Drawing.Point[bezierPoints.Length];
		///          for(int i = 0; i &lt; bezierPoints.Length; i++)
		///          {
		///             pts[i] = new System.Drawing.Point(bezierPoints[i].X, bezierPoints[i].Y);
		///          }
		///
		///          g.DrawBeziers(System.Drawing.Pens.Black, pts);
		///       }
		///
		///       // save this image to disk
		///       string fileName = Path.Combine(LEAD_VARS.ImagesDir, "ToBezierPoints.bmp");
		///       btmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Bmp);
		///    }
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x0600077B RID: 1915 RVA: 0x00013CA4 File Offset: 0x000130A4
		public unsafe LeadPoint[] ToBezierPoints()
		{
			_CURVE curve;
			IntPtr value = new IntPtr((void*)(&curve));
			this.ToUnmanaged(value);
			LeadPoint[] result;
			try
			{
				int num = 0;
				int code = <Module>.L_CurveToBezier(&curve, &num, null);
				RasterException.CheckErrorCode(code);
				if (num > 0)
				{
					ulong num2 = (ulong)((long)num);
					tagPOINT* p = <Module>.new[]((num2 > 2305843009213693951UL) ? ulong.MaxValue : (num2 * 8UL), ref <Module>.std.nothrow);
					tagPOINT* ptr = <Module>.LT_Namespace.NewArray<struct\u0020tagPOINT>(79, (char*)(&<Module>.??_C@_1DC@EHNIADNM@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAC?$AAu?$AAr?$AAv?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@), p);
					if (ptr == null)
					{
						throw new RasterException(RasterExceptionCode.NoMemory);
					}
					try
					{
						code = <Module>.L_CurveToBezier(&curve, &num, ptr);
						RasterException.CheckErrorCode(code);
						LeadPoint[] array = new LeadPoint[num];
						for (int i = 0; i < num; i++)
						{
							IntPtr src = new IntPtr((void*)((byte*)((long)i * 8L) + ptr));
							LeadPoint leadPoint = GeneralConverter.ConvertPoint(src);
							array[i] = leadPoint;
						}
						return array;
					}
					finally
					{
						if (ptr != null)
						{
							<Module>.LT_Namespace.DeleteArray<struct\u0020tagPOINT>(101, (char*)(&<Module>.??_C@_1DC@EHNIADNM@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAC?$AAu?$AAr?$AAv?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@), ptr);
						}
					}
				}
				result = null;
			}
			finally
			{
				if (*(ref curve + 12) != 0L)
				{
					void* ptr2 = *(ref curve + 12);
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, *(ref curve + 12), 110, (char*)(&<Module>.??_C@_1DC@EHNIADNM@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAC?$AAu?$AAr?$AAv?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					<Module>.delete[](ptr2);
				}
			}
			return result;
		}

		// Token: 0x04000822 RID: 2082
		private int a;

		// Token: 0x04000823 RID: 2083
		private RasterCollection<LeadPoint> a;

		// Token: 0x04000824 RID: 2084
		private uint a;

		// Token: 0x04000825 RID: 2085
		private double a;

		// Token: 0x04000826 RID: 2086
		private int b;

		// Token: 0x04000827 RID: 2087
		private int c;
	}
}
