using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x0200003E RID: 62
	internal class JNSH
	{
		// Token: 0x06000D3D RID: 3389 RVA: 0x0004B5F2 File Offset: 0x000497F2
		internal JNSH()
		{
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0004B5FA File Offset: 0x000497FA
		internal JNSH(Image img)
		{
			this.a = img;
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0004B609 File Offset: 0x00049809
		internal bool a()
		{
			return this.a == null && this.a == null && this.a < 0 && this.a.Length <= 0;
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0004B63C File Offset: 0x0004983C
		internal Size a()
		{
			if (this.a != null)
			{
				return this.a.Size;
			}
			if (this.a != null)
			{
				return this.a.Size;
			}
			if (this.a != null)
			{
				if (this.a.Length > 0 && this.a.Images.ContainsKey(this.a))
				{
					return this.a.ImageSize;
				}
				if (this.a >= 0 && this.a < this.a.Images.Count)
				{
					return this.a.ImageSize;
				}
			}
			return Size.Empty;
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0004B6E0 File Offset: 0x000498E0
		internal void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			if (!A_3)
			{
				Image image = null;
				if (this.a != null)
				{
					A_1.DrawImage(this.a, A_2);
				}
				else if (this.a != null)
				{
					if (this.a.Length > 0 && this.a.Images.ContainsKey(this.a))
					{
						image = this.a.Images[this.a];
					}
					else if (this.a >= 0 && this.a < this.a.Images.Count)
					{
						image = this.a.Images[this.a];
					}
				}
				if (image != null)
				{
					Bitmap bitmap = new Bitmap(image, A_2.Width, A_2.Height);
					ControlPaint.DrawImageDisabled(A_1, bitmap, A_2.X, A_2.Y, SystemColors.Control);
					bitmap.Dispose();
					return;
				}
			}
			else
			{
				if (this.a != null)
				{
					A_1.DrawImage(this.a, A_2);
					return;
				}
				if (this.a != null)
				{
					if (this.a.Length > 0 && this.a.Images.ContainsKey(this.a))
					{
						if (A_2.Size == this.a.ImageSize)
						{
							this.a.Draw(A_1, A_2.X, A_2.Y, A_2.Width, A_2.Height, this.a.Images.IndexOfKey(this.a));
							return;
						}
						Image image2 = this.a.Images[this.a];
						A_1.DrawImage(image2, A_2);
						return;
					}
					else if (this.a >= 0 && this.a < this.a.Images.Count)
					{
						if (this.a.ImageSize == A_2.Size)
						{
							this.a.Draw(A_1, A_2.X, A_2.Y, A_2.Width, A_2.Height, this.a);
							return;
						}
						Image image3 = this.a.Images[this.a];
						A_1.DrawImage(image3, A_2);
					}
				}
			}
		}

		// Token: 0x040004AD RID: 1197
		internal ImageList a;

		// Token: 0x040004AE RID: 1198
		internal int a;

		// Token: 0x040004AF RID: 1199
		internal string a;

		// Token: 0x040004B0 RID: 1200
		internal Image a;

		// Token: 0x040004B1 RID: 1201
		internal Icon a;
	}
}
