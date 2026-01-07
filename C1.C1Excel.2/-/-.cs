using System;

namespace \u008C\u0083\u0002
{
	// Token: 0x020000BE RID: 190
	internal class \u008F\u0083\u0002
	{
		// Token: 0x060007BE RID: 1982 RVA: 0x0003A4F0 File Offset: 0x00036CF0
		internal \u008F\u0083\u0002()
		{
			this.\u0082\u0002 = new short[1146];
			this.\u0083\u0002 = new short[122];
			this.\u0084\u0002 = new short[78];
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0003A57C File Offset: 0x00036D7C
		private void \u0094\u0093\u0002()
		{
			this.\u0008\u0002 = 2 * this.\u0004\u0002;
			this.\u000F\u0002[this.\u0011\u0002 - 1] = 0;
			for (int i = 0; i < this.\u0011\u0002 - 1; i++)
			{
				this.\u000F\u0002[i] = 0;
			}
			this.\u001E\u0002 = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[this.\u001F\u0002].\u0002;
			this.\u0080\u0002 = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[this.\u001F\u0002].\u0001;
			this.\u0081\u0002 = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[this.\u001F\u0002].\u0003;
			this.\u001D\u0002 = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[this.\u001F\u0002].\u0004;
			this.\u0019\u0002 = 0;
			this.\u0015\u0002 = 0;
			this.\u001B\u0002 = 0;
			this.\u0016\u0002 = (this.\u001C\u0002 = 2);
			this.\u0018\u0002 = 0;
			this.\u0010\u0002 = 0;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0003A654 File Offset: 0x00036E54
		private void \u0095\u0093\u0002()
		{
			this.\u0086\u0002.\u001A = this.\u0082\u0002;
			this.\u0086\u0002.\u001C = \u0095\u0083\u0002.\u000F;
			this.\u0087\u0002.\u001A = this.\u0083\u0002;
			this.\u0087\u0002.\u001C = \u0095\u0083\u0002.\u0010;
			this.\u0088\u0002.\u001A = this.\u0084\u0002;
			this.\u0088\u0002.\u001C = \u0095\u0083\u0002.\u0011;
			this.\u0096\u0002 = 0;
			this.\u0097\u0002 = 0;
			this.\u0095\u0002 = 8;
			this.\u0096\u0093\u0002();
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0003A6E0 File Offset: 0x00036EE0
		private void \u0096\u0093\u0002()
		{
			for (int i = 0; i < 286; i++)
			{
				this.\u0082\u0002[i * 2] = 0;
			}
			for (int j = 0; j < 30; j++)
			{
				this.\u0083\u0002[j * 2] = 0;
			}
			for (int k = 0; k < 19; k++)
			{
				this.\u0084\u0002[k * 2] = 0;
			}
			this.\u0082\u0002[512] = 1;
			this.\u0092\u0002 = (this.\u0093\u0002 = 0);
			this.\u0090\u0002 = (this.\u0094\u0002 = 0);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0003A768 File Offset: 0x00036F68
		internal void \u0097\u0093\u0002(short[] tree, int k)
		{
			int num = this.\u008A\u0002[k];
			for (int i = k << 1; i <= this.\u008B\u0002; i <<= 1)
			{
				if (i < this.\u008B\u0002 && \u008C\u0083\u0002.\u008F\u0083\u0002.\u0098\u0093\u0002(tree, this.\u008A\u0002[i + 1], this.\u008A\u0002[i], this.\u008D\u0002))
				{
					i++;
				}
				if (\u008C\u0083\u0002.\u008F\u0083\u0002.\u0098\u0093\u0002(tree, num, this.\u008A\u0002[i], this.\u008D\u0002))
				{
					break;
				}
				this.\u008A\u0002[k] = this.\u008A\u0002[i];
				k = i;
			}
			this.\u008A\u0002[k] = num;
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0003A7F4 File Offset: 0x00036FF4
		private static bool \u0098\u0093\u0002(short[] tree, int n, int m, byte[] depth)
		{
			return tree[n * 2] < tree[m * 2] || (tree[n * 2] == tree[m * 2] && depth[n] <= depth[m]);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0003A820 File Offset: 0x00037020
		private void \u0099\u0093\u0002(short[] tree, int max_code)
		{
			int num = -1;
			int num2 = (int)tree[1];
			int num3 = 0;
			int num4 = 7;
			int num5 = 4;
			if (num2 == 0)
			{
				num4 = 138;
				num5 = 3;
			}
			tree[(max_code + 1) * 2 + 1] = -1;
			for (int i = 0; i <= max_code; i++)
			{
				int num6 = num2;
				num2 = (int)tree[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						short[] u0084_u = this.\u0084\u0002;
						int num7 = num6 * 2;
						u0084_u[num7] += (short)num3;
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							short[] u0084_u2 = this.\u0084\u0002;
							int num8 = num6 * 2;
							u0084_u2[num8] += 1;
						}
						short[] u0084_u3 = this.\u0084\u0002;
						int num9 = 32;
						u0084_u3[num9] += 1;
					}
					else if (num3 <= 10)
					{
						short[] u0084_u4 = this.\u0084\u0002;
						int num10 = 34;
						u0084_u4[num10] += 1;
					}
					else
					{
						short[] u0084_u5 = this.\u0084\u0002;
						int num11 = 36;
						u0084_u5[num11] += 1;
					}
					num3 = 0;
					num = num6;
					if (num2 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else if (num6 == num2)
					{
						num4 = 6;
						num5 = 3;
					}
					else
					{
						num4 = 7;
						num5 = 4;
					}
				}
			}
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0003A950 File Offset: 0x00037150
		private int \u009A\u0093\u0002()
		{
			this.\u0099\u0093\u0002(this.\u0082\u0002, this.\u0086\u0002.\u001B);
			this.\u0099\u0093\u0002(this.\u0083\u0002, this.\u0087\u0002.\u001B);
			this.\u0088\u0002.\u008D\u0094\u0002(this);
			int num = 18;
			while (num >= 3 && this.\u0084\u0002[(int)(\u008C\u0083\u0002.\u008D\u0002.\u0015[num] * 2 + 1)] == 0)
			{
				num--;
			}
			this.\u0092\u0002 += 3 * (num + 1) + 5 + 5 + 4;
			return num;
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0003A9D4 File Offset: 0x000371D4
		private void \u009B\u0093\u0002(int lcodes, int dcodes, int blcodes)
		{
			this.\u0002\u0094\u0002(lcodes - 257, 5);
			this.\u0002\u0094\u0002(dcodes - 1, 5);
			this.\u0002\u0094\u0002(blcodes - 4, 4);
			for (int i = 0; i < blcodes; i++)
			{
				this.\u0002\u0094\u0002((int)this.\u0084\u0002[(int)(\u008C\u0083\u0002.\u008D\u0002.\u0015[i] * 2 + 1)], 3);
			}
			this.\u009C\u0093\u0002(this.\u0082\u0002, lcodes - 1);
			this.\u009C\u0093\u0002(this.\u0083\u0002, dcodes - 1);
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0003AA48 File Offset: 0x00037248
		private void \u009C\u0093\u0002(short[] tree, int max_code)
		{
			int num = -1;
			int num2 = (int)tree[1];
			int num3 = 0;
			int num4 = 7;
			int num5 = 4;
			if (num2 == 0)
			{
				num4 = 138;
				num5 = 3;
			}
			for (int i = 0; i <= max_code; i++)
			{
				int num6 = num2;
				num2 = (int)tree[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						do
						{
							this.\u0001\u0094\u0002(num6, this.\u0084\u0002);
						}
						while (--num3 != 0);
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							this.\u0001\u0094\u0002(num6, this.\u0084\u0002);
							num3--;
						}
						this.\u0001\u0094\u0002(16, this.\u0084\u0002);
						this.\u0002\u0094\u0002(num3 - 3, 2);
					}
					else if (num3 <= 10)
					{
						this.\u0001\u0094\u0002(17, this.\u0084\u0002);
						this.\u0002\u0094\u0002(num3 - 3, 3);
					}
					else
					{
						this.\u0001\u0094\u0002(18, this.\u0084\u0002);
						this.\u0002\u0094\u0002(num3 - 11, 7);
					}
					num3 = 0;
					num = num6;
					if (num2 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else if (num6 == num2)
					{
						num4 = 6;
						num5 = 3;
					}
					else
					{
						num4 = 7;
						num5 = 4;
					}
				}
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0003AB58 File Offset: 0x00037358
		private void \u009D\u0093\u0002(byte[] p, int start, int len)
		{
			Array.Copy(p, start, this.\u009F, this.\u0002\u0002, len);
			this.\u0002\u0002 += len;
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0003AB7C File Offset: 0x0003737C
		private void \u009D\u0093\u0002(byte c)
		{
			this.\u009F[this.\u0002\u0002++] = c;
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0003ABA4 File Offset: 0x000373A4
		private void \u009E\u0093\u0002(int w)
		{
			this.\u009D\u0093\u0002((byte)w);
			this.\u009D\u0093\u0002((byte)(w >> 8));
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0003ABB8 File Offset: 0x000373B8
		private void \u009F\u0093\u0002(int b)
		{
			this.\u009D\u0093\u0002((byte)(b >> 8));
			this.\u009D\u0093\u0002((byte)b);
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0003ABCC File Offset: 0x000373CC
		private void \u0001\u0094\u0002(int c, short[] tree)
		{
			this.\u0002\u0094\u0002((int)tree[c * 2] & 65535, (int)tree[c * 2 + 1] & 65535);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0003ABEC File Offset: 0x000373EC
		private void \u0002\u0094\u0002(int value, int length)
		{
			if (this.\u0097\u0002 > 16 - length)
			{
				this.\u0096\u0002 = (short)((ushort)this.\u0096\u0002 | (ushort)(value << this.\u0097\u0002 & 65535));
				this.\u009E\u0093\u0002((int)this.\u0096\u0002);
				this.\u0096\u0002 = (short)(value >> 16 - this.\u0097\u0002);
				this.\u0097\u0002 += length - 16;
				return;
			}
			this.\u0096\u0002 = (short)((ushort)this.\u0096\u0002 | (ushort)(value << this.\u0097\u0002 & 65535));
			this.\u0097\u0002 += length;
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0003AC8C File Offset: 0x0003748C
		private void \u0003\u0094\u0002()
		{
			this.\u0002\u0094\u0002(2, 3);
			this.\u0001\u0094\u0002(256, \u0095\u0083\u0002.\u0008);
			this.\u0007\u0094\u0002();
			if (1 + this.\u0095\u0002 + 10 - this.\u0097\u0002 < 9)
			{
				this.\u0002\u0094\u0002(2, 3);
				this.\u0001\u0094\u0002(256, \u0095\u0083\u0002.\u0008);
				this.\u0007\u0094\u0002();
			}
			this.\u0095\u0002 = 7;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0003ACF4 File Offset: 0x000374F4
		private bool \u0004\u0094\u0002(int dist, int lc)
		{
			this.\u009F[this.\u0091\u0002 + this.\u0090\u0002 * 2] = (byte)(dist >> 8);
			this.\u009F[this.\u0091\u0002 + this.\u0090\u0002 * 2 + 1] = (byte)dist;
			this.\u009F[this.\u008E\u0002 + this.\u0090\u0002] = (byte)lc;
			this.\u0090\u0002++;
			if (dist == 0)
			{
				short[] u0082_u = this.\u0082\u0002;
				int num = lc * 2;
				u0082_u[num] += 1;
			}
			else
			{
				this.\u0094\u0002++;
				dist--;
				short[] u0082_u2 = this.\u0082\u0002;
				int num2 = ((int)\u008C\u0083\u0002.\u008D\u0002.\u0017[lc] + 256 + 1) * 2;
				u0082_u2[num2] += 1;
				short[] u0083_u = this.\u0083\u0002;
				int num3 = \u008C\u0083\u0002.\u008D\u0002.\u008B\u0094\u0002(dist) * 2;
				u0083_u[num3] += 1;
			}
			if ((this.\u0090\u0002 & 8191) == 0 && this.\u001F\u0002 > 2)
			{
				int num4 = this.\u0090\u0002 * 8;
				int num5 = this.\u0019\u0002 - this.\u0015\u0002;
				for (int i = 0; i < 30; i++)
				{
					num4 += (int)this.\u0083\u0002[i * 2] * (int)(5L + (long)\u008C\u0083\u0002.\u008D\u0002.\u0013[i]);
				}
				num4 >>= 3;
				if (this.\u0094\u0002 < this.\u0090\u0002 / 2 && num4 < num5 / 2)
				{
					return true;
				}
			}
			return this.\u0090\u0002 == this.\u008F\u0002 - 1;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0003AE5C File Offset: 0x0003765C
		private void \u0005\u0094\u0002(short[] ltree, short[] dtree)
		{
			int num = 0;
			if (this.\u0090\u0002 != 0)
			{
				do
				{
					int num2 = ((int)this.\u009F[this.\u0091\u0002 + num * 2] << 8 & 65280) | (int)(this.\u009F[this.\u0091\u0002 + num * 2 + 1] & byte.MaxValue);
					int num3 = (int)(this.\u009F[this.\u008E\u0002 + num] & byte.MaxValue);
					num++;
					if (num2 == 0)
					{
						this.\u0001\u0094\u0002(num3, ltree);
					}
					else
					{
						int num4 = (int)\u008C\u0083\u0002.\u008D\u0002.\u0017[num3];
						this.\u0001\u0094\u0002(num4 + 256 + 1, ltree);
						int num5 = \u008C\u0083\u0002.\u008D\u0002.\u0012[num4];
						if (num5 != 0)
						{
							num3 -= \u008C\u0083\u0002.\u008D\u0002.\u0018[num4];
							this.\u0002\u0094\u0002(num3, num5);
						}
						num2--;
						num4 = \u008C\u0083\u0002.\u008D\u0002.\u008B\u0094\u0002(num2);
						this.\u0001\u0094\u0002(num4, dtree);
						num5 = \u008C\u0083\u0002.\u008D\u0002.\u0013[num4];
						if (num5 != 0)
						{
							num2 -= \u008C\u0083\u0002.\u008D\u0002.\u0019[num4];
							this.\u0002\u0094\u0002(num2, num5);
						}
					}
				}
				while (num < this.\u0090\u0002);
			}
			this.\u0001\u0094\u0002(256, ltree);
			this.\u0095\u0002 = (int)ltree[513];
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0003AF64 File Offset: 0x00037764
		private void \u0006\u0094\u0002()
		{
			int i = 0;
			int num = 0;
			int num2 = 0;
			while (i < 7)
			{
				num2 += (int)this.\u0082\u0002[i * 2];
				i++;
			}
			while (i < 128)
			{
				num += (int)this.\u0082\u0002[i * 2];
				i++;
			}
			while (i < 256)
			{
				num2 += (int)this.\u0082\u0002[i * 2];
				i++;
			}
			this.\u009C = ((num2 > num >> 2) ? 0 : 1);
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0003AFD8 File Offset: 0x000377D8
		private void \u0007\u0094\u0002()
		{
			if (this.\u0097\u0002 == 16)
			{
				this.\u009E\u0093\u0002((int)this.\u0096\u0002);
				this.\u0096\u0002 = 0;
				this.\u0097\u0002 = 0;
				return;
			}
			if (this.\u0097\u0002 >= 8)
			{
				this.\u009D\u0093\u0002((byte)this.\u0096\u0002);
				this.\u0096\u0002 = (short)(this.\u0096\u0002 >> 8);
				this.\u0097\u0002 -= 8;
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0003B040 File Offset: 0x00037840
		private void \u0008\u0094\u0002()
		{
			if (this.\u0097\u0002 > 8)
			{
				this.\u009E\u0093\u0002((int)this.\u0096\u0002);
			}
			else if (this.\u0097\u0002 > 0)
			{
				this.\u009D\u0093\u0002((byte)this.\u0096\u0002);
			}
			this.\u0096\u0002 = 0;
			this.\u0097\u0002 = 0;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0003B080 File Offset: 0x00037880
		private void \u000E\u0094\u0002(int buf, int len, bool header)
		{
			this.\u0008\u0094\u0002();
			this.\u0095\u0002 = 8;
			if (header)
			{
				this.\u009E\u0093\u0002((int)((short)len));
				this.\u009E\u0093\u0002((int)((short)(~(short)len)));
			}
			this.\u009D\u0093\u0002(this.\u0007\u0002, buf, len);
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0003B0B4 File Offset: 0x000378B4
		private void \u000F\u0094\u0002(bool eof)
		{
			this.\u0012\u0094\u0002((this.\u0015\u0002 >= 0) ? this.\u0015\u0002 : -1, this.\u0019\u0002 - this.\u0015\u0002, eof);
			this.\u0015\u0002 = this.\u0019\u0002;
			this.\u0099.\u0090\u0094\u0002();
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0003B0F4 File Offset: 0x000378F4
		private int \u0010\u0094\u0002(int flush)
		{
			int num = 65535;
			if (num > this.\u009B - 5)
			{
				num = this.\u009B - 5;
			}
			for (;;)
			{
				if (this.\u001B\u0002 <= 1)
				{
					this.\u0013\u0094\u0002();
					if (this.\u001B\u0002 == 0 && flush == 0)
					{
						break;
					}
					if (this.\u001B\u0002 == 0)
					{
						goto IL_D7;
					}
				}
				this.\u0019\u0002 += this.\u001B\u0002;
				this.\u001B\u0002 = 0;
				int num2 = this.\u0015\u0002 + num;
				if (this.\u0019\u0002 == 0 || this.\u0019\u0002 >= num2)
				{
					this.\u001B\u0002 = this.\u0019\u0002 - num2;
					this.\u0019\u0002 = num2;
					this.\u000F\u0094\u0002(false);
					if (this.\u0099.\u0088 == 0)
					{
						return 0;
					}
				}
				if (this.\u0019\u0002 - this.\u0015\u0002 >= this.\u0004\u0002 - 262)
				{
					this.\u000F\u0094\u0002(false);
					if (this.\u0099.\u0088 == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			IL_D7:
			this.\u000F\u0094\u0002(flush == 4);
			if (this.\u0099.\u0088 == 0)
			{
				if (flush != 4)
				{
					return 0;
				}
				return 2;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0003B200 File Offset: 0x00037A00
		private void \u0011\u0094\u0002(int buf, int stored_len, bool eof)
		{
			this.\u0002\u0094\u0002(eof ? 1 : 0, 3);
			this.\u000E\u0094\u0002(buf, stored_len, true);
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0003B21C File Offset: 0x00037A1C
		private void \u0012\u0094\u0002(int buf, int stored_len, bool eof)
		{
			int num = 0;
			int num2;
			int num3;
			if (this.\u001F\u0002 > 0)
			{
				if (this.\u009C == 2)
				{
					this.\u0006\u0094\u0002();
				}
				this.\u0086\u0002.\u008D\u0094\u0002(this);
				this.\u0087\u0002.\u008D\u0094\u0002(this);
				num = this.\u009A\u0093\u0002();
				num2 = this.\u0092\u0002 + 3 + 7 >> 3;
				num3 = this.\u0093\u0002 + 3 + 7 >> 3;
				if (num3 <= num2)
				{
					num2 = num3;
				}
			}
			else
			{
				num3 = (num2 = stored_len + 5);
			}
			if (stored_len + 4 <= num2 && buf != -1)
			{
				this.\u0011\u0094\u0002(buf, stored_len, eof);
			}
			else if (num3 == num2)
			{
				this.\u0002\u0094\u0002(2 + (eof ? 1 : 0), 3);
				this.\u0005\u0094\u0002(\u0095\u0083\u0002.\u0008, \u0095\u0083\u0002.\u000E);
			}
			else
			{
				this.\u0002\u0094\u0002(4 + (eof ? 1 : 0), 3);
				this.\u009B\u0093\u0002(this.\u0086\u0002.\u001B + 1, this.\u0087\u0002.\u001B + 1, num + 1);
				this.\u0005\u0094\u0002(this.\u0082\u0002, this.\u0083\u0002);
			}
			this.\u0096\u0093\u0002();
			if (eof)
			{
				this.\u0008\u0094\u0002();
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0003B31C File Offset: 0x00037B1C
		private void \u0013\u0094\u0002()
		{
			for (;;)
			{
				int num = this.\u0008\u0002 - this.\u001B\u0002 - this.\u0019\u0002;
				int num2;
				if (num == 0 && this.\u0019\u0002 == 0 && this.\u001B\u0002 == 0)
				{
					num = this.\u0004\u0002;
				}
				else if (num == -1)
				{
					num--;
				}
				else if (this.\u0019\u0002 >= this.\u0004\u0002 + this.\u0004\u0002 - 262)
				{
					Array.Copy(this.\u0007\u0002, this.\u0004\u0002, this.\u0007\u0002, 0, this.\u0004\u0002);
					this.\u001A\u0002 -= this.\u0004\u0002;
					this.\u0019\u0002 -= this.\u0004\u0002;
					this.\u0015\u0002 -= this.\u0004\u0002;
					num2 = this.\u0011\u0002;
					int num3 = num2;
					do
					{
						int num4 = (int)this.\u000F\u0002[--num3] & 65535;
						this.\u000F\u0002[num3] = ((num4 >= this.\u0004\u0002) ? ((short)(num4 - this.\u0004\u0002)) : 0);
					}
					while (--num2 != 0);
					num2 = this.\u0004\u0002;
					num3 = num2;
					do
					{
						int num4 = (int)this.\u000E\u0002[--num3] & 65535;
						this.\u000E\u0002[num3] = ((num4 >= this.\u0004\u0002) ? ((short)(num4 - this.\u0004\u0002)) : 0);
					}
					while (--num2 != 0);
					num += this.\u0004\u0002;
				}
				if (this.\u0099.\u0083 == 0)
				{
					break;
				}
				num2 = this.\u0099.\u0091\u0094\u0002(this.\u0007\u0002, this.\u0019\u0002 + this.\u001B\u0002, num);
				this.\u001B\u0002 += num2;
				if (this.\u001B\u0002 >= 3)
				{
					this.\u0010\u0002 = (int)(this.\u0007\u0002[this.\u0019\u0002] & byte.MaxValue);
					this.\u0010\u0002 = ((this.\u0010\u0002 << this.\u0014\u0002 ^ (int)(this.\u0007\u0002[this.\u0019\u0002 + 1] & byte.MaxValue)) & this.\u0013\u0002);
				}
				if (this.\u001B\u0002 >= 262 || this.\u0099.\u0083 == 0)
				{
					return;
				}
			}
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0003B518 File Offset: 0x00037D18
		private int \u0014\u0094\u0002(int flush)
		{
			int num = 0;
			for (;;)
			{
				if (this.\u001B\u0002 < 262)
				{
					this.\u0013\u0094\u0002();
					if (this.\u001B\u0002 < 262 && flush == 0)
					{
						break;
					}
					if (this.\u001B\u0002 == 0)
					{
						goto IL_2C0;
					}
				}
				if (this.\u001B\u0002 >= 3)
				{
					this.\u0010\u0002 = ((this.\u0010\u0002 << this.\u0014\u0002 ^ (int)(this.\u0007\u0002[this.\u0019\u0002 + 2] & byte.MaxValue)) & this.\u0013\u0002);
					num = ((int)this.\u000F\u0002[this.\u0010\u0002] & 65535);
					this.\u000E\u0002[this.\u0019\u0002 & this.\u0006\u0002] = this.\u000F\u0002[this.\u0010\u0002];
					this.\u000F\u0002[this.\u0010\u0002] = (short)this.\u0019\u0002;
				}
				if ((long)num != 0L && this.\u0019\u0002 - num <= this.\u0004\u0002 - 262 && this.\u007F\u0002 != 2)
				{
					this.\u0016\u0002 = this.\u0016\u0094\u0002(num);
				}
				bool flag;
				if (this.\u0016\u0002 >= 3)
				{
					flag = this.\u0004\u0094\u0002(this.\u0019\u0002 - this.\u001A\u0002, this.\u0016\u0002 - 3);
					this.\u001B\u0002 -= this.\u0016\u0002;
					if (this.\u0016\u0002 <= this.\u001E\u0002 && this.\u001B\u0002 >= 3)
					{
						this.\u0016\u0002--;
						do
						{
							this.\u0019\u0002++;
							this.\u0010\u0002 = ((this.\u0010\u0002 << this.\u0014\u0002 ^ (int)(this.\u0007\u0002[this.\u0019\u0002 + 2] & byte.MaxValue)) & this.\u0013\u0002);
							num = ((int)this.\u000F\u0002[this.\u0010\u0002] & 65535);
							this.\u000E\u0002[this.\u0019\u0002 & this.\u0006\u0002] = this.\u000F\u0002[this.\u0010\u0002];
							this.\u000F\u0002[this.\u0010\u0002] = (short)this.\u0019\u0002;
						}
						while (--this.\u0016\u0002 != 0);
						this.\u0019\u0002++;
					}
					else
					{
						this.\u0019\u0002 += this.\u0016\u0002;
						this.\u0016\u0002 = 0;
						this.\u0010\u0002 = (int)(this.\u0007\u0002[this.\u0019\u0002] & byte.MaxValue);
						this.\u0010\u0002 = ((this.\u0010\u0002 << this.\u0014\u0002 ^ (int)(this.\u0007\u0002[this.\u0019\u0002 + 1] & byte.MaxValue)) & this.\u0013\u0002);
					}
				}
				else
				{
					flag = this.\u0004\u0094\u0002(0, (int)(this.\u0007\u0002[this.\u0019\u0002] & byte.MaxValue));
					this.\u001B\u0002--;
					this.\u0019\u0002++;
				}
				if (flag)
				{
					this.\u000F\u0094\u0002(false);
					if (this.\u0099.\u0088 == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			IL_2C0:
			this.\u000F\u0094\u0002(flush == 4);
			if (this.\u0099.\u0088 == 0)
			{
				if (flush == 4)
				{
					return 2;
				}
				return 0;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0003B80C File Offset: 0x0003800C
		private int \u0015\u0094\u0002(int flush)
		{
			int num = 0;
			for (;;)
			{
				if (this.\u001B\u0002 < 262)
				{
					this.\u0013\u0094\u0002();
					if (this.\u001B\u0002 < 262 && flush == 0)
					{
						break;
					}
					if (this.\u001B\u0002 == 0)
					{
						goto IL_31F;
					}
				}
				if (this.\u001B\u0002 >= 3)
				{
					this.\u0010\u0002 = ((this.\u0010\u0002 << this.\u0014\u0002 ^ (int)(this.\u0007\u0002[this.\u0019\u0002 + 2] & byte.MaxValue)) & this.\u0013\u0002);
					num = ((int)this.\u000F\u0002[this.\u0010\u0002] & 65535);
					this.\u000E\u0002[this.\u0019\u0002 & this.\u0006\u0002] = this.\u000F\u0002[this.\u0010\u0002];
					this.\u000F\u0002[this.\u0010\u0002] = (short)this.\u0019\u0002;
				}
				this.\u001C\u0002 = this.\u0016\u0002;
				this.\u0017\u0002 = this.\u001A\u0002;
				this.\u0016\u0002 = 2;
				if (num != 0 && this.\u001C\u0002 < this.\u001E\u0002 && this.\u0019\u0002 - num <= this.\u0004\u0002 - 262)
				{
					if (this.\u007F\u0002 != 2)
					{
						this.\u0016\u0002 = this.\u0016\u0094\u0002(num);
					}
					if (this.\u0016\u0002 <= 5 && (this.\u007F\u0002 == 1 || (this.\u0016\u0002 == 3 && this.\u0019\u0002 - this.\u001A\u0002 > 4096)))
					{
						this.\u0016\u0002 = 2;
					}
				}
				if (this.\u001C\u0002 >= 3 && this.\u0016\u0002 <= this.\u001C\u0002)
				{
					int num2 = this.\u0019\u0002 + this.\u001B\u0002 - 3;
					bool flag = this.\u0004\u0094\u0002(this.\u0019\u0002 - 1 - this.\u0017\u0002, this.\u001C\u0002 - 3);
					this.\u001B\u0002 -= this.\u001C\u0002 - 1;
					this.\u001C\u0002 -= 2;
					do
					{
						if (++this.\u0019\u0002 <= num2)
						{
							this.\u0010\u0002 = ((this.\u0010\u0002 << this.\u0014\u0002 ^ (int)(this.\u0007\u0002[this.\u0019\u0002 + 2] & byte.MaxValue)) & this.\u0013\u0002);
							num = ((int)this.\u000F\u0002[this.\u0010\u0002] & 65535);
							this.\u000E\u0002[this.\u0019\u0002 & this.\u0006\u0002] = this.\u000F\u0002[this.\u0010\u0002];
							this.\u000F\u0002[this.\u0010\u0002] = (short)this.\u0019\u0002;
						}
					}
					while (--this.\u001C\u0002 != 0);
					this.\u0018\u0002 = 0;
					this.\u0016\u0002 = 2;
					this.\u0019\u0002++;
					if (flag)
					{
						this.\u000F\u0094\u0002(false);
						if (this.\u0099.\u0088 == 0)
						{
							return 0;
						}
					}
				}
				else if (this.\u0018\u0002 != 0)
				{
					bool flag = this.\u0004\u0094\u0002(0, (int)(this.\u0007\u0002[this.\u0019\u0002 - 1] & byte.MaxValue));
					if (flag)
					{
						this.\u000F\u0094\u0002(false);
					}
					this.\u0019\u0002++;
					this.\u001B\u0002--;
					if (this.\u0099.\u0088 == 0)
					{
						return 0;
					}
				}
				else
				{
					this.\u0018\u0002 = 1;
					this.\u0019\u0002++;
					this.\u001B\u0002--;
				}
			}
			return 0;
			IL_31F:
			if (this.\u0018\u0002 != 0)
			{
				bool flag = this.\u0004\u0094\u0002(0, (int)(this.\u0007\u0002[this.\u0019\u0002 - 1] & byte.MaxValue));
				this.\u0018\u0002 = 0;
			}
			this.\u000F\u0094\u0002(flush == 4);
			if (this.\u0099.\u0088 == 0)
			{
				if (flush == 4)
				{
					return 2;
				}
				return 0;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0003BB8C File Offset: 0x0003838C
		private int \u0016\u0094\u0002(int cur_match)
		{
			int num = this.\u001D\u0002;
			int num2 = this.\u0019\u0002;
			int num3 = this.\u001C\u0002;
			int num4 = (this.\u0019\u0002 > this.\u0004\u0002 - 262) ? (this.\u0019\u0002 - (this.\u0004\u0002 - 262)) : 0;
			int num5 = this.\u0081\u0002;
			int u0006_u = this.\u0006\u0002;
			int num6 = this.\u0019\u0002 + 258;
			byte b = this.\u0007\u0002[num2 + num3 - 1];
			byte b2 = this.\u0007\u0002[num2 + num3];
			if (this.\u001C\u0002 >= this.\u0080\u0002)
			{
				num >>= 2;
			}
			if (num5 > this.\u001B\u0002)
			{
				num5 = this.\u001B\u0002;
			}
			do
			{
				int num7 = cur_match;
				if (this.\u0007\u0002[num7 + num3] == b2 && this.\u0007\u0002[num7 + num3 - 1] == b && this.\u0007\u0002[num7] == this.\u0007\u0002[num2] && this.\u0007\u0002[++num7] == this.\u0007\u0002[num2 + 1])
				{
					num2 += 2;
					num7++;
					while (this.\u0007\u0002[++num2] == this.\u0007\u0002[++num7] && this.\u0007\u0002[++num2] == this.\u0007\u0002[++num7] && this.\u0007\u0002[++num2] == this.\u0007\u0002[++num7] && this.\u0007\u0002[++num2] == this.\u0007\u0002[++num7] && this.\u0007\u0002[++num2] == this.\u0007\u0002[++num7] && this.\u0007\u0002[++num2] == this.\u0007\u0002[++num7] && this.\u0007\u0002[++num2] == this.\u0007\u0002[++num7] && this.\u0007\u0002[++num2] == this.\u0007\u0002[++num7] && num2 < num6)
					{
					}
					int num8 = 258 - (num6 - num2);
					num2 = num6 - 258;
					if (num8 > num3)
					{
						this.\u001A\u0002 = cur_match;
						num3 = num8;
						if (num8 >= num5)
						{
							break;
						}
						b = this.\u0007\u0002[num2 + num3 - 1];
						b2 = this.\u0007\u0002[num2 + num3];
					}
				}
			}
			while ((cur_match = ((int)this.\u000E\u0002[cur_match & u0006_u] & 65535)) > num4 && --num != 0);
			if (num3 <= this.\u001B\u0002)
			{
				return num3;
			}
			return this.\u001B\u0002;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0003BDF4 File Offset: 0x000385F4
		internal int \u0017\u0094\u0002(\u0096\u0083\u0002 strm, int level, int bits)
		{
			return this.\u0018\u0094\u0002(strm, level, 8, bits, 8, 0);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0003BE04 File Offset: 0x00038604
		private int \u0018\u0094\u0002(\u0096\u0083\u0002 strm, int level, int method, int windowBits, int memLevel, int strategy)
		{
			int u0003_u = 0;
			strm.\u008A = null;
			if (level < 0)
			{
				level = 6;
			}
			if (windowBits < 0)
			{
				u0003_u = 1;
				windowBits = -windowBits;
			}
			if (memLevel < 1 || memLevel > 9 || method != 8 || windowBits < 8 || windowBits > 15 || level < 0 || level > 9 || strategy < 0 || strategy > 2)
			{
				return -2;
			}
			strm.\u001D = this;
			this.\u0003\u0002 = u0003_u;
			this.\u0005\u0002 = windowBits;
			this.\u0004\u0002 = 1 << this.\u0005\u0002;
			this.\u0006\u0002 = this.\u0004\u0002 - 1;
			this.\u0012\u0002 = memLevel + 7;
			this.\u0011\u0002 = 1 << this.\u0012\u0002;
			this.\u0013\u0002 = this.\u0011\u0002 - 1;
			this.\u0014\u0002 = (this.\u0012\u0002 + 3 - 1) / 3;
			this.\u0007\u0002 = new byte[this.\u0004\u0002 * 2];
			this.\u000E\u0002 = new short[this.\u0004\u0002];
			this.\u000F\u0002 = new short[this.\u0011\u0002];
			this.\u008F\u0002 = 1 << memLevel + 6;
			this.\u009F = new byte[this.\u008F\u0002 * 4];
			this.\u009B = this.\u008F\u0002 * 4;
			this.\u0091\u0002 = this.\u008F\u0002 / 2;
			this.\u008E\u0002 = 3 * this.\u008F\u0002;
			this.\u001F\u0002 = level;
			this.\u007F\u0002 = strategy;
			this.\u009D = (byte)method;
			return this.\u0019\u0094\u0002(strm);
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0003BF6C File Offset: 0x0003876C
		private int \u0019\u0094\u0002(\u0096\u0083\u0002 strm)
		{
			strm.\u0084 = (strm.\u0089 = 0L);
			strm.\u008A = null;
			strm.\u001F = 2;
			this.\u0002\u0002 = 0;
			this.\u0001\u0002 = 0;
			if (this.\u0003\u0002 < 0)
			{
				this.\u0003\u0002 = 0;
			}
			this.\u009A = ((this.\u0003\u0002 != 0) ? 113 : 42);
			strm.\u008B = strm.\u007F.\u0092\u0093\u0002(0L, null, 0, 0);
			this.\u009E = 0;
			this.\u0095\u0093\u0002();
			this.\u0094\u0093\u0002();
			return 0;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0003BFF4 File Offset: 0x000387F4
		internal int \u001A\u0094\u0002()
		{
			if (this.\u009A != 42 && this.\u009A != 113 && this.\u009A != 666)
			{
				return -2;
			}
			this.\u009F = null;
			this.\u000F\u0002 = null;
			this.\u000E\u0002 = null;
			this.\u0007\u0002 = null;
			if (this.\u009A != 113)
			{
				return 0;
			}
			return -3;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0003C050 File Offset: 0x00038850
		internal int \u001B\u0094\u0002(\u0096\u0083\u0002 strm, int _level, int _strategy)
		{
			int result = 0;
			if (_level < 0)
			{
				_level = 6;
			}
			if (_level < 0 || _level > 9 || _strategy < 0 || _strategy > 2)
			{
				return -2;
			}
			if (\u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[this.\u001F\u0002].\u0005 != \u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[_level].\u0005 && strm.\u0084 != 0L)
			{
				result = strm.\u008F\u0083\u0002(1);
			}
			if (this.\u001F\u0002 != _level)
			{
				this.\u001F\u0002 = _level;
				this.\u001E\u0002 = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[this.\u001F\u0002].\u0002;
				this.\u0080\u0002 = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[this.\u001F\u0002].\u0001;
				this.\u0081\u0002 = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[this.\u001F\u0002].\u0003;
				this.\u001D\u0002 = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[this.\u001F\u0002].\u0004;
			}
			this.\u007F\u0002 = _strategy;
			return result;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0003C120 File Offset: 0x00038920
		internal int \u001C\u0094\u0002(\u0096\u0083\u0002 strm, byte[] dictionary, int dictLength)
		{
			int num = dictLength;
			int sourceIndex = 0;
			if (dictionary == null || this.\u009A != 42)
			{
				return -2;
			}
			strm.\u008B = strm.\u007F.\u0092\u0093\u0002(strm.\u008B, dictionary, 0, dictLength);
			if (num < 3)
			{
				return 0;
			}
			if (num > this.\u0004\u0002 - 262)
			{
				num = this.\u0004\u0002 - 262;
				sourceIndex = dictLength - num;
			}
			Array.Copy(dictionary, sourceIndex, this.\u0007\u0002, 0, num);
			this.\u0019\u0002 = num;
			this.\u0015\u0002 = num;
			this.\u0010\u0002 = (int)(this.\u0007\u0002[0] & byte.MaxValue);
			this.\u0010\u0002 = ((this.\u0010\u0002 << this.\u0014\u0002 ^ (int)(this.\u0007\u0002[1] & byte.MaxValue)) & this.\u0013\u0002);
			for (int i = 0; i <= num - 3; i++)
			{
				this.\u0010\u0002 = ((this.\u0010\u0002 << this.\u0014\u0002 ^ (int)(this.\u0007\u0002[i + 2] & byte.MaxValue)) & this.\u0013\u0002);
				this.\u000E\u0002[i & this.\u0006\u0002] = this.\u000F\u0002[this.\u0010\u0002];
				this.\u000F\u0002[this.\u0010\u0002] = (short)i;
			}
			return 0;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0003C248 File Offset: 0x00038A48
		internal int \u008F\u0083\u0002(\u0096\u0083\u0002 strm, int flush)
		{
			if (flush > 4 || flush < 0)
			{
				return -2;
			}
			if (strm.\u0086 == null || (strm.\u0081 == null && strm.\u0083 != 0) || (this.\u009A == 666 && flush != 4))
			{
				strm.\u008A = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0098[4];
				return -2;
			}
			if (strm.\u0088 == 0)
			{
				strm.\u008A = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0098[7];
				return -5;
			}
			this.\u0099 = strm;
			int u009E = this.\u009E;
			this.\u009E = flush;
			if (this.\u009A == 42)
			{
				int num = 8 + (this.\u0005\u0002 - 8 << 4) << 8;
				int num2 = (this.\u001F\u0002 - 1 & 255) >> 1;
				if (num2 > 3)
				{
					num2 = 3;
				}
				num |= num2 << 6;
				if (this.\u0019\u0002 != 0)
				{
					num |= 32;
				}
				num += 31 - num % 31;
				this.\u009A = 113;
				this.\u009F\u0093\u0002(num);
				if (this.\u0019\u0002 != 0)
				{
					this.\u009F\u0093\u0002((int)(strm.\u008B >> 16));
					this.\u009F\u0093\u0002((int)(strm.\u008B & 65535L));
				}
				strm.\u008B = strm.\u007F.\u0092\u0093\u0002(0L, null, 0, 0);
			}
			if (this.\u0002\u0002 != 0)
			{
				strm.\u0090\u0094\u0002();
				if (strm.\u0088 == 0)
				{
					this.\u009E = -1;
					return 0;
				}
			}
			else if (strm.\u0083 == 0 && flush <= u009E && flush != 4)
			{
				return 1;
			}
			if (this.\u009A == 666 && strm.\u0083 != 0)
			{
				strm.\u008A = \u008C\u0083\u0002.\u008F\u0083\u0002.\u0098[7];
				return -5;
			}
			if (strm.\u0083 != 0 || this.\u001B\u0002 != 0 || (flush != 0 && this.\u009A != 666))
			{
				int num3 = -1;
				switch (\u008C\u0083\u0002.\u008F\u0083\u0002.\u0097[this.\u001F\u0002].\u0005)
				{
				case 0:
					num3 = this.\u0010\u0094\u0002(flush);
					break;
				case 1:
					num3 = this.\u0014\u0094\u0002(flush);
					break;
				case 2:
					num3 = this.\u0015\u0094\u0002(flush);
					break;
				}
				if (num3 == 2 || num3 == 3)
				{
					this.\u009A = 666;
				}
				if (num3 == 0 || num3 == 2)
				{
					if (strm.\u0088 == 0)
					{
						this.\u009E = -1;
					}
					return 0;
				}
				if (num3 == 1)
				{
					if (flush == 1)
					{
						this.\u0003\u0094\u0002();
					}
					else
					{
						this.\u0011\u0094\u0002(0, 0, false);
						if (flush == 3)
						{
							for (int i = 0; i < this.\u0011\u0002; i++)
							{
								this.\u000F\u0002[i] = 0;
							}
						}
					}
					strm.\u0090\u0094\u0002();
					if (strm.\u0088 == 0)
					{
						this.\u009E = -1;
						return 0;
					}
				}
			}
			if (flush != 4)
			{
				return 0;
			}
			if (this.\u0003\u0002 != 0)
			{
				return 1;
			}
			this.\u009F\u0093\u0002((int)(strm.\u008B >> 16));
			this.\u009F\u0093\u0002((int)(strm.\u008B & 65535L));
			strm.\u0090\u0094\u0002();
			this.\u0003\u0002 = -1;
			if (this.\u0002\u0002 == 0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x040006A8 RID: 1704
		private const int \u0001 = 9;

		// Token: 0x040006A9 RID: 1705
		private const int \u0002 = 15;

		// Token: 0x040006AA RID: 1706
		private const int \u0003 = 8;

		// Token: 0x040006AB RID: 1707
		private const int \u0004 = 0;

		// Token: 0x040006AC RID: 1708
		private const int \u0005 = 1;

		// Token: 0x040006AD RID: 1709
		private const int \u0006 = 2;

		// Token: 0x040006AE RID: 1710
		private const int \u0007 = 0;

		// Token: 0x040006AF RID: 1711
		private const int \u0008 = 1;

		// Token: 0x040006B0 RID: 1712
		private const int \u000E = 2;

		// Token: 0x040006B1 RID: 1713
		private const int \u000F = 3;

		// Token: 0x040006B2 RID: 1714
		private const int \u0010 = 32;

		// Token: 0x040006B3 RID: 1715
		private const int \u0011 = 1;

		// Token: 0x040006B4 RID: 1716
		private const int \u0012 = 2;

		// Token: 0x040006B5 RID: 1717
		private const int \u0013 = 0;

		// Token: 0x040006B6 RID: 1718
		private const int \u0014 = 0;

		// Token: 0x040006B7 RID: 1719
		private const int \u0015 = 1;

		// Token: 0x040006B8 RID: 1720
		private const int \u0016 = 3;

		// Token: 0x040006B9 RID: 1721
		private const int \u0017 = 4;

		// Token: 0x040006BA RID: 1722
		private const int \u0018 = 0;

		// Token: 0x040006BB RID: 1723
		private const int \u0019 = 1;

		// Token: 0x040006BC RID: 1724
		private const int \u001A = 2;

		// Token: 0x040006BD RID: 1725
		private const int \u001B = -2;

		// Token: 0x040006BE RID: 1726
		private const int \u001C = -3;

		// Token: 0x040006BF RID: 1727
		private const int \u001D = -5;

		// Token: 0x040006C0 RID: 1728
		private const int \u001E = 42;

		// Token: 0x040006C1 RID: 1729
		private const int \u001F = 113;

		// Token: 0x040006C2 RID: 1730
		private const int \u007F = 666;

		// Token: 0x040006C3 RID: 1731
		internal const int \u0080 = 8;

		// Token: 0x040006C4 RID: 1732
		private const int \u0081 = 0;

		// Token: 0x040006C5 RID: 1733
		private const int \u0082 = 1;

		// Token: 0x040006C6 RID: 1734
		private const int \u0083 = 2;

		// Token: 0x040006C7 RID: 1735
		private const int \u0084 = 0;

		// Token: 0x040006C8 RID: 1736
		private const int \u0086 = 1;

		// Token: 0x040006C9 RID: 1737
		private const int \u0087 = 2;

		// Token: 0x040006CA RID: 1738
		private const int \u0088 = 16;

		// Token: 0x040006CB RID: 1739
		private const int \u0089 = 16;

		// Token: 0x040006CC RID: 1740
		private const int \u008A = 17;

		// Token: 0x040006CD RID: 1741
		private const int \u008B = 18;

		// Token: 0x040006CE RID: 1742
		private const int \u008C = 3;

		// Token: 0x040006CF RID: 1743
		private const int \u008D = 258;

		// Token: 0x040006D0 RID: 1744
		private const int \u008E = 262;

		// Token: 0x040006D1 RID: 1745
		private const int \u008F = 15;

		// Token: 0x040006D2 RID: 1746
		private const int \u0090 = 30;

		// Token: 0x040006D3 RID: 1747
		private const int \u0091 = 19;

		// Token: 0x040006D4 RID: 1748
		private const int \u0092 = 29;

		// Token: 0x040006D5 RID: 1749
		private const int \u0093 = 256;

		// Token: 0x040006D6 RID: 1750
		private const int \u0094 = 286;

		// Token: 0x040006D7 RID: 1751
		private const int \u0095 = 573;

		// Token: 0x040006D8 RID: 1752
		private const int \u0096 = 256;

		// Token: 0x040006D9 RID: 1753
		private static \u008F\u0083\u0002.\u0090\u0083\u0002[] \u0097 = new \u008F\u0083\u0002.\u0090\u0083\u0002[]
		{
			new \u008F\u0083\u0002.\u0090\u0083\u0002(0, 0, 0, 0, 0),
			new \u008F\u0083\u0002.\u0090\u0083\u0002(4, 4, 8, 4, 1),
			new \u008F\u0083\u0002.\u0090\u0083\u0002(4, 5, 16, 8, 1),
			new \u008F\u0083\u0002.\u0090\u0083\u0002(4, 6, 32, 32, 1),
			new \u008F\u0083\u0002.\u0090\u0083\u0002(4, 4, 16, 16, 2),
			new \u008F\u0083\u0002.\u0090\u0083\u0002(8, 16, 32, 32, 2),
			new \u008F\u0083\u0002.\u0090\u0083\u0002(8, 16, 128, 128, 2),
			new \u008F\u0083\u0002.\u0090\u0083\u0002(8, 32, 128, 256, 2),
			new \u008F\u0083\u0002.\u0090\u0083\u0002(32, 128, 258, 1024, 2),
			new \u008F\u0083\u0002.\u0090\u0083\u0002(32, 258, 258, 4096, 2)
		};

		// Token: 0x040006DA RID: 1754
		private static string[] \u0098 = new string[]
		{
			"need dictionary",
			"stream end",
			string.Empty,
			"file error",
			"stream error",
			"data error",
			"insufficient memory",
			"buffer error",
			"incompatible version",
			string.Empty
		};

		// Token: 0x040006DB RID: 1755
		private \u0096\u0083\u0002 \u0099;

		// Token: 0x040006DC RID: 1756
		private int \u009A;

		// Token: 0x040006DD RID: 1757
		private int \u009B;

		// Token: 0x040006DE RID: 1758
		private byte \u009C;

		// Token: 0x040006DF RID: 1759
		private byte \u009D;

		// Token: 0x040006E0 RID: 1760
		private int \u009E;

		// Token: 0x040006E1 RID: 1761
		internal byte[] \u009F;

		// Token: 0x040006E2 RID: 1762
		internal int \u0001\u0002;

		// Token: 0x040006E3 RID: 1763
		internal int \u0002\u0002;

		// Token: 0x040006E4 RID: 1764
		internal int \u0003\u0002;

		// Token: 0x040006E5 RID: 1765
		private int \u0004\u0002;

		// Token: 0x040006E6 RID: 1766
		private int \u0005\u0002;

		// Token: 0x040006E7 RID: 1767
		private int \u0006\u0002;

		// Token: 0x040006E8 RID: 1768
		private byte[] \u0007\u0002;

		// Token: 0x040006E9 RID: 1769
		private int \u0008\u0002;

		// Token: 0x040006EA RID: 1770
		private short[] \u000E\u0002;

		// Token: 0x040006EB RID: 1771
		private short[] \u000F\u0002;

		// Token: 0x040006EC RID: 1772
		private int \u0010\u0002;

		// Token: 0x040006ED RID: 1773
		private int \u0011\u0002;

		// Token: 0x040006EE RID: 1774
		private int \u0012\u0002;

		// Token: 0x040006EF RID: 1775
		private int \u0013\u0002;

		// Token: 0x040006F0 RID: 1776
		private int \u0014\u0002;

		// Token: 0x040006F1 RID: 1777
		private int \u0015\u0002;

		// Token: 0x040006F2 RID: 1778
		private int \u0016\u0002;

		// Token: 0x040006F3 RID: 1779
		private int \u0017\u0002;

		// Token: 0x040006F4 RID: 1780
		private int \u0018\u0002;

		// Token: 0x040006F5 RID: 1781
		private int \u0019\u0002;

		// Token: 0x040006F6 RID: 1782
		private int \u001A\u0002;

		// Token: 0x040006F7 RID: 1783
		private int \u001B\u0002;

		// Token: 0x040006F8 RID: 1784
		private int \u001C\u0002;

		// Token: 0x040006F9 RID: 1785
		private int \u001D\u0002;

		// Token: 0x040006FA RID: 1786
		private int \u001E\u0002;

		// Token: 0x040006FB RID: 1787
		private int \u001F\u0002;

		// Token: 0x040006FC RID: 1788
		private int \u007F\u0002;

		// Token: 0x040006FD RID: 1789
		private int \u0080\u0002;

		// Token: 0x040006FE RID: 1790
		private int \u0081\u0002;

		// Token: 0x040006FF RID: 1791
		private short[] \u0082\u0002;

		// Token: 0x04000700 RID: 1792
		private short[] \u0083\u0002;

		// Token: 0x04000701 RID: 1793
		private short[] \u0084\u0002;

		// Token: 0x04000702 RID: 1794
		private \u008D\u0002 \u0086\u0002 = new \u008D\u0002();

		// Token: 0x04000703 RID: 1795
		private \u008D\u0002 \u0087\u0002 = new \u008D\u0002();

		// Token: 0x04000704 RID: 1796
		private \u008D\u0002 \u0088\u0002 = new \u008D\u0002();

		// Token: 0x04000705 RID: 1797
		internal short[] \u0089\u0002 = new short[16];

		// Token: 0x04000706 RID: 1798
		internal int[] \u008A\u0002 = new int[573];

		// Token: 0x04000707 RID: 1799
		internal int \u008B\u0002;

		// Token: 0x04000708 RID: 1800
		internal int \u008C\u0002;

		// Token: 0x04000709 RID: 1801
		internal byte[] \u008D\u0002 = new byte[573];

		// Token: 0x0400070A RID: 1802
		private int \u008E\u0002;

		// Token: 0x0400070B RID: 1803
		private int \u008F\u0002;

		// Token: 0x0400070C RID: 1804
		private int \u0090\u0002;

		// Token: 0x0400070D RID: 1805
		private int \u0091\u0002;

		// Token: 0x0400070E RID: 1806
		internal int \u0092\u0002;

		// Token: 0x0400070F RID: 1807
		internal int \u0093\u0002;

		// Token: 0x04000710 RID: 1808
		private int \u0094\u0002;

		// Token: 0x04000711 RID: 1809
		private int \u0095\u0002;

		// Token: 0x04000712 RID: 1810
		private short \u0096\u0002;

		// Token: 0x04000713 RID: 1811
		private int \u0097\u0002;

		// Token: 0x020000BF RID: 191
		private class \u0090\u0083\u0002
		{
			// Token: 0x060007E5 RID: 2021 RVA: 0x0003C628 File Offset: 0x00038E28
			internal \u0090\u0083\u0002(int good_length, int max_lazy, int nice_length, int max_chain, int func)
			{
				this.\u0001 = good_length;
				this.\u0002 = max_lazy;
				this.\u0003 = nice_length;
				this.\u0004 = max_chain;
				this.\u0005 = func;
			}

			// Token: 0x04000714 RID: 1812
			internal int \u0001;

			// Token: 0x04000715 RID: 1813
			internal int \u0002;

			// Token: 0x04000716 RID: 1814
			internal int \u0003;

			// Token: 0x04000717 RID: 1815
			internal int \u0004;

			// Token: 0x04000718 RID: 1816
			internal int \u0005;
		}
	}
}
