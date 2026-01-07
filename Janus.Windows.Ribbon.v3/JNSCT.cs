using System;
using System.Collections.Generic;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A8 RID: 168
	internal class JNSCT
	{
		// Token: 0x06000E34 RID: 3636 RVA: 0x0005FFAE File Offset: 0x0005E1AE
		public JNSCT(JNSAG owner, CommandType commandsType)
		{
			this.a = new List<JNSD>();
			this.a = owner;
			this.a = commandsType;
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x0005FFCF File Offset: 0x0005E1CF
		public int a()
		{
			return this.b;
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0005FFD7 File Offset: 0x0005E1D7
		public void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0005FFE0 File Offset: 0x0005E1E0
		public int b()
		{
			return this.a;
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x0005FFE8 File Offset: 0x0005E1E8
		public void b(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0005FFF4 File Offset: 0x0005E1F4
		public bool a()
		{
			if (this.a == CommandType.LargeButton && this.a && this.a.Count > 1)
			{
				int num = this.a.Count / 3 * 3;
				for (int i = 1; i <= num; i++)
				{
					JNSE jnse = (JNSE)this.a[this.a.Count - i];
					if (jnse.SizeStyle == CommandSizeStyle.Small && jnse.a && jnse.b)
					{
						return false;
					}
				}
			}
			return this.a;
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0006007B File Offset: 0x0005E27B
		public void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x00060084 File Offset: 0x0005E284
		public Rectangle a()
		{
			if (this.a.Count > 0)
			{
				JNSD jnsd = this.a[0];
				int left = jnsd.a.Left;
				int top = jnsd.a.Top;
				int right = jnsd.a.Right;
				int bottom = jnsd.a.Bottom;
				for (int i = 1; i < this.a.Count; i++)
				{
					jnsd = this.a[i];
					Rectangle rectangle = jnsd.a;
					if (rectangle.Top < top)
					{
						top = rectangle.Top;
					}
					if (rectangle.Left < left)
					{
						left = rectangle.Left;
					}
					if (rectangle.Bottom > bottom)
					{
						bottom = rectangle.Bottom;
					}
					if (rectangle.Right > right)
					{
						right = rectangle.Right;
					}
				}
				return new Rectangle(left, top, right - left, bottom - top);
			}
			return Rectangle.Empty;
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x0006016E File Offset: 0x0005E36E
		public IList<JNSD> a()
		{
			return this.a;
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x00060178 File Offset: 0x0005E378
		public bool a(CommandBase A_1)
		{
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd.a() == A_1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x000601D0 File Offset: 0x0005E3D0
		public bool a(bool A_1)
		{
			if (this.a())
			{
				return false;
			}
			switch (this.a)
			{
			case CommandType.LargeButton:
				return this.a.Count > 1;
			case CommandType.SmallButton:
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.CommandType == CommandType.ContainerControl)
					{
						return false;
					}
					if (!jnsd.a || !jnsd.b)
					{
						return false;
					}
				}
				return true;
			case CommandType.ButtonGroup:
				return false;
			case CommandType.ContainerControl:
				return false;
			case CommandType.Box:
				return ((JNSAP)this.a[0]).a();
			case CommandType.Gallery:
				return ((JNSBT)this.a[0]).a(A_1);
			}
			return false;
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x000602CC File Offset: 0x0005E4CC
		public void a()
		{
			CommandType commandType = this.a;
			switch (commandType)
			{
			case CommandType.LargeButton:
				break;
			case CommandType.SmallButton:
				using (IEnumerator<JNSD> enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						JNSD jnsd = enumerator.Current;
						JNSE jnse = (JNSE)jnsd;
						jnse.ShowText = false;
					}
					goto IL_ED;
				}
				break;
			default:
			{
				if (commandType != CommandType.Gallery)
				{
					goto IL_ED;
				}
				JNSBT jnsbt = this.a[0] as JNSBT;
				if (jnsbt != null)
				{
					jnsbt.Columns--;
					this.a(jnsbt.a());
					return;
				}
				goto IL_ED;
			}
			}
			int num = this.a.Count / 3 * 3;
			for (int i = 1; i <= num; i++)
			{
				JNSE jnse2 = (JNSE)this.a[this.a.Count - i];
				if (jnse2.SizeStyle == CommandSizeStyle.Large)
				{
					jnse2.SizeStyle = CommandSizeStyle.Small;
				}
				else
				{
					jnse2.ShowText = false;
				}
			}
			IL_ED:
			this.a(true);
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x000603E0 File Offset: 0x0005E5E0
		internal bool a(JNSD A_1)
		{
			int num = 0;
			if (A_1 != null)
			{
				num = this.a.IndexOf(A_1) - 1;
			}
			JNSD jnsd = null;
			int i = num;
			while (i >= 0)
			{
				JNSD jnsd2 = this.a[i];
				if (!(jnsd2.a() is SeparatorCommand))
				{
					if (A_1 == null && jnsd2 is JNSAF)
					{
						return ((JNSAF)jnsd2).MovePrevious(A_1);
					}
					jnsd = jnsd2;
					break;
				}
				else
				{
					i--;
				}
			}
			if (jnsd == null)
			{
				return false;
			}
			if (jnsd is JNSAF)
			{
				return ((JNSAF)jnsd).MovePrevious(null);
			}
			this.a.ActiveInputItem = jnsd;
			return true;
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0006046C File Offset: 0x0005E66C
		internal bool b(JNSD A_1)
		{
			int num = 0;
			if (A_1 != null)
			{
				num = this.a.IndexOf(A_1) + 1;
			}
			JNSD jnsd = null;
			int i = num;
			while (i < this.a.Count)
			{
				JNSD jnsd2 = this.a[i];
				if (!(jnsd2.a() is SeparatorCommand))
				{
					if (A_1 == null && jnsd2 is JNSAF)
					{
						return ((JNSAF)jnsd2).MoveNext(A_1);
					}
					jnsd = jnsd2;
					break;
				}
				else
				{
					i++;
				}
			}
			if (jnsd == null)
			{
				return false;
			}
			if (jnsd is JNSAF)
			{
				return ((JNSAF)jnsd).MoveNext(null);
			}
			this.a.ActiveInputItem = jnsd;
			return true;
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x00060504 File Offset: 0x0005E704
		internal bool c(JNSD A_1)
		{
			int num = 0;
			if (A_1 != null)
			{
				num = this.a.IndexOf(A_1) + 1;
			}
			JNSD jnsd = null;
			for (int i = num; i < this.a.Count; i++)
			{
				JNSD jnsd2 = this.a[i];
				if (!(jnsd2.a() is SeparatorCommand))
				{
					if (A_1 == null)
					{
						if (jnsd2 is JNSAF)
						{
							return ((JNSAF)jnsd2).MoveRight(A_1);
						}
						jnsd = jnsd2;
						break;
					}
					else if (jnsd2.a.X > A_1.a.X)
					{
						if (A_1.d == jnsd2.d)
						{
							jnsd = jnsd2;
							break;
						}
						if (jnsd2.d < A_1.d)
						{
							jnsd = jnsd2;
						}
						else if (jnsd == null || jnsd.d > jnsd2.d)
						{
							jnsd = jnsd2;
						}
					}
				}
			}
			if (jnsd == null)
			{
				return false;
			}
			if (jnsd is JNSAF)
			{
				return ((JNSAF)jnsd).MoveRight(null);
			}
			this.a.ActiveInputItem = jnsd;
			return true;
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x000605F0 File Offset: 0x0005E7F0
		internal bool d(JNSD A_1)
		{
			int num = 0;
			if (A_1 != null)
			{
				num = this.a.IndexOf(A_1) - 1;
			}
			JNSD jnsd = null;
			for (int i = num; i >= 0; i--)
			{
				JNSD jnsd2 = this.a[i];
				if (!(jnsd2.a() is SeparatorCommand))
				{
					if (A_1 == null)
					{
						if (jnsd2 is JNSAF)
						{
							return ((JNSAF)jnsd2).MoveLeft(A_1);
						}
						jnsd = jnsd2;
						break;
					}
					else if (jnsd2.a.X < A_1.a.X)
					{
						if (A_1.d == jnsd2.d)
						{
							jnsd = jnsd2;
							break;
						}
						if (jnsd2.d < A_1.d)
						{
						}
						jnsd = jnsd2;
					}
				}
			}
			if (jnsd == null)
			{
				return false;
			}
			if (jnsd is JNSAF)
			{
				return ((JNSAF)jnsd).MoveLeft(null);
			}
			this.a.ActiveInputItem = jnsd;
			return true;
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x000606B8 File Offset: 0x0005E8B8
		internal bool e(JNSD A_1)
		{
			int num = 0;
			if (A_1 != null)
			{
				num = this.a.IndexOf(A_1) + 1;
			}
			int i = num;
			while (i < this.a.Count)
			{
				JNSD jnsd = this.a[i];
				if (A_1 != null && A_1.d >= jnsd.d)
				{
					break;
				}
				if (!(jnsd.a() is SeparatorCommand))
				{
					if (jnsd is JNSAF && ((JNSAF)jnsd).SelectFirstItem())
					{
						return true;
					}
					this.a.ActiveInputItem = jnsd;
					return true;
				}
				else
				{
					i++;
				}
			}
			return false;
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x00060740 File Offset: 0x0005E940
		internal bool f(JNSD A_1)
		{
			int num;
			if (A_1 != null)
			{
				num = this.a.IndexOf(A_1) - 1;
			}
			else
			{
				num = this.a.Count - 1;
			}
			int i = num;
			while (i >= 0)
			{
				JNSD jnsd = this.a[i];
				if (A_1 != null && A_1.d <= jnsd.d)
				{
					break;
				}
				if (!(jnsd.a() is SeparatorCommand))
				{
					if (jnsd is JNSAF && ((JNSAF)jnsd).SelectLastItem())
					{
						return true;
					}
					this.a.ActiveInputItem = jnsd;
					return true;
				}
				else
				{
					i--;
				}
			}
			return false;
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x000607D0 File Offset: 0x0005E9D0
		public void a(int A_1, int A_2)
		{
			int num = 0;
			int num2 = this.a.Count - this.a.Count % this.a.MaxItemRows;
			for (int i = num2; i < this.a.Count; i++)
			{
				JNSD jnsd = this.a[i];
				num += jnsd.a.Height;
			}
			if (num < A_1)
			{
				A_1 -= (this.a.Count - num2 - 1) * A_2;
				int num3 = (A_1 - num) / (this.a.Count - num2 + 1);
				for (int j = num2; j < this.a.Count; j++)
				{
					JNSD jnsd2 = this.a[j];
					jnsd2.MoveY(jnsd2.a.Y + num3 * (j - num2 + 1));
				}
			}
		}

		// Token: 0x04000718 RID: 1816
		public IList<JNSD> a;

		// Token: 0x04000719 RID: 1817
		private int a;

		// Token: 0x0400071A RID: 1818
		private JNSAG a;

		// Token: 0x0400071B RID: 1819
		public CommandType a;

		// Token: 0x0400071C RID: 1820
		private bool a;

		// Token: 0x0400071D RID: 1821
		private int b;
	}
}
