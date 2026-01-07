using System;
using System.Collections;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200005B RID: 91
	public class GridEXFormatStyleCollection : CollectionBase, IFormatStyleOwner, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x00060E3F File Offset: 0x0005F03F
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x00060E42 File Offset: 0x0005F042
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00060E45 File Offset: 0x0005F045
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒼᓝᓢᓕᓎ");
			}
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00060E54 File Offset: 0x0005F054
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒼᓝᓢᓕᓎ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒼᓝᓢᓕᓎ") + num])
			{
				GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle();
				base.InnerList.Add(gridEXFormatStyle);
				gridEXFormatStyle.a = this;
				num++;
				propertyValue.DeserializeObject(gridEXFormatStyle);
			}
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00060ECC File Offset: 0x0005F0CC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXFormatStyle value = (GridEXFormatStyle)obj;
				info.AddValue(global::a.a("ᒼᓝᓢᓕᓎ") + num, value);
				num++;
			}
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x00060F3C File Offset: 0x0005F13C
		internal GridEXFormatStyleCollection(GridEX owner)
		{
			this.a = owner;
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00060F4C File Offset: 0x0005F14C
		public GridEXFormatStyle Add()
		{
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle();
			this.Add(gridEXFormatStyle);
			return gridEXFormatStyle;
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00060F67 File Offset: 0x0005F167
		internal GridEX a()
		{
			return this.a;
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00060F6F File Offset: 0x0005F16F
		public void Add(GridEXFormatStyle formatStyle)
		{
			base.List.Add(formatStyle);
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x00060F80 File Offset: 0x0005F180
		public void AddRange(GridEXFormatStyle[] formatStyles)
		{
			foreach (GridEXFormatStyle value in formatStyles)
			{
				base.List.Add(value);
			}
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00060FAC File Offset: 0x0005F1AC
		protected override void OnInsert(int index, object value)
		{
			if (!(value is GridEXFormatStyle))
			{
				throw new InvalidOperationException();
			}
			GridEXFormatStyle gridEXFormatStyle = (GridEXFormatStyle)value;
			if (gridEXFormatStyle.a != null)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x00060FDC File Offset: 0x0005F1DC
		protected override void OnInsertComplete(int index, object value)
		{
			((GridEXFormatStyle)value).a = this;
		}

		// Token: 0x17000335 RID: 821
		public GridEXFormatStyle this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					GridEXFormatStyle gridEXFormatStyle = (GridEXFormatStyle)obj;
					if (gridEXFormatStyle.Key == key)
					{
						return gridEXFormatStyle;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17000336 RID: 822
		public GridEXFormatStyle this[int index]
		{
			get
			{
				return (GridEXFormatStyle)base.InnerList[index];
			}
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00061067 File Offset: 0x0005F267
		public void Remove(GridEXFormatStyle formatStyle)
		{
			base.List.Remove(formatStyle);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00061078 File Offset: 0x0005F278
		protected override void OnRemoveComplete(int index, object value)
		{
			GridEXFormatStyle gridEXFormatStyle = (GridEXFormatStyle)value;
			gridEXFormatStyle.a = null;
			this.a().bm();
			this.a();
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x000610A4 File Offset: 0x0005F2A4
		protected override void OnClear()
		{
			base.OnClear();
			foreach (object obj in this)
			{
				GridEXFormatStyle gridEXFormatStyle = (GridEXFormatStyle)obj;
				gridEXFormatStyle.a = null;
			}
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00061100 File Offset: 0x0005F300
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.a().bm();
			this.a();
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00061119 File Offset: 0x0005F319
		public int IndexOf(GridEXFormatStyle formatStyle)
		{
			return base.InnerList.IndexOf(formatStyle);
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00061127 File Offset: 0x0005F327
		internal void a()
		{
			if (this.a != null)
			{
				this.a.n();
			}
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0006113C File Offset: 0x0005F33C
		void IFormatStyleOwner.InvalidateFormatStyleLayout()
		{
			this.a();
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x00061144 File Offset: 0x0005F344
		GridEX IFormatStyleOwner.GridEX
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040004E2 RID: 1250
		internal GridEX a;
	}
}
