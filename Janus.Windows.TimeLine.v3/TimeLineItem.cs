using System;
using System.ComponentModel;
using System.Drawing;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000010 RID: 16
	public class TimeLineItem : JNSA, ITimeLineObject, IJanusXmlLayoutsSupport
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0001D684 File Offset: 0x0001B884
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0001D68C File Offset: 0x0001B88C
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0001D68F File Offset: 0x0001B88F
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0001D694 File Offset: 0x0001B894
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Text != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.Text);
			}
			if (this.a)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᒭᓊᓢᒮᓟᓎᓗᓝ"), this.a);
			}
			if (this.EndTime != DateTime.MinValue)
			{
				info.AddValue(global::a.a("ᒮᓗᓍᒽᓒᓖᓎ"), this.EndTime);
			}
			if (this.ShouldSerializeFormatStyle())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.b != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.b);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.a);
			}
			if (this.c != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.c);
			}
			if (this.ShouldSerializeItemBarFormatStyle())
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.ShouldSerializeItemEstimatedBarFormatStyle())
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᒮᓜᓝᓒᓖᓊᓝᓎᓍᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.e != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.e);
			}
			if (this.StartTime != DateTime.MinValue)
			{
				info.AddValue(global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), this.StartTime);
			}
			if (this.EstimatedEndTime != DateTime.MaxValue)
			{
				info.AddValue(global::a.a("ᒮᓜᓝᓒᓖᓊᓝᓎᓍᒮᓗᓍᒽᓒᓖᓎ"), this.d);
			}
			if (this.EstimatedStartTime != DateTime.MaxValue)
			{
				info.AddValue(global::a.a("ᒮᓜᓝᓒᓖᓊᓝᓎᓍᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), this.b);
			}
			if (this.d != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓎᓗᓝᓜ"), this.d);
			}
			if (this.TimeLine != null)
			{
				int num = 0;
				foreach (object obj in this.TimeLine.Fields)
				{
					TimeLineField timeLineField = (TimeLineField)obj;
					if (timeLineField.DataMemberMapping == DataMemberMapping.Custom)
					{
						object value = this.GetValue(timeLineField);
						if (value != null)
						{
							info.AddValue(global::a.a("ᒯᓒᓎᓕᓍ") + num, value);
						}
					}
					num++;
				}
			}
			if (this.a != null)
			{
				if (!(this.a is string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0001D9C4 File Offset: 0x0001BBC4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.Text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᒭᓊᓢᒮᓟᓎᓗᓝ"), typeof(bool), false);
			this.EndTime = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓍᒽᓒᓖᓎ"), typeof(DateTime), DateTime.MinValue);
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			info.DeserializeObject(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.FormatStyle);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.b = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓖᓖᓎᓗᓝᓜ"), typeof(string), global::a.a(""));
			info.DeserializeObject(global::a.a("ᒲᓝᓎᓖᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			info.DeserializeObject(global::a.a("ᒲᓝᓎᓖᒮᓜᓝᓒᓖᓊᓝᓎᓍᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			this.e = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.StartTime = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), typeof(DateTime), DateTime.MinValue);
			this.EstimatedEndTime = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓜᓝᓒᓖᓊᓝᓎᓍᒮᓗᓍᒽᓒᓖᓎ"), typeof(DateTime), DateTime.MinValue);
			this.EstimatedStartTime = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓜᓝᓒᓖᓊᓝᓎᓍᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), typeof(DateTime), DateTime.MinValue);
			this.a = this.EndTime.Subtract(this.StartTime);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						this.a = PropertyValue.ConvertValue(text, type);
						return;
					}
					catch
					{
						this.a = text;
						return;
					}
				}
				this.a = text;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0001DCD4 File Offset: 0x0001BED4
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0001DD28 File Offset: 0x0001BF28
		[Description("Specifies whether the TimeLineItem is an all-day event.")]
		public bool AllDayEvent
		{
			get
			{
				return (!this.a || (!(this.StartTime.TimeOfDay != TimeSpan.Zero) && !(this.EndTime.TimeOfDay != TimeSpan.Zero))) && this.a;
			}
			set
			{
				if (this.AllDayEvent != value || value)
				{
					this.a = value;
					if (this.a)
					{
						this.StartTime = this.StartTime.Date;
						this.EndTime = this.EndTime.Date.AddDays(1.0);
						return;
					}
					this.EndTime = this.StartTime;
				}
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0001DD98 File Offset: 0x0001BF98
		internal TimeLineItem(JanusRow row)
		{
			this.a = row;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001DE7C File Offset: 0x0001C07C
		public TimeLineItem()
		{
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0001DF58 File Offset: 0x0001C158
		public TimeLineItem(DateTime startTime, string text)
		{
			this.StartTime = startTime;
			this.Text = text;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001E044 File Offset: 0x0001C244
		public TimeLineItem(DateTime startTime, DateTime endTime, string text, int imageIndex)
		{
			this.StartTime = startTime;
			this.EndTime = endTime;
			this.Text = text;
			this.b = imageIndex;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0001E13D File Offset: 0x0001C33D
		public TimeLineItem(DateTime startTime, DateTime endTime, string text) : this(startTime, endTime, text, -1)
		{
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0001E149 File Offset: 0x0001C349
		public TimeLineItem(DateTime startTime, DateTime endTime) : this(startTime, endTime, global::a.a(""), -1)
		{
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0001E15E File Offset: 0x0001C35E
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x0001E166 File Offset: 0x0001C366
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

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0001E16F File Offset: 0x0001C36F
		public float Width
		{
			get
			{
				return this.a.Width;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x0001E17C File Offset: 0x0001C37C
		public float DurationBarWidth
		{
			get
			{
				return (float)this.a.Width;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0001E18A File Offset: 0x0001C38A
		[Browsable(false)]
		[DefaultValue(-1)]
		public int Index
		{
			get
			{
				if (this.a != null)
				{
					return this.a.IndexOf(this);
				}
				return -1;
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0001E1A2 File Offset: 0x0001C3A2
		public void SetValue(TimeLineField field, object value)
		{
			if (this.a != null && field != null)
			{
				this.a.BeginEdit();
				this.a.SetValue(field, value);
				this.a.EndEdit();
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0001E1D2 File Offset: 0x0001C3D2
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x0001E1DA File Offset: 0x0001C3DA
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
					this.b();
				}
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0001E1F2 File Offset: 0x0001C3F2
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x0001E1FA File Offset: 0x0001C3FA
		public int ImageIndex
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.a = global::a.a("");
					this.b();
				}
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0001E222 File Offset: 0x0001C422
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0001E22A File Offset: 0x0001C42A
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
				if (this.a != value)
				{
					this.a = value;
					this.b = -1;
					this.b();
				}
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0001E25D File Offset: 0x0001C45D
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0001E265 File Offset: 0x0001C465
		internal void a(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0001E270 File Offset: 0x0001C470
		public void SetValue(string fieldKey, object value)
		{
			if (this.a != null)
			{
				TimeLineField field = (TimeLineField)((IJanusTable)this.a.Table).Fields[fieldKey];
				this.SetValue(field, value);
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0001E2A9 File Offset: 0x0001C4A9
		ItemType ITimeLineObject.ItemType
		{
			get
			{
				return ItemType.TimeLineItem;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0001E2AC File Offset: 0x0001C4AC
		TimeLineGroupRow ITimeLineObject.GroupRow
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0001E2AF File Offset: 0x0001C4AF
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x0001E2B7 File Offset: 0x0001C4B7
		bool ITimeLineObject.Selected
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x0001E2C0 File Offset: 0x0001C4C0
		TimeLineItem ITimeLineObject.Item
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001E2C3 File Offset: 0x0001C4C3
		internal int a()
		{
			return this.c;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0001E2CB File Offset: 0x0001C4CB
		internal void a(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0001E2D4 File Offset: 0x0001C4D4
		public void SetValue(int fieldIndex, object value)
		{
			if (this.a != null)
			{
				TimeLineField field = (TimeLineField)((IJanusTable)this.a.Table).Fields[fieldIndex];
				this.SetValue(field, value);
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0001E310 File Offset: 0x0001C510
		internal object a(object A_1)
		{
			if (A_1 is DateTime)
			{
				return A_1;
			}
			object obj = null;
			if (!JNSAP.b(A_1) && !(A_1 is DateTime))
			{
				try
				{
					return Convert.ToDateTime(obj);
				}
				catch
				{
					return obj;
				}
			}
			obj = null;
			return obj;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0001E360 File Offset: 0x0001C560
		public object GetValue(TimeLineField field)
		{
			if (this.a != null)
			{
				return this.a.GetValue(field);
			}
			return null;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0001E378 File Offset: 0x0001C578
		public object GetValue(string fieldKey)
		{
			if (this.a != null)
			{
				IJanusField janusField = ((IJanusTable)this.a.Table).Fields[fieldKey];
				if (janusField != null)
				{
					return this.a.GetValue((JanusFieldBase)janusField);
				}
			}
			return null;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001E3BC File Offset: 0x0001C5BC
		public object GetValue(int fieldIndex)
		{
			if (this.a != null)
			{
				IJanusField janusField = ((IJanusTable)this.a.Table).Fields[fieldIndex];
				return this.a.GetValue((JanusFieldBase)janusField);
			}
			return null;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0001E3FB File Offset: 0x0001C5FB
		public TimeLineFormatStyle ItemEstimatedBarFormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new TimeLineFormatStyle(this, PredefinedStyle.None);
				}
				return this.a;
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0001E418 File Offset: 0x0001C618
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemEstimatedBarFormatStyle()
		{
			if (this.a != null)
			{
				this.a = null;
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0001E429 File Offset: 0x0001C629
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemEstimatedBarFormatStyle()
		{
			return this.a != null && !this.a.c();
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0001E443 File Offset: 0x0001C643
		public TimeLineFormatStyle ItemBarFomatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new TimeLineFormatStyle(this, PredefinedStyle.None);
				}
				return this.b;
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0001E460 File Offset: 0x0001C660
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemBarFormatStyle()
		{
			if (this.b != null)
			{
				this.b = null;
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0001E471 File Offset: 0x0001C671
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemBarFormatStyle()
		{
			return this.b != null && !this.b.c();
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0001E48B File Offset: 0x0001C68B
		public TimeLineFormatStyle FormatStyle
		{
			get
			{
				if (this.c == null)
				{
					this.c = new TimeLineFormatStyle(this, PredefinedStyle.None);
				}
				return this.c;
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0001E4A8 File Offset: 0x0001C6A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			if (this.c != null)
			{
				this.c = null;
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0001E4B9 File Offset: 0x0001C6B9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.c != null && !this.c.c();
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0001E4D4 File Offset: 0x0001C6D4
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x0001E534 File Offset: 0x0001C734
		public TimeSpan Duration
		{
			get
			{
				TimeSpan result;
				try
				{
					DateTime endTime = this.EndTime;
					DateTime startTime = this.StartTime;
					if (endTime <= startTime)
					{
						result = TimeSpan.Zero;
					}
					else
					{
						this.a = endTime.Subtract(startTime);
						result = this.a;
					}
				}
				catch
				{
					result = TimeSpan.MinValue;
				}
				return result;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.EndTime = this.StartTime.AddTicks(this.a.Ticks);
					this.b();
				}
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0001E57C File Offset: 0x0001C77C
		internal TimeSpan a()
		{
			TimeSpan result;
			try
			{
				DateTime estimatedEndTime = this.EstimatedEndTime;
				DateTime estimatedStartTime = this.EstimatedStartTime;
				if (estimatedEndTime <= estimatedStartTime)
				{
					result = TimeSpan.Zero;
				}
				else
				{
					result = estimatedEndTime.Subtract(estimatedStartTime);
				}
			}
			catch
			{
				result = TimeSpan.MinValue;
			}
			return result;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0001E5D0 File Offset: 0x0001C7D0
		private object a(string A_1, object A_2)
		{
			if (!string.IsNullOrEmpty(A_1) && this.a != null)
			{
				return this.a.GetValue(A_1);
			}
			return A_2;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0001E5F0 File Offset: 0x0001C7F0
		private DateTime a(string A_1, DateTime A_2)
		{
			object obj = this.a(A_1, A_2);
			if (obj is DateTime)
			{
				return (DateTime)obj;
			}
			return A_2;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001E61B File Offset: 0x0001C81B
		private void a(string A_1, object A_2, bool A_3)
		{
			if (this.a != null && !string.IsNullOrEmpty(A_1))
			{
				if (A_3)
				{
					this.a.BeginEdit();
				}
				this.a.SetValue(A_1, A_2);
				if (A_3)
				{
					this.a.EndEdit();
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0001E656 File Offset: 0x0001C856
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x0001E680 File Offset: 0x0001C880
		public DateTime StartTime
		{
			get
			{
				if (this.TimeLine != null)
				{
					return this.a(this.TimeLine.v(), this.a);
				}
				return this.a;
			}
			set
			{
				if (this.StartTime != value)
				{
					ItemChangeCancelEventArgs itemChangeCancelEventArgs = new ItemChangeCancelEventArgs(this, ItemChange.StartTime, value);
					this.a(itemChangeCancelEventArgs);
					if (itemChangeCancelEventArgs.Cancel)
					{
						return;
					}
					value = (DateTime)itemChangeCancelEventArgs.ProposedValue;
					this.a = value;
					if (value > this.EndTime && this.EndTime == DateTime.MinValue)
					{
						this.EndTime = value;
					}
					if (this.TimeLine != null)
					{
						this.a(this.TimeLine.v(), value, true);
					}
					this.a(ItemChange.StartTime);
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0001E71E File Offset: 0x0001C91E
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x0001E748 File Offset: 0x0001C948
		public DateTime EstimatedStartTime
		{
			get
			{
				if (this.TimeLine != null)
				{
					return this.a(this.TimeLine.w(), this.b);
				}
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					ItemChangeCancelEventArgs itemChangeCancelEventArgs = new ItemChangeCancelEventArgs(this, ItemChange.EstimatedStartTime, value);
					this.a(itemChangeCancelEventArgs);
					if (itemChangeCancelEventArgs.Cancel)
					{
						return;
					}
					value = (DateTime)itemChangeCancelEventArgs.ProposedValue;
					this.b = value;
					if (value > this.d && this.d == DateTime.MinValue)
					{
						this.EstimatedEndTime = value;
					}
					if (this.TimeLine != null)
					{
						this.a(this.TimeLine.w(), value, true);
					}
					this.a(ItemChange.EstimatedStartTime);
				}
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0001E7E6 File Offset: 0x0001C9E6
		internal void a(ItemChange A_1)
		{
			if (this.TimeLine != null)
			{
				this.TimeLine.a(this, A_1);
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0001E7FD File Offset: 0x0001C9FD
		internal void a(ItemChangeCancelEventArgs A_1)
		{
			if (this.TimeLine != null)
			{
				this.TimeLine.a(A_1);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0001E813 File Offset: 0x0001CA13
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x0001E83C File Offset: 0x0001CA3C
		public DateTime EndTime
		{
			get
			{
				if (this.TimeLine != null)
				{
					return this.a(this.TimeLine.x(), this.c);
				}
				return this.c;
			}
			set
			{
				if (this.EndTime != value)
				{
					ItemChangeCancelEventArgs itemChangeCancelEventArgs = new ItemChangeCancelEventArgs(this, ItemChange.EndTime, value);
					this.a(itemChangeCancelEventArgs);
					if (itemChangeCancelEventArgs.Cancel)
					{
						return;
					}
					value = (DateTime)itemChangeCancelEventArgs.ProposedValue;
					this.c = value;
					if (value < this.StartTime)
					{
						this.StartTime = value;
					}
					if (this.TimeLine != null)
					{
						this.a(this.TimeLine.x(), value, true);
					}
					this.a(ItemChange.EndTime);
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0001E8C5 File Offset: 0x0001CAC5
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0001E8F0 File Offset: 0x0001CAF0
		public DateTime EstimatedEndTime
		{
			get
			{
				if (this.TimeLine != null)
				{
					return this.a(this.TimeLine.y(), this.d);
				}
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					ItemChangeCancelEventArgs itemChangeCancelEventArgs = new ItemChangeCancelEventArgs(this, ItemChange.EstimatedEndTime, value);
					this.a(itemChangeCancelEventArgs);
					if (itemChangeCancelEventArgs.Cancel)
					{
						return;
					}
					value = (DateTime)itemChangeCancelEventArgs.ProposedValue;
					this.d = value;
					if (value < this.b)
					{
						this.EstimatedStartTime = value;
					}
					if (this.TimeLine != null)
					{
						this.a(this.TimeLine.y(), value, true);
					}
					this.a(ItemChange.EstimatedEndTime);
				}
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0001E979 File Offset: 0x0001CB79
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x0001E9A8 File Offset: 0x0001CBA8
		public string Text
		{
			get
			{
				if (this.TimeLine != null)
				{
					return string.Concat(this.a(this.TimeLine.z(), this.b));
				}
				return this.b;
			}
			set
			{
				if (this.Text != value)
				{
					ItemChangeCancelEventArgs itemChangeCancelEventArgs = new ItemChangeCancelEventArgs(this, ItemChange.Text, value);
					this.a(itemChangeCancelEventArgs);
					if (!itemChangeCancelEventArgs.Cancel)
					{
						value = (string)itemChangeCancelEventArgs.ProposedValue;
						this.b = value;
						if (this.TimeLine != null)
						{
							this.a(this.TimeLine.z(), value, true);
						}
						this.a(ItemChange.Text);
					}
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0001EA11 File Offset: 0x0001CC11
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x0001EA19 File Offset: 0x0001CC19
		[Description("The text that is shown when the mouse hovers over this item")]
		[Localizable(true)]
		[DefaultValue("")]
		public string ToolTipText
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

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0001EA22 File Offset: 0x0001CC22
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x0001EA2A File Offset: 0x0001CC2A
		[DefaultValue("")]
		public string Comments
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
				}
			}
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0001EA44 File Offset: 0x0001CC44
		public TimeLineItem Clone()
		{
			TimeLineItem timeLineItem = this.a();
			timeLineItem.a(null);
			return timeLineItem;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0001EA60 File Offset: 0x0001CC60
		internal TimeLineItem a()
		{
			TimeLineItem timeLineItem = new TimeLineItem();
			timeLineItem.a = this.AllDayEvent;
			timeLineItem.d = this.Comments;
			timeLineItem.a = this.Duration;
			timeLineItem.c = this.EndTime;
			timeLineItem.c = new TimeLineFormatStyle(this.FormatStyle);
			timeLineItem.c.a = timeLineItem;
			timeLineItem.a = this.Image;
			timeLineItem.b = this.ImageIndex;
			timeLineItem.a = this.ImageKey;
			timeLineItem.b = new TimeLineFormatStyle(this.ItemBarFomatStyle);
			timeLineItem.a = new TimeLineFormatStyle(this.ItemEstimatedBarFormatStyle);
			timeLineItem.b.a = timeLineItem;
			timeLineItem.a.a = timeLineItem;
			timeLineItem.e = this.Key;
			timeLineItem.d = this.Selected;
			timeLineItem.a = this.StartTime;
			timeLineItem.d = this.d;
			timeLineItem.b = this.b;
			timeLineItem.h = this.h;
			timeLineItem.c = this.c;
			timeLineItem.a = this.Tag;
			timeLineItem.Text = this.Text;
			timeLineItem.c = this.ToolTipText;
			timeLineItem.a = this.a;
			timeLineItem.b = this.b;
			timeLineItem.a = this.a;
			timeLineItem.a = this.a;
			timeLineItem.b(this.c());
			timeLineItem.c(this.d());
			timeLineItem.f = this.f;
			timeLineItem.e = this.e;
			timeLineItem.g = this.g;
			timeLineItem.d = this.d;
			timeLineItem.b = this.b;
			timeLineItem.a = this.a;
			timeLineItem.a(this);
			return timeLineItem;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001EC2E File Offset: 0x0001CE2E
		internal bool b()
		{
			if (this.c && this.a != null)
			{
				return this.a.Visible;
			}
			return this.c;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0001EC52 File Offset: 0x0001CE52
		internal void b(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001EC5B File Offset: 0x0001CE5B
		internal TimeLineItem b()
		{
			return this.a;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0001EC63 File Offset: 0x0001CE63
		internal void a(TimeLineItem A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0001EC6C File Offset: 0x0001CE6C
		internal void a()
		{
			if (this.a != null)
			{
				this.b = this.a.b;
				this.c = this.a.c;
				this.h = this.a.h;
				this.a = this.a.a;
				this.a = this.a.a;
				this.b(this.a.c());
				this.c(this.a.d());
				this.a = this.a.StartTime;
				this.c = this.a.EndTime;
				this.b = this.a.EstimatedStartTime;
				this.d = this.a.EstimatedEndTime;
			}
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001ED40 File Offset: 0x0001CF40
		public void Move(DateTime startTime, DateTime endTime)
		{
			if (endTime < startTime)
			{
				throw new InvalidOperationException();
			}
			ItemChange itemChange = ItemChange.StartTimeEndTime;
			ItemChangeCancelEventArgs itemChangeCancelEventArgs = new ItemChangeCancelEventArgs(this, itemChange, startTime);
			this.a(itemChangeCancelEventArgs);
			if (!itemChangeCancelEventArgs.Cancel)
			{
				startTime = (DateTime)itemChangeCancelEventArgs.ProposedValue;
				this.a = startTime;
				this.c = endTime;
				if (this.TimeLine != null && this.a != null)
				{
					this.a.BeginEdit();
					if (startTime < this.EndTime)
					{
						if (!string.IsNullOrEmpty(this.TimeLine.v()))
						{
							this.a.SetValue(this.TimeLine.v(), startTime);
						}
						if (!string.IsNullOrEmpty(this.TimeLine.x()))
						{
							this.a.SetValue(this.TimeLine.x(), endTime);
						}
					}
					else
					{
						if (!string.IsNullOrEmpty(this.TimeLine.x()))
						{
							this.a.SetValue(this.TimeLine.x(), endTime);
						}
						if (!string.IsNullOrEmpty(this.TimeLine.v()))
						{
							this.a.SetValue(this.TimeLine.v(), startTime);
						}
					}
					this.a.EndEdit();
				}
				this.a(itemChange);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0001EE94 File Offset: 0x0001D094
		public object DataRow
		{
			get
			{
				if (this.b() != null)
				{
					return this.b().DataRow;
				}
				if (this.a != null)
				{
					return this.a.DataRow;
				}
				return null;
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0001EEBF File Offset: 0x0001D0BF
		internal int b()
		{
			if (this.a != null)
			{
				return this.a.RecordPosition;
			}
			return -1;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x0001EED6 File Offset: 0x0001D0D6
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x0001EEDE File Offset: 0x0001D0DE
		public string Key
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x0001EEE7 File Offset: 0x0001D0E7
		public TimeLine TimeLine
		{
			get
			{
				if (this.a != null)
				{
					return this.a.TimeLine;
				}
				return null;
			}
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001EF00 File Offset: 0x0001D100
		internal void a(double A_1)
		{
			RectangleF a_ = this.a;
			a_.X = (float)A_1;
			a_.Height = 7f;
			a_.Width = (float)this.d;
			Rectangle rectangle = JNSAP.a(a_);
			if (rectangle.Width <= 0 && this.EstimatedEndTime != DateTime.MinValue)
			{
				rectangle.Width = 1;
			}
			else if (rectangle.Width < 0)
			{
				rectangle.Width = 0;
			}
			this.b = rectangle;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001EF80 File Offset: 0x0001D180
		internal void b(double A_1)
		{
			RectangleF a_ = this.a;
			TimeLine timeLine = this.TimeLine;
			if (timeLine == null && this.a != null)
			{
				timeLine = this.a.TimeLine;
			}
			if (timeLine != null && timeLine.ShowItemsEstimatedDurationBar)
			{
				a_.Y += 8f;
			}
			a_.X = (float)A_1;
			a_.Height = 7f;
			a_.Width = (float)this.g;
			Rectangle rectangle = JNSAP.a(a_);
			if (rectangle.Width <= 0)
			{
				rectangle.Width = 1;
			}
			this.a = rectangle;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0001F013 File Offset: 0x0001D213
		internal int c()
		{
			return this.d;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001F01B File Offset: 0x0001D21B
		internal void b(int A_1)
		{
			this.d = A_1;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0001F024 File Offset: 0x0001D224
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0001F02C File Offset: 0x0001D22C
		public bool Selected
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					if (this.TimeLine != null && this.d)
					{
						this.TimeLine.b(this);
					}
					this.d = value;
					if (this.TimeLine != null && this.d)
					{
						this.TimeLine.a(this);
					}
				}
			}
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001F081 File Offset: 0x0001D281
		private void b()
		{
			if (this.a != null)
			{
				this.a.TimeLine.Invalidate();
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0001F09C File Offset: 0x0001D29C
		public TimeLineGroupRow ParentRow
		{
			get
			{
				if (this.TimeLine != null)
				{
					JanusRow janusRow = this.TimeLine.ai().FindDataRow(this.DataRow);
					if (janusRow != null)
					{
						return this.TimeLine.c(janusRow.ParentRow);
					}
				}
				return null;
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0001F0DE File Offset: 0x0001D2DE
		internal int d()
		{
			return this.e;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001F0E6 File Offset: 0x0001D2E6
		internal void c(int A_1)
		{
			this.e = A_1;
		}

		// Token: 0x0400016C RID: 364
		internal JanusRow a;

		// Token: 0x0400016D RID: 365
		private bool a;

		// Token: 0x0400016E RID: 366
		private object a;

		// Token: 0x0400016F RID: 367
		internal int a = -1;

		// Token: 0x04000170 RID: 368
		private Image a;

		// Token: 0x04000171 RID: 369
		private int b = -1;

		// Token: 0x04000172 RID: 370
		private string a = global::a.a("");

		// Token: 0x04000173 RID: 371
		private bool b = true;

		// Token: 0x04000174 RID: 372
		private int c;

		// Token: 0x04000175 RID: 373
		private TimeLineFormatStyle a;

		// Token: 0x04000176 RID: 374
		private TimeLineFormatStyle b;

		// Token: 0x04000177 RID: 375
		private TimeLineFormatStyle c;

		// Token: 0x04000178 RID: 376
		internal TimeSpan a = TimeSpan.Zero;

		// Token: 0x04000179 RID: 377
		private DateTime a = DateTime.MinValue;

		// Token: 0x0400017A RID: 378
		private DateTime b = DateTime.MinValue;

		// Token: 0x0400017B RID: 379
		private DateTime c = DateTime.MinValue;

		// Token: 0x0400017C RID: 380
		internal DateTime d = DateTime.MinValue;

		// Token: 0x0400017D RID: 381
		private string b = global::a.a("");

		// Token: 0x0400017E RID: 382
		private string c = global::a.a("");

		// Token: 0x0400017F RID: 383
		private string d = global::a.a("");

		// Token: 0x04000180 RID: 384
		private bool c = true;

		// Token: 0x04000181 RID: 385
		private TimeLineItem a;

		// Token: 0x04000182 RID: 386
		private string e = global::a.a("");

		// Token: 0x04000183 RID: 387
		internal TimeLineItemCollection a;

		// Token: 0x04000184 RID: 388
		internal double a;

		// Token: 0x04000185 RID: 389
		internal double b;

		// Token: 0x04000186 RID: 390
		internal double c;

		// Token: 0x04000187 RID: 391
		internal double d;

		// Token: 0x04000188 RID: 392
		internal double e;

		// Token: 0x04000189 RID: 393
		internal double f;

		// Token: 0x0400018A RID: 394
		internal double g;

		// Token: 0x0400018B RID: 395
		internal double h;

		// Token: 0x0400018C RID: 396
		internal Rectangle a = Rectangle.Empty;

		// Token: 0x0400018D RID: 397
		internal RectangleF a = Rectangle.Empty;

		// Token: 0x0400018E RID: 398
		internal Rectangle b = Rectangle.Empty;

		// Token: 0x0400018F RID: 399
		private int d;

		// Token: 0x04000190 RID: 400
		internal bool d;

		// Token: 0x04000191 RID: 401
		private int e;
	}
}
