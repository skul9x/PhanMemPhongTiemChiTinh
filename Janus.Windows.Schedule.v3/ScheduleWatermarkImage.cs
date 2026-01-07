using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Imaging;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200007C RID: 124
	public class ScheduleWatermarkImage : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x0005D35D File Offset: 0x0005B55D
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x0005D360 File Offset: 0x0005B560
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x0005D363 File Offset: 0x0005B563
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0005D368 File Offset: 0x0005B568
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), 76);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓊᓜᓔᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓊᓜᓑᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (WashMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓊᓜᓑᒶᓘᓍᓎ"), typeof(WashMode), WashMode.System);
			this.a = (System.Drawing.ContentAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗ"), typeof(System.Drawing.ContentAlignment), System.Drawing.ContentAlignment.BottomRight);
			this.b();
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0005D4B4 File Offset: 0x0005B6B4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != 76)
			{
				info.AddValue(global::a.a("ᒪᓕᓙᓑᓊ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.a != System.Drawing.ContentAlignment.BottomRight)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗ"), this.a);
			}
			if (this.ShouldSerializeMaskColor())
			{
				info.AddValue(global::a.a("ᒶᓊᓜᓔᒬᓘᓕᓘᓛ"), this.b);
			}
			if (this.ShouldSerializeSize())
			{
				info.AddValue(global::a.a("ᒼᓒᓣᓎ"), this.a);
			}
			if (this.ShouldSerializeWashColor())
			{
				info.AddValue(global::a.a("ᓀᓊᓜᓑᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.a != WashMode.System)
			{
				info.AddValue(global::a.a("ᓀᓊᓜᓑᒶᓘᓍᓎ"), this.a);
			}
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0005D5B8 File Offset: 0x0005B7B8
		internal ScheduleWatermarkImage(Schedule schedule)
		{
			this.a = schedule;
			this.a.SystemColorsChanged += this.a;
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0005D620 File Offset: 0x0005B820
		internal ScheduleWatermarkImage(Calendar calendar)
		{
			this.a = calendar;
			this.a.SystemColorsChanged += this.a;
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0005D685 File Offset: 0x0005B885
		internal Schedule a()
		{
			return this.a;
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0005D690 File Offset: 0x0005B890
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return this.a != 76 || this.a != null || this.a != System.Drawing.ContentAlignment.BottomRight || this.b != Color.Empty || this.a != Size.Empty || this.a != Color.Empty || this.a != WashMode.System;
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0005D70C File Offset: 0x0005B90C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = 76;
			this.a = null;
			this.a = System.Drawing.ContentAlignment.BottomRight;
			this.b = Color.Empty;
			this.a = Size.Empty;
			this.a = Color.Empty;
			this.a = WashMode.System;
			this.a();
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x0005D761 File Offset: 0x0005B961
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x0005D769 File Offset: 0x0005B969
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Description("Represents the System.Drawing.Image object to use as watermark.")]
		public Image Image
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.b();
					this.a();
				}
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x0005D787 File Offset: 0x0005B987
		// (set) Token: 0x06000C4A RID: 3146 RVA: 0x0005D78F File Offset: 0x0005B98F
		[Description("Indicates the size of the image. If empty, the size of the image will be used.")]
		public Size Size
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0005D7AC File Offset: 0x0005B9AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSize()
		{
			return !this.a.Equals(Size.Empty);
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0005D7CC File Offset: 0x0005B9CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSize()
		{
			this.Size = Size.Empty;
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x0005D7D9 File Offset: 0x0005B9D9
		// (set) Token: 0x06000C4E RID: 3150 RVA: 0x0005D7E1 File Offset: 0x0005B9E1
		[Description("Indicates the alignment of the image on the control.")]
		[DefaultValue(System.Drawing.ContentAlignment.BottomRight)]
		public System.Drawing.ContentAlignment ImageAlign
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x0005D7F9 File Offset: 0x0005B9F9
		// (set) Token: 0x06000C50 RID: 3152 RVA: 0x0005D801 File Offset: 0x0005BA01
		[DefaultValue(WashMode.System)]
		[Description("Determines which color to use to wash the image")]
		public WashMode WashMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(WashMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.b();
					this.a();
				}
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x0005D83C File Offset: 0x0005BA3C
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x0005D844 File Offset: 0x0005BA44
		[DefaultValue(76)]
		[Description("Indicates the alpha component that is applied when drawing the image.")]
		public int Alpha
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x0005D86E File Offset: 0x0005BA6E
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x0005D876 File Offset: 0x0005BA76
		[Description("The color to apply to the image when WashMode is UseWashColor")]
		public Color WashColor
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.b();
					this.a();
				}
			}
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0005D899 File Offset: 0x0005BA99
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWashColor()
		{
			return !this.a.Equals(Color.Empty);
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0005D8B9 File Offset: 0x0005BAB9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWashColor()
		{
			this.WashColor = Color.Empty;
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x0005D8C6 File Offset: 0x0005BAC6
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x0005D8CE File Offset: 0x0005BACE
		[Description("The color to treat as transparent.")]
		public Color MaskColor
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.b();
					this.a();
				}
			}
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x0005D8F1 File Offset: 0x0005BAF1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMaskColor()
		{
			return !this.b.Equals(Color.Empty);
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0005D911 File Offset: 0x0005BB11
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMaskColor()
		{
			this.MaskColor = Color.Empty;
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x0005D91E File Offset: 0x0005BB1E
		private void a()
		{
			if (this.a() != null)
			{
				this.a().Invalidate(true);
				return;
			}
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x0005D948 File Offset: 0x0005BB48
		internal void a(Graphics A_1, Rectangle A_2)
		{
			if (this.a == null || this.a == 0)
			{
				return;
			}
			Size size = this.a;
			if (size == Size.Empty)
			{
				size = this.a.Size;
			}
			if (size.Width == 0 || size.Height == 0)
			{
				return;
			}
			Image image = this.a;
			if (this.a != null)
			{
				image = this.a;
			}
			ImageAttributes imageAttributes = new ImageAttributes();
			float num = (float)this.a / 255f;
			float[][] array = new float[5][];
			float[][] array2 = array;
			int num2 = 0;
			float[] array3 = new float[5];
			array3[0] = 1f;
			array2[num2] = array3;
			float[][] array4 = array;
			int num3 = 1;
			float[] array5 = new float[5];
			array5[1] = 1f;
			array4[num3] = array5;
			float[][] array6 = array;
			int num4 = 2;
			float[] array7 = new float[5];
			array7[2] = 1f;
			array6[num4] = array7;
			float[][] array8 = array;
			int num5 = 3;
			float[] array9 = new float[5];
			array9[3] = num;
			array8[num5] = array9;
			array[4] = new float[]
			{
				0f,
				0f,
				0f,
				0f,
				1f
			};
			float[][] newColorMatrix = array;
			ColorMatrix newColorMatrix2 = new ColorMatrix(newColorMatrix);
			imageAttributes.SetColorMatrix(newColorMatrix2, ColorMatrixFlag.Default);
			Rectangle destRect = this.a(A_2, size.Width, size.Height);
			A_1.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttributes);
			imageAttributes.Dispose();
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x0005DA88 File Offset: 0x0005BC88
		private Rectangle a(Rectangle A_1, int A_2, int A_3)
		{
			System.Drawing.ContentAlignment contentAlignment = this.a;
			if (contentAlignment <= System.Drawing.ContentAlignment.MiddleRight)
			{
				if (contentAlignment == System.Drawing.ContentAlignment.MiddleLeft || contentAlignment == System.Drawing.ContentAlignment.MiddleCenter || contentAlignment == System.Drawing.ContentAlignment.MiddleRight)
				{
					A_1.Y = A_1.Top + (A_1.Height - A_3) / 2;
				}
			}
			else if (contentAlignment == System.Drawing.ContentAlignment.BottomLeft || contentAlignment == System.Drawing.ContentAlignment.BottomCenter || contentAlignment == System.Drawing.ContentAlignment.BottomRight)
			{
				A_1.Y = A_1.Bottom - A_3 - 2;
			}
			System.Drawing.ContentAlignment contentAlignment2 = this.a;
			if (contentAlignment2 <= System.Drawing.ContentAlignment.MiddleCenter)
			{
				switch (contentAlignment2)
				{
				case System.Drawing.ContentAlignment.TopCenter:
					break;
				case (System.Drawing.ContentAlignment)3:
					goto IL_CE;
				case System.Drawing.ContentAlignment.TopRight:
					goto IL_BC;
				default:
					if (contentAlignment2 != System.Drawing.ContentAlignment.MiddleCenter)
					{
						goto IL_CE;
					}
					break;
				}
			}
			else
			{
				if (contentAlignment2 == System.Drawing.ContentAlignment.MiddleRight)
				{
					goto IL_BC;
				}
				if (contentAlignment2 != System.Drawing.ContentAlignment.BottomCenter)
				{
					if (contentAlignment2 != System.Drawing.ContentAlignment.BottomRight)
					{
						goto IL_CE;
					}
					goto IL_BC;
				}
			}
			A_1.X += (A_1.Width - A_2) / 2;
			goto IL_CE;
			IL_BC:
			A_1.X = A_1.Right - A_2 - 2;
			IL_CE:
			A_1.Width = A_2;
			A_1.Height = A_3;
			return A_1;
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0005DB74 File Offset: 0x0005BD74
		private void b()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null && (this.b != Color.Empty || this.a == WashMode.System || this.a != Color.Empty))
			{
				this.a = new Bitmap(this.a);
				if (this.b != Color.Empty)
				{
					this.a.MakeTransparent(this.b);
				}
				else
				{
					this.a.MakeTransparent(Color.Transparent);
				}
				Color color = this.a;
				if (this.a == WashMode.System)
				{
					bool a_ = false;
					if (this.a != null && this.a.e())
					{
						a_ = true;
					}
					else if (this.a != null && this.a.l())
					{
						a_ = true;
					}
					if (JNSAV.a(a_) && ((this.a != null && this.a.ThemedAreas != ThemedArea.None) || (this.a != null && this.a.UseThemes)))
					{
						VisualStyleElement normal = VisualStyleElement.ExplorerBar.HeaderBackground.Normal;
						VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(normal);
						color = visualStyleRenderer.GetColor(ColorProperty.GradientColor1);
					}
					else if (this.a.f() != null)
					{
						color = this.a.f().ControlDarkColor;
					}
					else
					{
						color = SystemColors.ControlDark;
					}
				}
				if (color != Color.Empty)
				{
					this.a(this.a, color, 127);
				}
			}
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0005DCEE File Offset: 0x0005BEEE
		private void a(object A_1, EventArgs A_2)
		{
			this.b();
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0005DCF8 File Offset: 0x0005BEF8
		private unsafe Color a(BitmapData A_1, int A_2, int A_3)
		{
			if (A_1.PixelFormat == PixelFormat.Format32bppArgb)
			{
				byte* ptr = (byte*)((byte*)((void*)A_1.Scan0) + (IntPtr)A_3 * (IntPtr)A_1.Stride) + (IntPtr)A_2 * 4;
				return Color.FromArgb((int)ptr[3], (int)ptr[2], (int)ptr[1], (int)(*ptr));
			}
			if (A_1.PixelFormat == PixelFormat.Format24bppRgb)
			{
				byte* ptr2 = (byte*)((byte*)((void*)A_1.Scan0) + (IntPtr)A_3 * (IntPtr)A_1.Stride) + (IntPtr)A_2 * 3;
				return Color.FromArgb((int)ptr2[2], (int)ptr2[1], (int)(*ptr2));
			}
			return Color.Empty;
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x0005DD84 File Offset: 0x0005BF84
		private unsafe void a(BitmapData A_1, Color A_2, int A_3, int A_4)
		{
			if (A_1.PixelFormat == PixelFormat.Format32bppArgb)
			{
				byte* ptr = (byte*)((byte*)((void*)A_1.Scan0) + (IntPtr)A_4 * (IntPtr)A_1.Stride) + (IntPtr)A_3 * 4;
				*ptr = A_2.B;
				ptr[1] = A_2.G;
				ptr[2] = A_2.R;
				ptr[3] = A_2.A;
				return;
			}
			if (A_1.PixelFormat == PixelFormat.Format24bppRgb)
			{
				byte* ptr2 = (byte*)((byte*)((void*)A_1.Scan0) + (IntPtr)A_4 * (IntPtr)A_1.Stride) + (IntPtr)A_3 * 3;
				*ptr2 = A_2.B;
				ptr2[1] = A_2.G;
				ptr2[2] = A_2.R;
			}
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0005DE34 File Offset: 0x0005C034
		private void a(Bitmap A_1, Color A_2, int A_3)
		{
			if (A_1.PixelFormat != PixelFormat.Format24bppRgb && A_1.PixelFormat != PixelFormat.Format32bppArgb)
			{
				this.b(A_1, A_2, A_3);
				return;
			}
			BitmapData bitmapData = null;
			try
			{
				int height = A_1.Height;
				int width = A_1.Width;
				bitmapData = A_1.LockBits(new Rectangle(0, 0, A_1.Width, A_1.Height), ImageLockMode.ReadWrite, A_1.PixelFormat);
				for (int i = 0; i < height; i++)
				{
					for (int j = 0; j < width; j++)
					{
						Color color = this.a(bitmapData, j, i);
						if (color.A != 0)
						{
							int num = (int)Math.Pow((double)(color.R * color.G * color.B), 0.3333333333333333);
							Color color2;
							if (num > A_3)
							{
								float a_ = (float)(num - A_3) / (float)(255 - A_3);
								color2 = this.a((int)color.A, Color.White, A_2, a_);
							}
							else
							{
								float a_2 = (float)num / (float)A_3;
								color2 = this.a((int)color.A, A_2, Color.Black, a_2);
							}
							if (!color.Equals(color2))
							{
								this.a(bitmapData, color2, j, i);
							}
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				if (bitmapData != null)
				{
					try
					{
						A_1.UnlockBits(bitmapData);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x0005DFD8 File Offset: 0x0005C1D8
		private void b(Bitmap A_1, Color A_2, int A_3)
		{
			int height = A_1.Height;
			int width = A_1.Width;
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					Color pixel = A_1.GetPixel(j, i);
					if (pixel.A != 0)
					{
						int num = (int)Math.Pow((double)(pixel.R * pixel.G * pixel.B), 0.3333333333333333);
						Color color;
						if (num > A_3)
						{
							float a_ = (float)(num - A_3) / (float)(255 - A_3);
							color = this.a((int)pixel.A, Color.White, A_2, a_);
						}
						else
						{
							float a_2 = (float)num / (float)A_3;
							color = this.a((int)pixel.A, A_2, Color.Black, a_2);
						}
						A_1.SetPixel(j, i, color);
					}
				}
			}
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0005E0B0 File Offset: 0x0005C2B0
		private Color a(int A_1, Color A_2, Color A_3, float A_4)
		{
			int red = (int)((float)A_2.R * A_4 + (float)A_3.R * (1f - A_4));
			int green = (int)((float)A_2.G * A_4 + (float)A_3.G * (1f - A_4));
			int blue = (int)((float)A_2.B * A_4 + (float)A_3.B * (1f - A_4));
			return Color.FromArgb(A_1, red, green, blue);
		}

		// Token: 0x040005B2 RID: 1458
		private Calendar a;

		// Token: 0x040005B3 RID: 1459
		private Schedule a;

		// Token: 0x040005B4 RID: 1460
		private Image a;

		// Token: 0x040005B5 RID: 1461
		private Size a = Size.Empty;

		// Token: 0x040005B6 RID: 1462
		private System.Drawing.ContentAlignment a = System.Drawing.ContentAlignment.BottomRight;

		// Token: 0x040005B7 RID: 1463
		private WashMode a;

		// Token: 0x040005B8 RID: 1464
		private int a = 76;

		// Token: 0x040005B9 RID: 1465
		private Color a = Color.Empty;

		// Token: 0x040005BA RID: 1466
		private Color b = Color.Empty;

		// Token: 0x040005BB RID: 1467
		private Bitmap a;
	}
}
