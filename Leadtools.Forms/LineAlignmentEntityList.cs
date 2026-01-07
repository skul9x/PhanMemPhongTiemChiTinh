using System;
using System.Collections.Generic;

namespace Leadtools.Forms
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	internal class LineAlignmentEntityList
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002744 File Offset: 0x00000944
		public LineAlignmentEntityList()
		{
			this.a = new List<LineAlignmentEntity>();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002764 File Offset: 0x00000964
		public void AddLineEntity(LineAlignmentEntity entity)
		{
			this.a.Add(entity);
			this.b();
			this.a();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000278C File Offset: 0x0000098C
		public void CopyFrom(LineAlignmentEntityList list)
		{
			this.a.Clear();
			this.a.AddRange(list.a);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000027B8 File Offset: 0x000009B8
		public LineAlignmentEntity GetEntityAt(int index)
		{
			return this.a[index];
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000027D4 File Offset: 0x000009D4
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000027EC File Offset: 0x000009EC
		public OcrLineInfo GetFilledLineInfo(int masterLineIdex)
		{
			LineAlignmentEntity lineAlignmentEntity;
			for (;;)
			{
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_77;
					case 1:
						goto IL_DC;
					case 2:
						goto IL_B0;
					case 3:
						goto IL_B2;
					case 4:
						if (lineAlignmentEntity.MasterLine.Index > masterLineIdex)
						{
							num2 = 2;
							continue;
						}
						num2 = 7;
						continue;
					case 5:
						goto IL_B2;
					case 6:
						if (num >= this.a.Count)
						{
							num2 = 1;
							continue;
						}
						lineAlignmentEntity = this.a[num];
						num2 = 4;
						continue;
					case 7:
						if (lineAlignmentEntity.MasterLine.Index == masterLineIdex)
						{
							num2 = 0;
							continue;
						}
						num++;
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					break;
					IL_B2:
					num2 = 6;
				}
			}
			IL_77:
			return lineAlignmentEntity.FilledLine;
			IL_B0:
			return null;
			IL_DC:
			return null;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000028E4 File Offset: 0x00000AE4
		// (set) Token: 0x0600002C RID: 44 RVA: 0x000028F8 File Offset: 0x00000AF8
		public List<OcrLineInfo> AllMasterLines
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002D RID: 45 RVA: 0x0000290C File Offset: 0x00000B0C
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002920 File Offset: 0x00000B20
		public List<OcrLineInfo> AllFilledLines
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002934 File Offset: 0x00000B34
		private bool c()
		{
			int num = 7;
			for (;;)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 0:
					return false;
				case 1:
				{
					int num3;
					if (num2 != num3)
					{
						num = 4;
						continue;
					}
					num4++;
					if (true)
					{
					}
					num = 5;
					continue;
				}
				case 2:
					goto IL_BF;
				case 3:
					return false;
				case 4:
					return true;
				case 5:
					goto IL_BF;
				case 6:
				{
					if (num4 >= this.a.Count)
					{
						num = 3;
						continue;
					}
					int num3 = this.a[num4].MasterLine.Index - this.a[num4].FilledLine.Index;
					num = 1;
					continue;
				}
				}
				if (this.a.Count < 1)
				{
					num = 0;
					continue;
				}
				num2 = this.a[0].MasterLine.Index - this.a[0].FilledLine.Index;
				num4 = 1;
				num = 2;
				continue;
				IL_BF:
				num = 6;
			}
			return false;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002A70 File Offset: 0x00000C70
		public List<LogicalRectangle> GetRegions()
		{
			List<LogicalRectangle> list;
			for (;;)
			{
				list = new List<LogicalRectangle>();
				int num = 21;
				for (;;)
				{
					int num2;
					int num3;
					int num4;
					switch (num)
					{
					case 0:
					{
						LogicalRectangle logicalRectangle = LogicalRectangle.Union(logicalRectangle, this.a[num2].MasterLine.Area);
						num = 6;
						continue;
					}
					case 1:
						goto IL_F6;
					case 2:
						goto IL_F6;
					case 3:
						goto IL_1A1;
					case 4:
					{
						LogicalRectangle logicalRectangle2;
						list.Add(logicalRectangle2);
						num = 17;
						continue;
					}
					case 5:
					{
						LogicalRectangle area;
						if (!area.IsEmpty)
						{
							num = 22;
							continue;
						}
						goto IL_21F;
					}
					case 6:
						goto IL_204;
					case 7:
						return list;
					case 8:
					{
						if (num3 >= this.a.Count)
						{
							num = 20;
							continue;
						}
						LogicalRectangle area = this.a[num3].MasterLine.Area;
						num = 5;
						continue;
					}
					case 9:
					{
						if (num2 >= num4)
						{
							num = 23;
							continue;
						}
						LogicalRectangle area2 = this.a[num2].MasterLine.Area;
						num = 27;
						continue;
					}
					case 10:
						goto IL_1A1;
					case 11:
						goto IL_1D4;
					case 12:
						if (this.a.Count > 0)
						{
							num = 29;
							continue;
						}
						return list;
					case 13:
						goto IL_3C6;
					case 14:
						goto IL_2AF;
					case 15:
					{
						int num5;
						if (num5 >= this.a.Count)
						{
							num = 4;
							continue;
						}
						LogicalRectangle logicalRectangle2 = LogicalRectangle.Union(logicalRectangle2, this.a[num5].MasterLine.Area);
						num5++;
						num = 19;
						continue;
					}
					case 16:
					{
						int num6;
						LogicalRectangle logicalRectangle3 = this.a[num6].MasterLine.Area;
						num3 = num6 + 1;
						num = 11;
						continue;
					}
					case 17:
						return list;
					case 18:
					{
						int num7;
						int num8;
						if (num7 != num8)
						{
							num = 25;
							continue;
						}
						goto IL_3C6;
					}
					case 19:
						goto IL_2AF;
					case 20:
					{
						LogicalRectangle logicalRectangle3;
						list.Add(logicalRectangle3);
						num = 7;
						continue;
					}
					case 21:
					{
						if (!this.c())
						{
							num = 30;
							continue;
						}
						int num6 = 0;
						int num7 = this.a[0].MasterLine.Index - this.a[0].FilledLine.Index;
						num4 = 1;
						num = 3;
						continue;
					}
					case 22:
					{
						LogicalRectangle logicalRectangle3 = LogicalRectangle.Union(logicalRectangle3, this.a[num3].MasterLine.Area);
						num = 26;
						continue;
					}
					case 23:
					{
						LogicalRectangle logicalRectangle;
						list.Add(logicalRectangle);
						int num6 = num4;
						int num8;
						int num7 = num8;
						num = 13;
						continue;
					}
					case 24:
						goto IL_1D4;
					case 25:
					{
						int num6;
						LogicalRectangle logicalRectangle = this.a[num6].MasterLine.Area;
						num2 = num6 + 1;
						num = 1;
						continue;
					}
					case 26:
						goto IL_21F;
					case 27:
					{
						if (true)
						{
						}
						LogicalRectangle area2;
						if (!area2.IsEmpty)
						{
							num = 0;
							continue;
						}
						goto IL_204;
					}
					case 28:
					{
						int num6;
						if (num6 < this.a.Count)
						{
							num = 16;
							continue;
						}
						return list;
					}
					case 29:
					{
						LogicalRectangle logicalRectangle2 = this.a[0].MasterLine.Area;
						int num5 = 1;
						num = 14;
						continue;
					}
					case 30:
						num = 12;
						continue;
					case 31:
						num = 28;
						continue;
					case 32:
					{
						if (num4 >= this.a.Count)
						{
							num = 31;
							continue;
						}
						int num8 = this.a[num4].MasterLine.Index - this.a[num4].FilledLine.Index;
						num = 18;
						continue;
					}
					}
					break;
					IL_F6:
					num = 9;
					continue;
					IL_1A1:
					num = 32;
					continue;
					IL_1D4:
					num = 8;
					continue;
					IL_204:
					num2++;
					num = 2;
					continue;
					IL_21F:
					num3++;
					num = 24;
					continue;
					IL_2AF:
					num = 15;
					continue;
					IL_3C6:
					num4++;
					num = 10;
				}
			}
			return list;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002F5C File Offset: 0x0000115C
		private void b()
		{
			for (;;)
			{
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						if (num3 >= this.a.Count - 1)
						{
							num2 = 2;
							continue;
						}
						num2 = 7;
						continue;
					case 1:
						goto IL_D6;
					case 2:
						num++;
						num2 = 9;
						continue;
					case 3:
					{
						LineAlignmentEntity value = this.a[num3];
						this.a[num3] = this.a[num3 + 1];
						this.a[num3 + 1] = value;
						num2 = 8;
						continue;
					}
					case 4:
						goto IL_49;
					case 5:
						goto IL_49;
					case 6:
						if (num >= this.a.Count)
						{
							num2 = 10;
							continue;
						}
						num3 = 0;
						num2 = 5;
						continue;
					case 7:
						if (this.a[num3].MasterLine.Index > this.a[num3 + 1].MasterLine.Index)
						{
							num2 = 3;
							continue;
						}
						goto IL_74;
					case 8:
						goto IL_74;
					case 9:
						if (true)
						{
						}
						goto IL_D6;
					case 10:
						return;
					}
					break;
					IL_49:
					num2 = 0;
					continue;
					IL_74:
					num3++;
					num2 = 4;
					continue;
					IL_D6:
					num2 = 6;
				}
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000030E8 File Offset: 0x000012E8
		private void a()
		{
			LineAlignmentEntity lineAlignmentEntity;
			LogicalRectangle area;
			LogicalRectangle area2;
			for (;;)
			{
				int num = this.a.Count - 2;
				int num2 = 15;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.AllFilledLines.Count > lineAlignmentEntity.FilledLine.Index - 1)
						{
							num2 = 9;
							continue;
						}
						goto IL_25F;
					case 1:
					{
						LineAlignmentEntity lineAlignmentEntity2;
						if (lineAlignmentEntity.MasterLine.Index - lineAlignmentEntity2.MasterLine.Index <= lineAlignmentEntity.FilledLine.Index - lineAlignmentEntity2.FilledLine.Index - 1)
						{
							num2 = 2;
							continue;
						}
						goto IL_118;
					}
					case 2:
						if (true)
						{
						}
						area = LogicalRectangle.Empty;
						area2 = LogicalRectangle.Empty;
						num2 = 13;
						continue;
					case 3:
						goto IL_19B;
					case 4:
						num2 = 6;
						continue;
					case 5:
						goto IL_AE;
					case 6:
						if (this.AllMasterLines.Count > lineAlignmentEntity.MasterLine.Index - 1)
						{
							num2 = 20;
							continue;
						}
						goto IL_292;
					case 7:
					{
						LineAlignmentEntity lineAlignmentEntity2;
						if (lineAlignmentEntity.MasterLine.Index - lineAlignmentEntity2.MasterLine.Index > 1)
						{
							num2 = 10;
							continue;
						}
						goto IL_118;
					}
					case 8:
						num2 = 1;
						continue;
					case 9:
						area2 = this.AllFilledLines[lineAlignmentEntity.FilledLine.Index - 1].Area;
						num2 = 5;
						continue;
					case 10:
						num2 = 11;
						continue;
					case 11:
					{
						LineAlignmentEntity lineAlignmentEntity2;
						if (lineAlignmentEntity2.MasterLine.Index - 1 >= 0)
						{
							num2 = 14;
							continue;
						}
						goto IL_118;
					}
					case 12:
						num2 = 0;
						continue;
					case 13:
						if (this.AllMasterLines != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_292;
					case 14:
						num2 = 18;
						continue;
					case 15:
						goto IL_19B;
					case 16:
						if (this.AllFilledLines != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_25F;
					case 17:
						goto IL_292;
					case 18:
					{
						LineAlignmentEntity lineAlignmentEntity2;
						if (lineAlignmentEntity2.FilledLine.Index - 1 >= 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_118;
					}
					case 19:
					{
						if (num < 0)
						{
							num2 = 21;
							continue;
						}
						LineAlignmentEntity lineAlignmentEntity2 = this.a[num];
						lineAlignmentEntity = this.a[num + 1];
						num2 = 7;
						continue;
					}
					case 20:
						area = this.AllMasterLines[lineAlignmentEntity.MasterLine.Index - 1].Area;
						num2 = 17;
						continue;
					case 21:
						return;
					}
					break;
					IL_118:
					num--;
					num2 = 3;
					continue;
					IL_19B:
					num2 = 19;
					continue;
					IL_292:
					num2 = 16;
				}
			}
			IL_AE:
			IL_25F:
			this.AddLineEntity(new LineAlignmentEntity(new OcrLineInfo(lineAlignmentEntity.MasterLine.Index - 1, area), new OcrLineInfo(lineAlignmentEntity.FilledLine.Index - 1, area2)));
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003444 File Offset: 0x00001644
		public bool ContainIndex(int masterLineIndex)
		{
			for (;;)
			{
				LineAlignmentEntity lineAlignmentEntity = null;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				int num = 0;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_14E;
					case 1:
						flag = true;
						num2 = 3;
						continue;
					case 2:
						if (!flag3)
						{
							num2 = 18;
							continue;
						}
						return true;
					case 3:
						goto IL_96;
					case 4:
						if (true)
						{
						}
						flag2 = true;
						num2 = 0;
						continue;
					case 5:
						if (num >= this.a.Count)
						{
							num2 = 15;
							continue;
						}
						lineAlignmentEntity = this.a[num];
						num2 = 8;
						continue;
					case 6:
						if (flag)
						{
							num2 = 10;
							continue;
						}
						return false;
					case 7:
						if (flag2)
						{
							num2 = 11;
							continue;
						}
						return false;
					case 8:
						if (lineAlignmentEntity.MasterLine.Index == masterLineIndex)
						{
							num2 = 13;
							continue;
						}
						goto IL_AC;
					case 9:
						goto IL_11C;
					case 10:
						num2 = 7;
						continue;
					case 11:
						return true;
					case 12:
						if (lineAlignmentEntity.MasterLine.Index > masterLineIndex)
						{
							num2 = 4;
							continue;
						}
						goto IL_14E;
					case 13:
						flag3 = true;
						num2 = 16;
						continue;
					case 14:
						if (lineAlignmentEntity.MasterLine.Index < masterLineIndex)
						{
							num2 = 1;
							continue;
						}
						goto IL_96;
					case 15:
						num2 = 2;
						continue;
					case 16:
						goto IL_AC;
					case 17:
						goto IL_11C;
					case 18:
						num2 = 6;
						continue;
					}
					break;
					IL_96:
					num++;
					num2 = 17;
					continue;
					IL_AC:
					num2 = 12;
					continue;
					IL_11C:
					num2 = 5;
					continue;
					IL_14E:
					num2 = 14;
				}
			}
			return true;
		}

		// Token: 0x04000015 RID: 21
		private List<LineAlignmentEntity> a;

		// Token: 0x04000016 RID: 22
		private List<OcrLineInfo> b;

		// Token: 0x04000017 RID: 23
		private List<OcrLineInfo> c;
	}
}
