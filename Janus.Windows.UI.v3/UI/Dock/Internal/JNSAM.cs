using System;
using System.Collections;
using System.Drawing;
using System.Reflection;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000118 RID: 280
	[DefaultMember("Item")]
	internal class JNSAM : IEnumerable
	{
		// Token: 0x06001BAC RID: 7084 RVA: 0x000B09C3 File Offset: 0x000AEBC3
		internal JNSAM()
		{
			this.a = 4;
			this.a = new ArrayList();
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x000B09DD File Offset: 0x000AEBDD
		internal void a(JNSAN A_1)
		{
			this.a.Add(A_1);
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x000B09EC File Offset: 0x000AEBEC
		internal void a()
		{
			this.a.Clear();
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x000B09F9 File Offset: 0x000AEBF9
		internal int a()
		{
			return this.a.Count;
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x000B0A06 File Offset: 0x000AEC06
		internal ItemOrientation a()
		{
			return this.a;
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x000B0A0E File Offset: 0x000AEC0E
		internal void a(ItemOrientation A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x000B0A18 File Offset: 0x000AEC18
		internal void a(Size A_1, Size A_2)
		{
			if (this.a.Count == 0)
			{
				return;
			}
			if (this.a == ItemOrientation.Horizontal)
			{
				if (A_2.Width >= A_1.Width)
				{
					return;
				}
				int i = 0;
				int num = A_2.Width - this.a * 2;
				if (num < this.a.Count * 4)
				{
					num = this.a.Count * 4;
				}
				int num2 = num / this.a.Count;
				int[] array = new int[this.a.Count];
				for (int j = 0; j < this.a.Count; j++)
				{
					JNSAN jnsan = (JNSAN)this.a[j];
					array[j] = jnsan.a().Width;
					i += jnsan.a().Width;
				}
				int num3 = 0;
				while (i > num)
				{
					if (num3 >= this.a.Count)
					{
						num3 = 0;
					}
					if (array[num3] >= num2)
					{
						array[num3]--;
						i--;
					}
					num3++;
				}
				int num4 = this.a;
				for (int k = 0; k < array.Length; k++)
				{
					JNSAN jnsan2 = (JNSAN)this.a[k];
					jnsan2.a(new Point(num4, jnsan2.a().Y));
					jnsan2.a(new Size(array[k], jnsan2.a().Height));
					num4 += array[k];
				}
				return;
			}
			else
			{
				if (A_2.Height >= A_1.Height)
				{
					return;
				}
				int l = 0;
				int num5 = A_2.Height;
				if (num5 < this.a.Count * 4)
				{
					num5 = this.a.Count * 4;
				}
				int num6 = num5 / this.a.Count;
				int[] array2 = new int[this.a.Count];
				for (int m = 0; m < this.a.Count; m++)
				{
					JNSAN jnsan3 = (JNSAN)this.a[m];
					array2[m] = jnsan3.a().Height;
				}
				int num7 = 0;
				while (l > num5)
				{
					if (num7 >= this.a.Count)
					{
						num7 = 0;
					}
					if (array2[num7] >= num6)
					{
						array2[num7]--;
						l--;
					}
					num7++;
				}
				int num8 = 0;
				for (int n = 0; n < array2.Length; n++)
				{
					JNSAN jnsan4 = (JNSAN)this.a[n];
					jnsan4.a(new Point(jnsan4.a().X, num8));
					jnsan4.a(new Size(jnsan4.a().Width, array2[n]));
					num8 += array2[n];
				}
				return;
			}
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x000B0D08 File Offset: 0x000AEF08
		internal Size a(Graphics A_1, Font A_2, int A_3)
		{
			if (this.a == ItemOrientation.Horizontal)
			{
				int num = this.a;
				int num2 = 0;
				foreach (object obj in this.a)
				{
					JNSAN jnsan = (JNSAN)obj;
					jnsan.a(new Point(num, 0));
					ButtonState a_ = ButtonState.Normal;
					if (jnsan.b)
					{
						a_ = ButtonState.Selected;
					}
					else if (jnsan.a)
					{
						a_ = ButtonState.Hot;
					}
					jnsan.a(jnsan.a(A_1, jnsan.a().a(a_), A_2, A_3, this.a));
					if (jnsan.a().Height > num2)
					{
						num2 = jnsan.a().Height;
					}
					num += jnsan.a().Width;
				}
				foreach (object obj2 in this.a)
				{
					JNSAN jnsan2 = (JNSAN)obj2;
					if (jnsan2.a().Height != num2)
					{
						jnsan2.a(new Size(jnsan2.a().Width, num2));
					}
				}
				num += this.a;
				return new Size(num, num2);
			}
			int num3 = this.a;
			int num4 = 0;
			foreach (object obj3 in this.a)
			{
				JNSAN jnsan3 = (JNSAN)obj3;
				jnsan3.a(new Point(0, num3));
				jnsan3.a(jnsan3.a(A_1, jnsan3.a().a(ButtonState.Normal), A_2, A_3, this.a));
				if (jnsan3.a().Width > num4)
				{
					num4 = jnsan3.a().Width;
				}
				num3 += jnsan3.a().Height;
			}
			foreach (object obj4 in this.a)
			{
				JNSAN jnsan4 = (JNSAN)obj4;
				if (jnsan4.a().Width != num4)
				{
					jnsan4.a(new Size(num4, jnsan4.a().Height));
				}
			}
			return new Size(num4, num3);
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x000B0FC8 File Offset: 0x000AF1C8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x000B0FD5 File Offset: 0x000AF1D5
		internal JNSAN a(int A_1)
		{
			return (JNSAN)this.a[A_1];
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x000B0FE8 File Offset: 0x000AF1E8
		internal int b()
		{
			return this.a;
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x000B0FF0 File Offset: 0x000AF1F0
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x000B0FF9 File Offset: 0x000AF1F9
		public Rectangle a()
		{
			return this.a;
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x000B1001 File Offset: 0x000AF201
		public void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x04000B79 RID: 2937
		private ArrayList a;

		// Token: 0x04000B7A RID: 2938
		private ItemOrientation a;

		// Token: 0x04000B7B RID: 2939
		private int a;

		// Token: 0x04000B7C RID: 2940
		private Rectangle a;
	}
}
