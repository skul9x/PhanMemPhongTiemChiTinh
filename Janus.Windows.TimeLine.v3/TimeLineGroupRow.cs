using System;
using System.Collections;
using System.Drawing;
using Janus.Data;
using Janus.Windows.TimeLine.Data;
using Janus.Windows.TimeLine.Internal;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000011 RID: 17
	public class TimeLineGroupRow : ITimeLineObject
	{
		// Token: 0x0600043B RID: 1083 RVA: 0x0001F0F0 File Offset: 0x0001D2F0
		internal TimeLineGroupRow(JanusGroupRow groupRow, TimeLine timeLine)
		{
			this.a = groupRow;
			this.a = timeLine;
			this.a = new TimeLineFormatStyle(timeLine, PredefinedStyle.None);
			TimeLineField field = ((TimeLineGroup)groupRow.Group).Field;
			this.b = groupRow.GroupText;
			this.a = field.ImageIndex;
			this.a = field.ImageKey;
			if (field.HasValueList && field.ValueList.ReplaceValues)
			{
				TimeLineValueListItem timeLineValueListItem = field.ValueList[this.Value];
				if (timeLineValueListItem != null)
				{
					if (timeLineValueListItem.Image != null)
					{
						this.a = timeLineValueListItem.Image;
					}
					else if (timeLineValueListItem.ImageKey.Length > 0)
					{
						this.a = timeLineValueListItem.ImageKey;
					}
					else if (timeLineValueListItem.ImageIndex != -1)
					{
						this.a = timeLineValueListItem.ImageIndex;
					}
					this.b = timeLineValueListItem.Text;
				}
			}
			this.b = ((TimeLineGroup)groupRow.Group).GroupPrefix + global::a.a("ᒉ") + this.b;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001F222 File Offset: 0x0001D422
		internal string a()
		{
			return this.b();
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001F22A File Offset: 0x0001D42A
		internal JanusGroupRow a()
		{
			return this.a;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001F232 File Offset: 0x0001D432
		internal void a(JanusGroupRow A_1)
		{
			this.a = A_1;
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0001F23B File Offset: 0x0001D43B
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x0001F248 File Offset: 0x0001D448
		public bool Expanded
		{
			get
			{
				return this.a.Expanded;
			}
			set
			{
				this.a.Expanded = value;
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0001F258 File Offset: 0x0001D458
		private string b()
		{
			string text = global::a.a("");
			if (this.a.GroupHeaderTotals.Count > 0)
			{
				foreach (object obj in this.a.GroupHeaderTotals)
				{
					TimeLineGroupHeaderTotal timeLineGroupHeaderTotal = (TimeLineGroupHeaderTotal)obj;
					if (timeLineGroupHeaderTotal.a(this.a))
					{
						TimeLineField timeLineField = timeLineGroupHeaderTotal.Field;
						if (timeLineField == null && this.a.Fields.Count > 0)
						{
							timeLineField = this.a.Fields[0];
						}
						if (timeLineField != null)
						{
							object subTotal = this.GetSubTotal(timeLineField, timeLineGroupHeaderTotal.AggregateFunction, timeLineGroupHeaderTotal.FilterCondition);
							string text2;
							if (!JNSAP.b(subTotal))
							{
								if (timeLineGroupHeaderTotal.TotalFormatMode == FormatMode.UseIFormattable)
								{
									if (subTotal is IFormattable && timeLineGroupHeaderTotal.TotalFormatString.Length > 0)
									{
										text2 = ((IFormattable)subTotal).ToString(timeLineGroupHeaderTotal.TotalFormatString, null);
									}
									else
									{
										text2 = subTotal.ToString();
									}
								}
								else if (timeLineGroupHeaderTotal.TotalFormatString.Length > 0)
								{
									text2 = string.Format(timeLineGroupHeaderTotal.TotalFormatString, subTotal);
								}
								else
								{
									text2 = subTotal.ToString();
								}
							}
							else
							{
								text2 = global::a.a("");
							}
							if (text2.Length > 0)
							{
								text2 = timeLineGroupHeaderTotal.TotalPrefix + text2;
								text2 += timeLineGroupHeaderTotal.TotalSuffix;
								text = text + global::a.a("ᒉ") + text2;
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0001F3FC File Offset: 0x0001D5FC
		public object GetSubTotal(TimeLineField field, AggregateFunction aggregateFunction, TimeLineFilterCondition filterCondition)
		{
			return this.a.GetTotal(field, JNSAI.a(aggregateFunction), filterCondition);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0001F411 File Offset: 0x0001D611
		public object GetSubTotal(TimeLineField field, AggregateFunction aggregateFunction)
		{
			return this.GetSubTotal(field, aggregateFunction, null);
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0001F41C File Offset: 0x0001D61C
		public TimeLine TimeLine
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0001F424 File Offset: 0x0001D624
		public TimeLineGroup Group
		{
			get
			{
				return (TimeLineGroup)this.a.Group;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0001F436 File Offset: 0x0001D636
		public object Value
		{
			get
			{
				return this.a.OriginalGroupValue;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0001F443 File Offset: 0x0001D643
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x0001F44B File Offset: 0x0001D64B
		public object Tag
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0001F454 File Offset: 0x0001D654
		public TimeLineGroupRow ParentRow
		{
			get
			{
				JanusGroupRow janusGroupRow = this.a.ParentRow as JanusGroupRow;
				if (janusGroupRow != null && this.a != null)
				{
					return this.a.ai().a(janusGroupRow);
				}
				return null;
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0001F490 File Offset: 0x0001D690
		internal JNSAG a()
		{
			return this.a;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001F498 File Offset: 0x0001D698
		internal void a(JNSAG A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001F4A4 File Offset: 0x0001D6A4
		internal void a(ArrayList A_1)
		{
			JanusRow[] dataRows = this.a.GetDataRows(this.a.Table);
			foreach (JanusRow a_ in dataRows)
			{
				TimeLineItem timeLineItem = JNSL.a(a_);
				if (timeLineItem != null)
				{
					A_1.Add(timeLineItem);
				}
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001F4F4 File Offset: 0x0001D6F4
		public ArrayList GetTimeLineItems()
		{
			ArrayList arrayList = new ArrayList();
			this.a(arrayList);
			return arrayList;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001F510 File Offset: 0x0001D710
		public TimeLineGroupRow[] GetGroupRows()
		{
			TimeLine timeLine = this.TimeLine;
			if (this.a.Rows.Group != null && timeLine != null)
			{
				JNSL jnsl = timeLine.ai();
				TimeLineGroupRow[] array = new TimeLineGroupRow[this.a.Rows.Count];
				for (int i = 0; i < this.a.Rows.Count; i++)
				{
					JanusGroupRow janusGroupRow = this.a.Rows[i] as JanusGroupRow;
					if (janusGroupRow != null)
					{
						array[i] = jnsl.a(janusGroupRow);
					}
				}
				return array;
			}
			return new TimeLineGroupRow[0];
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001F5A0 File Offset: 0x0001D7A0
		public object[] GetChildren()
		{
			TimeLine timeLine = this.TimeLine;
			if (timeLine != null)
			{
				JNSL jnsl = timeLine.ai();
				object[] array = new object[this.a.Rows.Count];
				for (int i = 0; i < this.a.Rows.Count; i++)
				{
					JanusGroupRow janusGroupRow = this.a.Rows[i] as JanusGroupRow;
					if (janusGroupRow != null)
					{
						array[i] = jnsl.a(janusGroupRow);
					}
					else
					{
						array[i] = JNSL.a(this.a.Rows[i]);
					}
				}
				return array;
			}
			return new object[0];
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0001F639 File Offset: 0x0001D839
		ItemType ITimeLineObject.ItemType
		{
			get
			{
				return ItemType.GroupRow;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x0001F63C File Offset: 0x0001D83C
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x0001F644 File Offset: 0x0001D844
		bool ITimeLineObject.Selected
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0001F64D File Offset: 0x0001D84D
		TimeLineGroupRow ITimeLineObject.GroupRow
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0001F650 File Offset: 0x0001D850
		TimeLineItem ITimeLineObject.Item
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0001F653 File Offset: 0x0001D853
		public TimeLineFormatStyle FormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0001F65B File Offset: 0x0001D85B
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0001F663 File Offset: 0x0001D863
		public string ImageKey
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (value != this.a)
				{
					this.a = value;
					this.a = -1;
					this.a();
				}
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0001F696 File Offset: 0x0001D896
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x0001F69E File Offset: 0x0001D89E
		public int ImageIndex
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a = global::a.a("");
					this.a();
				}
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001F6C6 File Offset: 0x0001D8C6
		private void a()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0001F6DB File Offset: 0x0001D8DB
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x0001F6E3 File Offset: 0x0001D8E3
		public string GroupCaption
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.b != value)
				{
					this.b = value;
					this.a();
				}
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0001F70F File Offset: 0x0001D90F
		public bool Selected
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0001F717 File Offset: 0x0001D917
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x0001F71F File Offset: 0x0001D91F
		public Image Image
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x04000192 RID: 402
		internal Rectangle a;

		// Token: 0x04000193 RID: 403
		private JanusGroupRow a;

		// Token: 0x04000194 RID: 404
		private TimeLine a;

		// Token: 0x04000195 RID: 405
		private object a;

		// Token: 0x04000196 RID: 406
		private JNSAG a;

		// Token: 0x04000197 RID: 407
		private TimeLineFormatStyle a;

		// Token: 0x04000198 RID: 408
		private string a = global::a.a("");

		// Token: 0x04000199 RID: 409
		private int a = -1;

		// Token: 0x0400019A RID: 410
		private string b = global::a.a("");

		// Token: 0x0400019B RID: 411
		private bool a;

		// Token: 0x0400019C RID: 412
		private Image a;
	}
}
