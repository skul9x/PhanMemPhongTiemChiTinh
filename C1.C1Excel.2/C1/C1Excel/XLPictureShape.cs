using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x0200001B RID: 27
	public class XLPictureShape : XLShape
	{
		// Token: 0x06000160 RID: 352 RVA: 0x0000C364 File Offset: 0x00008B64
		public XLPictureShape(Image img, int x, int y) : this(null, img, x, y, -1, -1)
		{
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000C374 File Offset: 0x00008B74
		public XLPictureShape(Image img, int x, int y, int width, int height) : this(null, img, x, y, width, height)
		{
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000C384 File Offset: 0x00008B84
		public XLPictureShape(Image img, Rectangle rc) : this(null, img, rc.X, rc.Y, rc.Width, rc.Height)
		{
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000C3AC File Offset: 0x00008BAC
		public XLPictureShape(Image img) : this(null, img, 0, 0, -1, -1)
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000C3BC File Offset: 0x00008BBC
		public XLPictureShape(Image img, Size cellSize, ContentAlignment align, ImageScaling scale) : this(null, img, 0, 0, -1, -1)
		{
			Size size = XLPictureShape.\u0092\u0099\u0004(img);
			switch (scale)
			{
			case ImageScaling.Scale:
			{
				float num = Math.Min((float)cellSize.Width / (float)size.Width, (float)cellSize.Height / (float)size.Height);
				size.Width = (int)Math.Round((double)((float)size.Width * num));
				size.Height = (int)Math.Round((double)((float)size.Height * num));
				break;
			}
			case ImageScaling.Stretch:
				size = cellSize;
				break;
			}
			Rectangle rectangle = new Rectangle(Point.Empty, size);
			if (align <= ContentAlignment.MiddleRight)
			{
				if (align == ContentAlignment.MiddleLeft || align == ContentAlignment.MiddleCenter || align == ContentAlignment.MiddleRight)
				{
					rectangle.Offset(0, (cellSize.Height - size.Height) / 2);
				}
			}
			else if (align == ContentAlignment.BottomLeft || align == ContentAlignment.BottomCenter || align == ContentAlignment.BottomRight)
			{
				rectangle.Offset(0, cellSize.Height - size.Height);
			}
			if (align <= ContentAlignment.MiddleCenter)
			{
				switch (align)
				{
				case ContentAlignment.TopCenter:
					goto IL_156;
				case (ContentAlignment)3:
					goto IL_16F;
				case ContentAlignment.TopRight:
					break;
				default:
					if (align != ContentAlignment.MiddleCenter)
					{
						goto IL_16F;
					}
					goto IL_156;
				}
			}
			else if (align != ContentAlignment.MiddleRight)
			{
				if (align == ContentAlignment.BottomCenter)
				{
					goto IL_156;
				}
				if (align != ContentAlignment.BottomRight)
				{
					goto IL_16F;
				}
			}
			rectangle.Offset(cellSize.Width - size.Width, 0);
			goto IL_16F;
			IL_156:
			rectangle.Offset((cellSize.Width - size.Width) / 2, 0);
			IL_16F:
			if (scale == ImageScaling.Clip)
			{
				if (rectangle.Y < 0)
				{
					this.TopClip = -rectangle.Y;
					rectangle.Height += rectangle.Y;
					rectangle.Y = 0;
				}
				if (rectangle.X < 0)
				{
					this.LeftClip = -rectangle.X;
					rectangle.Width += rectangle.X;
					rectangle.X = 0;
				}
				if (rectangle.Right > cellSize.Width)
				{
					this.RightClip = rectangle.Right - cellSize.Width;
					rectangle.Width = cellSize.Width - rectangle.X;
				}
				if (rectangle.Bottom > cellSize.Height)
				{
					this.BottomClip = rectangle.Bottom - cellSize.Height;
					rectangle.Height = cellSize.Height - rectangle.Y;
				}
			}
			base.Rectangle = rectangle;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000C628 File Offset: 0x00008E28
		public XLPictureShape(XLSheet sheet, Image img, int x, int y, int width, int height) : this(sheet, img)
		{
			if (img != null && (width < 0 || height < 0))
			{
				Size size = XLPictureShape.\u0092\u0099\u0004(img);
				if (width < 0)
				{
					width = size.Width;
				}
				if (height < 0)
				{
					height = size.Height;
				}
			}
			base.Rectangle = new Rectangle(x, y, width, height);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000C680 File Offset: 0x00008E80
		internal XLPictureShape(XLSheet sheet, Image img) : base(sheet)
		{
			this.\u0003 = Color.Empty;
			this.\u0004 = 0.5f;
			this.\u0005 = 0.5f;
			this.\u0006 = img;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0000C6B4 File Offset: 0x00008EB4
		public override bool IsEmpty
		{
			get
			{
				return this.\u0006 == null;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000C6C0 File Offset: 0x00008EC0
		public Image Image
		{
			get
			{
				return this.\u0006;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000C6C8 File Offset: 0x00008EC8
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000C6D0 File Offset: 0x00008ED0
		public XLPictureViewType ViewType
		{
			get
			{
				return this.\u0001;
			}
			set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000C6DC File Offset: 0x00008EDC
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0000C6E4 File Offset: 0x00008EE4
		public float Brightness
		{
			get
			{
				return this.\u0004;
			}
			set
			{
				this.\u0004 = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000C6F0 File Offset: 0x00008EF0
		// (set) Token: 0x0600016E RID: 366 RVA: 0x0000C6F8 File Offset: 0x00008EF8
		public float Contrast
		{
			get
			{
				return this.\u0005;
			}
			set
			{
				this.\u0005 = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000C704 File Offset: 0x00008F04
		// (set) Token: 0x06000170 RID: 368 RVA: 0x0000C70C File Offset: 0x00008F0C
		public Color Transparent
		{
			get
			{
				return this.\u0003;
			}
			set
			{
				this.\u0003 = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0000C718 File Offset: 0x00008F18
		// (set) Token: 0x06000172 RID: 370 RVA: 0x0000C744 File Offset: 0x00008F44
		public int LeftClip
		{
			get
			{
				return (int)Math.Round((double)(this.\u0007 * (float)this.ImageSize.Width));
			}
			set
			{
				this.\u0007 = Math.Min(1f, (float)value / (float)this.ImageSize.Width);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000173 RID: 371 RVA: 0x0000C774 File Offset: 0x00008F74
		// (set) Token: 0x06000174 RID: 372 RVA: 0x0000C7A0 File Offset: 0x00008FA0
		public int RightClip
		{
			get
			{
				return (int)Math.Round((double)(this.\u000E * (float)this.ImageSize.Width));
			}
			set
			{
				this.\u000E = Math.Min(1f, (float)value / (float)this.ImageSize.Width);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000C7D0 File Offset: 0x00008FD0
		// (set) Token: 0x06000176 RID: 374 RVA: 0x0000C7FC File Offset: 0x00008FFC
		public int TopClip
		{
			get
			{
				return (int)Math.Round((double)(this.\u0008 * (float)this.ImageSize.Height));
			}
			set
			{
				this.\u0008 = Math.Min(1f, (float)value / (float)this.ImageSize.Height);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000C82C File Offset: 0x0000902C
		// (set) Token: 0x06000178 RID: 376 RVA: 0x0000C858 File Offset: 0x00009058
		public int BottomClip
		{
			get
			{
				return (int)Math.Round((double)(this.\u000F * (float)this.ImageSize.Height));
			}
			set
			{
				this.\u000F = Math.Min(1f, (float)value / (float)this.ImageSize.Height);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000C888 File Offset: 0x00009088
		public Size ImageSize
		{
			get
			{
				if (this.\u0006 == null)
				{
					return base.Rectangle.Size;
				}
				return XLPictureShape.\u0092\u0099\u0004(this.\u0006);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000C8B8 File Offset: 0x000090B8
		// (set) Token: 0x0600017B RID: 379 RVA: 0x0000C8D0 File Offset: 0x000090D0
		public string FileName
		{
			get
			{
				if (this.\u0002 == null)
				{
					return string.Empty;
				}
				return this.\u0002;
			}
			set
			{
				this.\u0002 = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000C8DC File Offset: 0x000090DC
		internal override \u0018\u008F\u0004 ShapeType
		{
			get
			{
				return \u0018\u008F\u0004.\u0017\u0002;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600017D RID: 381 RVA: 0x0000C8E0 File Offset: 0x000090E0
		internal override \u0017\u008F\u0004 AnchorType
		{
			get
			{
				return \u0017\u008F\u0004.\u0002;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000C8E4 File Offset: 0x000090E4
		internal override bool IsClientTextbox
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000C8E8 File Offset: 0x000090E8
		protected internal override IDictionary ParseProperties(IDictionary properties)
		{
			Dictionary<ushort, int> dictionary = new Dictionary<ushort, int>();
			properties = base.ParseProperties(properties);
			foreach (object obj in properties.Keys)
			{
				ushort num = (ushort)obj;
				int num2 = (int)properties[num];
				int num3 = (int)(num & 16383);
				switch (num3)
				{
				case 256:
					this.\u0008 = Math.Min(1f, (float)num2 / 65535f);
					continue;
				case 257:
					this.\u000F = Math.Min(1f, (float)num2 / 65535f);
					continue;
				case 258:
					this.\u0007 = Math.Min(1f, (float)num2 / 65535f);
					continue;
				case 259:
					this.\u000E = Math.Min(1f, (float)num2 / 65535f);
					continue;
				case 260:
					if (num2 <= base.Workbook.\u001C.Count)
					{
						this.\u0006 = (Image)base.Workbook.\u001C[num2 - 1];
						continue;
					}
					continue;
				case 261:
				case 262:
					break;
				case 263:
					this.\u0003 = Color.FromArgb(num2);
					continue;
				case 264:
					this.\u0005 = XLPictureShape.\u0093\u0099\u0004(num2);
					continue;
				case 265:
					this.\u0004 = 0.5f + (float)num2 / 65536f;
					continue;
				default:
					if (num3 == 319)
					{
						int num4 = num2 & 255;
						if (num4 != 0)
						{
							switch (num4)
							{
							case 4:
								this.\u0001 = XLPictureViewType.GrayScale;
								continue;
							case 6:
								this.\u0001 = XLPictureViewType.BlackAndWhite;
								continue;
							}
						}
						this.\u0001 = XLPictureViewType.Auto;
						continue;
					}
					break;
				}
				dictionary.Add(num, num2);
			}
			return dictionary;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000CAE8 File Offset: 0x000092E8
		protected internal override void CreateProperties(IDictionary properties)
		{
			properties.Add(260, 1 + base.Workbook.\u001C.IndexOf(this.\u0006));
			if (this.\u0008 > 0f)
			{
				properties.Add(256, (int)Math.Round((double)(this.\u0008 * 65535f)));
			}
			if (this.\u000F > 0f)
			{
				properties.Add(257, (int)Math.Round((double)(this.\u000F * 65535f)));
			}
			if (this.\u0007 > 0f)
			{
				properties.Add(258, (int)Math.Round((double)(this.\u0007 * 65535f)));
			}
			if (this.\u000E > 0f)
			{
				properties.Add(259, (int)Math.Round((double)(this.\u000E * 65535f)));
			}
			if (this.\u0003 != Color.Empty)
			{
				properties.Add(263, this.\u0003.ToArgb());
			}
			if (this.\u0005 != 0.5f)
			{
				properties.Add(264, XLPictureShape.\u0093\u0099\u0004(this.\u0005));
			}
			if (this.\u0004 != 0.5f)
			{
				properties.Add(265, (int)Math.Round((double)((this.\u0004 - 0.5f) * 65536f), 0));
			}
			if (this.\u0001 != XLPictureViewType.Auto)
			{
				int num = 393216;
				if (this.\u0001 == XLPictureViewType.GrayScale)
				{
					num |= 4;
				}
				else if (this.\u0001 == XLPictureViewType.BlackAndWhite)
				{
					num |= 6;
				}
				properties.Add(319, num);
			}
			base.CreateProperties(properties);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000CCD8 File Offset: 0x000094D8
		internal static Size \u0092\u0099\u0004(Image img)
		{
			float num = img.HorizontalResolution;
			float num2 = img.VerticalResolution;
			if (num == 0f)
			{
				num = 96f;
			}
			if (num2 == 0f)
			{
				num2 = 96f;
			}
			int width = (int)Math.Round((double)((float)(img.Width * 1440) / num));
			int height = (int)Math.Round((double)((float)(img.Height * 1440) / num2));
			return new Size(width, height);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000CD44 File Offset: 0x00009544
		internal static float \u0093\u0099\u0004(int value)
		{
			float num = (float)value / 65536f;
			if (num == 1f)
			{
				num = 0.5f;
			}
			if (num > 1f)
			{
				num = 0.5f + num / 131072f;
			}
			else if (num < 1f)
			{
				num /= 2f;
			}
			return num;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000CD94 File Offset: 0x00009594
		internal static int \u0093\u0099\u0004(float value)
		{
			float num = value;
			if (num == 0.5f)
			{
				num = 1f;
			}
			else if (num > 0.5f)
			{
				num = (num - 0.5f) * 131072f;
			}
			else if (num < 0.5f)
			{
				num *= 2f;
			}
			return (int)Math.Round((double)(num * 65536f));
		}

		// Token: 0x04000113 RID: 275
		private new XLPictureViewType \u0001;

		// Token: 0x04000114 RID: 276
		private new string \u0002;

		// Token: 0x04000115 RID: 277
		private new Color \u0003;

		// Token: 0x04000116 RID: 278
		private new float \u0004;

		// Token: 0x04000117 RID: 279
		private float \u0005;

		// Token: 0x04000118 RID: 280
		internal Image \u0006;

		// Token: 0x04000119 RID: 281
		internal float \u0007;

		// Token: 0x0400011A RID: 282
		internal float \u0008;

		// Token: 0x0400011B RID: 283
		internal float \u000E;

		// Token: 0x0400011C RID: 284
		internal float \u000F;
	}
}
