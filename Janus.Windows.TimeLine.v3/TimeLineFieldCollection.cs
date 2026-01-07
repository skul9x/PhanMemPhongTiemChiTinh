using System;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200002A RID: 42
	public class TimeLineFieldCollection : JanusFieldCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00026431 File Offset: 0x00024631
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00026434 File Offset: 0x00024634
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x00026437 File Offset: 0x00024637
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒯᓒᓎᓕᓍ");
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00026444 File Offset: 0x00024644
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒯᓒᓎᓕᓍ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒯᓒᓎᓕᓍ") + num])
			{
				TimeLineField field = new TimeLineField();
				base.BaseAdd(field);
				num++;
			}
			num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒯᓒᓎᓕᓍ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒯᓒᓎᓕᓍ") + num])
			{
				propertyValue.DeserializeObject(this[num]);
				this.TimeLine.a(this[num], EditType.Add);
				num++;
			}
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0002650C File Offset: 0x0002470C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				TimeLineField value = (TimeLineField)obj;
				info.AddValue(global::a.a("ᒯᓒᓎᓕᓍ") + num, value);
				num++;
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0002657C File Offset: 0x0002477C
		internal TimeLineFieldCollection(JNSK table) : base(table)
		{
			this.a = table;
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x00026593 File Offset: 0x00024793
		public TimeLine TimeLine
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a();
				}
				return null;
			}
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x000265AA File Offset: 0x000247AA
		public void Add(TimeLineField field)
		{
			base.BaseAdd(field);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x000265B4 File Offset: 0x000247B4
		public void AddRange(TimeLineField[] fields)
		{
			this.a = false;
			for (int i = 0; i < fields.Length; i++)
			{
				this.Add(fields[i]);
			}
			this.a = true;
			this.a(null, EditType.Clear);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x000265EE File Offset: 0x000247EE
		public void Remove(TimeLineField field)
		{
			base.BaseRemove(field);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x000265F7 File Offset: 0x000247F7
		public bool Contains(TimeLineField field)
		{
			return base.List.Contains(field);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00026608 File Offset: 0x00024808
		public bool Contains(string fieldKey)
		{
			foreach (object obj in this)
			{
				TimeLineField timeLineField = (TimeLineField)obj;
				if (string.Compare(timeLineField.Key, fieldKey, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0002666C File Offset: 0x0002486C
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			if (this.TimeLine != null)
			{
				this.TimeLine.a(null);
			}
			this.a(null, EditType.Clear);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00026690 File Offset: 0x00024890
		internal void a(TimeLineField[] A_1)
		{
			base.BaseReplaceElements(A_1);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0002669C File Offset: 0x0002489C
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			TimeLineField timeLineField = (TimeLineField)value;
			if (timeLineField.ItemsImage && this.TimeLine != null)
			{
				this.TimeLine.a(timeLineField);
			}
			if (timeLineField.DataMemberMapping == DataMemberMapping.Custom)
			{
				this.a(timeLineField, EditType.Add);
				return;
			}
			timeLineField.d();
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x000266EC File Offset: 0x000248EC
		protected override void OnRemoveComplete(int index, object value)
		{
			TimeLineField timeLineField = (TimeLineField)value;
			if (timeLineField.ItemsImage && this.TimeLine != null)
			{
				this.TimeLine.a(null);
			}
			base.OnRemoveComplete(index, value);
			if (timeLineField.DataMemberMapping == DataMemberMapping.Custom)
			{
				this.a(timeLineField, EditType.Remove);
			}
		}

		// Token: 0x17000126 RID: 294
		public TimeLineField this[int index]
		{
			get
			{
				return (TimeLineField)base.BaseGet(index);
			}
		}

		// Token: 0x17000127 RID: 295
		public TimeLineField this[string key]
		{
			get
			{
				return (TimeLineField)base.BaseGet(key);
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00026751 File Offset: 0x00024951
		internal void a(TimeLineField A_1, EditType A_2)
		{
			if (this.a && this.TimeLine != null)
			{
				this.TimeLine.a(A_1, A_2);
			}
		}

		// Token: 0x0400025A RID: 602
		private JNSK a;

		// Token: 0x0400025B RID: 603
		private bool a = true;
	}
}
