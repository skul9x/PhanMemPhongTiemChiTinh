using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000095 RID: 149
	internal class JNSAE : JNSAC
	{
		// Token: 0x0600124D RID: 4685 RVA: 0x00075D5E File Offset: 0x00073F5E
		internal JNSAE(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x00075D68 File Offset: 0x00073F68
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect))
			{
				return;
			}
			object obj = item.a();
			Bitmap bitmap = null;
			if (!JNSDI.a(obj))
			{
				Image image = (Image)obj;
				if (image != null)
				{
					if (item.a.BoundImageSize.IsEmpty)
					{
						bitmap = new Bitmap(image);
					}
					else
					{
						bitmap = new Bitmap(image, item.a.BoundImageSize);
					}
					if (!item.a.BoundImageMaskColor.IsEmpty)
					{
						bitmap.MakeTransparent(item.a.BoundImageMaskColor);
					}
					image = bitmap;
				}
				JNSDI.a(g, null, global::a.a(""), image, rect, style.ImageHorizontalAlignment, style.ImageVerticalAlignment, null, null, item.a(this.a.RightToLeft), -1, null, this.a.IsPrinting());
				if (bitmap != null)
				{
					bitmap.Dispose();
				}
			}
		}
	}
}
