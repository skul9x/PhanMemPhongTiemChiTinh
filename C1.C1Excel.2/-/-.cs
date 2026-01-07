using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200003E RID: 62
	internal class \u008A\u008F\u0004 : Collection<\u008B\u008F\u0004>
	{
		// Token: 0x060002C0 RID: 704 RVA: 0x00016124 File Offset: 0x00012924
		internal \u008A\u008F\u0004()
		{
			this.\u0001 = new List<\u008B\u008F\u0004>();
		}

		// Token: 0x170000B9 RID: 185
		public new \u008B\u008F\u0004 this[int index]
		{
			get
			{
				return base[index];
			}
			set
			{
				base[index] = value;
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00016150 File Offset: 0x00012950
		internal void Read(\u009F\u008E\u0004 br)
		{
			base.Add(new \u008B\u008F\u0004(br));
			if (br.\u009D\u0097\u0004() == \u0007\u008F\u0004.\u0001)
			{
				int index = Math.Max(0, base.Count - 2);
				base.RemoveAt(index);
				base.RemoveAt(index);
				while (br.Code != \u0007\u008F\u0004.\u0002)
				{
					br.Read();
				}
				return;
			}
			while (br.\u009D\u0097\u0004() == \u0007\u008F\u0004.\u0008)
			{
				br.Read();
				base.Add(new \u008B\u008F\u0004(br));
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000161C4 File Offset: 0x000129C4
		internal void Save(\u0001\u008F\u0004 bw)
		{
			foreach (\u008B\u008F\u0004 u008B_u008F_u in this)
			{
				bw.\u0005\u0093\u0002(u008B_u008F_u.\u0001);
				bw.Write(u008B_u008F_u.\u0002);
				bw.Close();
			}
			int i = 0;
			while (i < base.Count)
			{
				\u008B\u008F\u0004 u008B_u008F_u2 = this[i];
				if (u008B_u008F_u2.\u0003)
				{
					base.RemoveAt(i);
				}
				else
				{
					i++;
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00016250 File Offset: 0x00012A50
		internal \u008B\u008F\u0004 CurrentRecord
		{
			get
			{
				if (this.\u0002 < 0 || this.\u0002 >= base.Count)
				{
					return null;
				}
				return this[this.\u0002];
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00016278 File Offset: 0x00012A78
		internal \u008B\u008F\u0004 PeekNextRecord
		{
			get
			{
				if (this.\u0002 + 1 >= base.Count)
				{
					return null;
				}
				return this[this.\u0002 + 1];
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0001629C File Offset: 0x00012A9C
		internal \u008B\u008F\u0004 \u0011\u009B\u0004()
		{
			this.\u0002++;
			return this.CurrentRecord;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000162B4 File Offset: 0x00012AB4
		internal void \u0012\u009B\u0004(int index)
		{
			base.RemoveAt(index);
			while (index < base.Count && this[index].\u0001 == \u0007\u008F\u0004.\u0008)
			{
				base.RemoveAt(index);
			}
			if (this.\u0002 >= base.Count)
			{
				this.\u0002 = base.Count - 1;
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00016308 File Offset: 0x00012B08
		internal \u008B\u008F\u0004 \u0012\u009B\u0004()
		{
			int i;
			for (i = this.\u0002; i > 0; i--)
			{
				if ((i <= 0 || this[i].\u0001 != \u0007\u008F\u0004.\u0013\u0002 || this[i - 1].\u0001 != \u0007\u008F\u0004.\u0013\u0002) && (i <= 0 || this[i].\u0001 != \u0007\u008F\u0004.\u0016\u0002 || this[i - 1].\u0001 != \u0007\u008F\u0004.\u0016\u0002))
				{
					if (this[i].\u0001 == \u0007\u008F\u0004.\u0008 && i + 1 < base.Count)
					{
						byte[] u = this[i].\u0002;
						uint num = (uint)(((int)u[3] << 24) + ((int)u[2] << 16) + ((int)u[1] << 8) + (int)u[0]);
						if (this[i + 1].\u0001 == \u0007\u008F\u0004.\u0018\u0002 && num == 4026793999U)
						{
							break;
						}
						if (this[i + 1].\u0001 == \u0007\u008F\u0004.\u0019\u0002 && num == 4027383808U)
						{
							break;
						}
					}
					else if (this[i].\u0001 != \u0007\u008F\u0004.\u0008)
					{
						break;
					}
				}
				base.RemoveAt(i);
			}
			this.\u0002 = i;
			base.RemoveAt(this.\u0002);
			return this.CurrentRecord;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00016434 File Offset: 0x00012C34
		internal int \u0091\u0088\u0002(\u008B\u008F\u0004 linkRecord)
		{
			int num = base.Count;
			if (linkRecord == null)
			{
				return num;
			}
			for (int i = 0; i < num; i++)
			{
				\u008B\u008F\u0004 u008B_u008F_u = this[i];
				if (linkRecord != null)
				{
					if (u008B_u008F_u == linkRecord)
					{
						if (!this.\u0001.Contains(u008B_u008F_u))
						{
							this.\u0001.Add(u008B_u008F_u);
						}
						num = i;
						break;
					}
				}
				else
				{
					if (u008B_u008F_u.\u0001 == \u0007\u008F\u0004.\u0086\u0002)
					{
						num = i;
						break;
					}
					if (u008B_u008F_u.\u0001 == \u0007\u008F\u0004.\u0019\u0002 && !this.\u0001.Contains(u008B_u008F_u))
					{
						num = i;
						break;
					}
					if (u008B_u008F_u.\u0001 == \u0007\u008F\u0004.\u001A\u0002)
					{
						num = i;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x000164C8 File Offset: 0x00012CC8
		internal void Add(\u0007\u008F\u0004 code, byte[] buffer, \u0007\u008F\u0004 nextCode)
		{
			\u008B\u008F\u0004 linkRecord = null;
			for (int i = 0; i < base.Count; i++)
			{
				\u008B\u008F\u0004 u008B_u008F_u = this[i];
				if (u008B_u008F_u.\u0001 == nextCode)
				{
					linkRecord = u008B_u008F_u;
					break;
				}
			}
			this.Add(code, buffer, linkRecord);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00016508 File Offset: 0x00012D08
		internal void Add(\u0007\u008F\u0004 code, byte[] buffer, \u008B\u008F\u0004 linkRecord)
		{
			int num = this.\u0091\u0088\u0002(linkRecord);
			if (buffer.Length <= 8224)
			{
				\u008B\u008F\u0004 item = new \u008B\u008F\u0004(code, buffer);
				base.Insert(num, item);
				return;
			}
			int i = buffer.Length;
			while (i > 0)
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
					{
						int num2 = Math.Min(8224, i);
						if (i != buffer.Length && code == \u0007\u008F\u0004.\u0016\u0002)
						{
							binaryWriter.Write(2150);
							binaryWriter.Write(0);
							binaryWriter.Write(0);
							binaryWriter.Write(0);
							binaryWriter.Write(6);
							num2 = Math.Min(8210, i);
						}
						byte[] array = new byte[num2];
						Array.Copy(buffer, buffer.Length - i, array, 0, array.Length);
						binaryWriter.Write(array);
						\u008B\u008F\u0004 item2 = new \u008B\u008F\u0004(code, memoryStream.ToArray());
						base.Insert(num, item2);
						num++;
						if (buffer.Length - i > 0 || code != \u0007\u008F\u0004.\u0013\u0002)
						{
							code = ((code != \u0007\u008F\u0004.\u0016\u0002) ? \u0007\u008F\u0004.\u0008 : code);
						}
						i -= num2;
					}
				}
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00016644 File Offset: 0x00012E44
		public object Clone()
		{
			return (\u008A\u008F\u0004)base.MemberwiseClone();
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00016654 File Offset: 0x00012E54
		public byte[] \u0080\u0008\u0005(int index)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				do
				{
					byte[] u = this[index].\u0002;
					memoryStream.Write(u, 0, u.Length);
					index++;
				}
				while (index < base.Count && this[index].\u0001 == \u0007\u008F\u0004.\u0008);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x040002D9 RID: 729
		private List<\u008B\u008F\u0004> \u0001;

		// Token: 0x040002DA RID: 730
		internal int \u0002;
	}
}
