using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Crownwood.Magic.Controls
{
	// Token: 0x0200001C RID: 28
	[ToolboxBitmap(typeof(InertButton))]
	[DefaultProperty("PopupStyle")]
	public class InertButton : Control
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00004E41 File Offset: 0x00003E41
		public InertButton()
		{
			this.InternalConstruct(null, -1, -1, null);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00004E53 File Offset: 0x00003E53
		public InertButton(ImageList imageList, int imageIndexEnabled)
		{
			this.InternalConstruct(imageList, imageIndexEnabled, -1, null);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00004E65 File Offset: 0x00003E65
		public InertButton(ImageList imageList, int imageIndexEnabled, int imageIndexDisabled)
		{
			this.InternalConstruct(imageList, imageIndexEnabled, imageIndexDisabled, null);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004E77 File Offset: 0x00003E77
		public InertButton(ImageList imageList, int imageIndexEnabled, int imageIndexDisabled, ImageAttributes imageAttr)
		{
			this.InternalConstruct(imageList, imageIndexEnabled, imageIndexDisabled, imageAttr);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004E8C File Offset: 0x00003E8C
		public void InternalConstruct(ImageList imageList, int imageIndexEnabled, int imageIndexDisabled, ImageAttributes imageAttr)
		{
			this._imageList = imageList;
			this._imageIndexEnabled = imageIndexEnabled;
			this._imageIndexDisabled = imageIndexDisabled;
			this._imageAttr = imageAttr;
			this._borderWidth = 2;
			this._mouseOver = false;
			this._mouseCapture = false;
			this._popupStyle = true;
			this._mouseButton = MouseButtons.None;
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);
			base.SetStyle(ControlStyles.StandardDoubleClick, false);
			base.SetStyle(ControlStyles.Selectable, false);
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00004F00 File Offset: 0x00003F00
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00004F17 File Offset: 0x00003F17
		[Category("Appearance")]
		[DefaultValue(null)]
		public ImageList ImageList
		{
			get
			{
				return this._imageList;
			}
			set
			{
				if (this._imageList != value)
				{
					this._imageList = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00004F30 File Offset: 0x00003F30
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00004F47 File Offset: 0x00003F47
		[DefaultValue(-1)]
		[Category("Appearance")]
		public int ImageIndexEnabled
		{
			get
			{
				return this._imageIndexEnabled;
			}
			set
			{
				if (this._imageIndexEnabled != value)
				{
					this._imageIndexEnabled = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00004F60 File Offset: 0x00003F60
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00004F77 File Offset: 0x00003F77
		[DefaultValue(-1)]
		[Category("Appearance")]
		public int ImageIndexDisabled
		{
			get
			{
				return this._imageIndexDisabled;
			}
			set
			{
				if (this._imageIndexDisabled != value)
				{
					this._imageIndexDisabled = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00004F90 File Offset: 0x00003F90
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00004FA7 File Offset: 0x00003FA7
		[Category("Appearance")]
		[DefaultValue(null)]
		public ImageAttributes ImageAttributes
		{
			get
			{
				return this._imageAttr;
			}
			set
			{
				if (this._imageAttr != value)
				{
					this._imageAttr = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00004FC0 File Offset: 0x00003FC0
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00004FD7 File Offset: 0x00003FD7
		[Category("Appearance")]
		[DefaultValue(2)]
		public int BorderWidth
		{
			get
			{
				return this._borderWidth;
			}
			set
			{
				if (this._borderWidth != value)
				{
					this._borderWidth = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00004FF0 File Offset: 0x00003FF0
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00005007 File Offset: 0x00004007
		[DefaultValue(true)]
		[Category("Appearance")]
		public bool PopupStyle
		{
			get
			{
				return this._popupStyle;
			}
			set
			{
				if (this._popupStyle != value)
				{
					this._popupStyle = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000501F File Offset: 0x0000401F
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (!this._mouseCapture)
			{
				this._mouseOver = true;
				this._mouseCapture = true;
				this._mouseButton = e.Button;
				base.Invalidate();
			}
			base.OnMouseDown(e);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005050 File Offset: 0x00004050
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (e.Button == this._mouseButton)
			{
				this._mouseOver = false;
				this._mouseCapture = false;
				base.Invalidate();
			}
			else
			{
				base.Capture = true;
			}
			base.OnMouseUp(e);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00005084 File Offset: 0x00004084
		protected override void OnMouseMove(MouseEventArgs e)
		{
			bool flag = base.ClientRectangle.Contains(new Point(e.X, e.Y));
			if (flag != this._mouseOver)
			{
				this._mouseOver = flag;
				base.Invalidate();
			}
			base.OnMouseMove(e);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000050CE File Offset: 0x000040CE
		protected override void OnMouseEnter(EventArgs e)
		{
			this._mouseOver = true;
			base.Invalidate();
			base.OnMouseEnter(e);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000050E4 File Offset: 0x000040E4
		protected override void OnMouseLeave(EventArgs e)
		{
			this._mouseOver = false;
			base.Invalidate();
			base.OnMouseLeave(e);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000050FC File Offset: 0x000040FC
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this._imageList != null)
			{
				if (!base.Enabled)
				{
					if (this._imageIndexDisabled != -1)
					{
						if (this._imageAttr == null)
						{
							e.Graphics.DrawImage(this._imageList.Images[this._imageIndexDisabled], new Point(1, 1));
						}
						else
						{
							Image image = this._imageList.Images[this._imageIndexDisabled];
							Point[] array = new Point[3];
							array[0].X = 1;
							array[0].Y = 1;
							array[1].X = array[0].X + image.Width;
							array[1].Y = array[0].Y;
							array[2].X = array[0].X;
							array[2].Y = array[1].Y + image.Height;
							e.Graphics.DrawImage(this._imageList.Images[this._imageIndexDisabled], array, new Rectangle(0, 0, image.Width, image.Height), GraphicsUnit.Pixel, this._imageAttr);
						}
					}
					else if (this._imageIndexEnabled != -1)
					{
						ControlPaint.DrawImageDisabled(e.Graphics, this._imageList.Images[this._imageIndexEnabled], 1, 1, this.BackColor);
					}
				}
				else
				{
					if (this._imageAttr == null)
					{
						e.Graphics.DrawImage(this._imageList.Images[this._imageIndexEnabled], (this._mouseOver && this._mouseCapture) ? new Point(2, 2) : new Point(1, 1));
					}
					else
					{
						Image image2 = this._imageList.Images[this._imageIndexEnabled];
						Point[] array2 = new Point[3];
						array2[0].X = ((this._mouseOver && this._mouseCapture) ? 2 : 1);
						array2[0].Y = ((this._mouseOver && this._mouseCapture) ? 2 : 1);
						array2[1].X = array2[0].X + image2.Width;
						array2[1].Y = array2[0].Y;
						array2[2].X = array2[0].X;
						array2[2].Y = array2[1].Y + image2.Height;
						e.Graphics.DrawImage(this._imageList.Images[this._imageIndexEnabled], array2, new Rectangle(0, 0, image2.Width, image2.Height), GraphicsUnit.Pixel, this._imageAttr);
					}
					ButtonBorderStyle buttonBorderStyle;
					if (this._popupStyle)
					{
						if (this._mouseOver && base.Enabled)
						{
							buttonBorderStyle = (this._mouseCapture ? ButtonBorderStyle.Inset : ButtonBorderStyle.Outset);
						}
						else
						{
							buttonBorderStyle = ButtonBorderStyle.Solid;
						}
					}
					else if (base.Enabled)
					{
						buttonBorderStyle = ((this._mouseOver && this._mouseCapture) ? ButtonBorderStyle.Inset : ButtonBorderStyle.Outset);
					}
					else
					{
						buttonBorderStyle = ButtonBorderStyle.Solid;
					}
					ControlPaint.DrawBorder(e.Graphics, base.ClientRectangle, this.BackColor, this._borderWidth, buttonBorderStyle, this.BackColor, this._borderWidth, buttonBorderStyle, this.BackColor, this._borderWidth, buttonBorderStyle, this.BackColor, this._borderWidth, buttonBorderStyle);
				}
			}
			base.OnPaint(e);
		}

		// Token: 0x04000024 RID: 36
		protected int _borderWidth;

		// Token: 0x04000025 RID: 37
		protected bool _mouseOver;

		// Token: 0x04000026 RID: 38
		protected bool _mouseCapture;

		// Token: 0x04000027 RID: 39
		protected bool _popupStyle;

		// Token: 0x04000028 RID: 40
		protected int _imageIndexEnabled;

		// Token: 0x04000029 RID: 41
		protected int _imageIndexDisabled;

		// Token: 0x0400002A RID: 42
		protected ImageList _imageList;

		// Token: 0x0400002B RID: 43
		protected ImageAttributes _imageAttr;

		// Token: 0x0400002C RID: 44
		protected MouseButtons _mouseButton;
	}
}
