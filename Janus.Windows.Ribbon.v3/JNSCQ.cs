using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A2 RID: 162
	internal class JNSCQ : JNSCH
	{
		// Token: 0x06000DC1 RID: 3521 RVA: 0x0005B454 File Offset: 0x00059654
		internal JNSCQ(Ribbon ribbon, Gallery gallery) : base(null, null, null, false)
		{
			this.a = ribbon;
			this.a = gallery;
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0005B470 File Offset: 0x00059670
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = (int)textRenderer.a(g, global::a.a("ᒷᓎᓠᒉᒰᓊᓕᓕᓎᓛᓢᒉᒲᓝᓎᓖ"), font, 0, 0).Width + 4;
			this.b = this.a;
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0005B4AE File Offset: 0x000596AE
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0005B4C4 File Offset: 0x000596C4
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			JNSBL.e(g, this.a, colorScheme, true);
			using (Brush brush = new SolidBrush(foreColor))
			{
				textRenderer.a(g, global::a.a("ᒷᓎᓠᒉᒰᓊᓕᓕᓎᓛᓢᒉᒲᓝᓎᓖ"), this.a, font, brush);
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0005B520 File Offset: 0x00059720
		public override void OnMouseUp(MouseEventArgs e)
		{
			this.a.a(this.a, global::a.a("ᒽᓎᓡᓝ"));
			GalleryItem galleryItem = new GalleryItem();
			this.a.GalleryItems.Add(galleryItem);
			if (galleryItem.Site != null)
			{
				galleryItem.Text = galleryItem.Site.Name;
			}
		}

		// Token: 0x040006FB RID: 1787
		private new Ribbon a;

		// Token: 0x040006FC RID: 1788
		private new Gallery a;
	}
}
