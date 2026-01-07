using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200006A RID: 106
	public class GridEXDropDownCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x0006A066 File Offset: 0x00068266
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0006A069 File Offset: 0x00068269
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x0006A06C File Offset: 0x0006826C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗ");
			}
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0006A078 File Offset: 0x00068278
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗ") + num])
			{
				GridEXDropDown gridEXDropDown = new GridEXDropDown();
				base.List.Add(gridEXDropDown);
				num++;
				propertyValue.DeserializeObject(gridEXDropDown);
			}
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x0006A0E4 File Offset: 0x000682E4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXDropDown value = (GridEXDropDown)obj;
				info.AddValue(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗ") + num, value);
				num++;
			}
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x0006A154 File Offset: 0x00068354
		internal GridEXDropDownCollection(GridEX owner)
		{
			this.a = owner;
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x0006A163 File Offset: 0x00068363
		public GridEX GridEX
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0006A16B File Offset: 0x0006836B
		public GridEXDropDown Add()
		{
			return this.Add(global::a.a(""));
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0006A180 File Offset: 0x00068380
		public GridEXDropDown Add(string key)
		{
			GridEXDropDown gridEXDropDown = new GridEXDropDown();
			gridEXDropDown.Key = key;
			this.a(gridEXDropDown);
			return gridEXDropDown;
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0006A1A2 File Offset: 0x000683A2
		internal void a(GridEXDropDown A_1)
		{
			base.List.Add(A_1);
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x0006A1B4 File Offset: 0x000683B4
		public void AddRange(GridEXDropDown[] dropDowns)
		{
			for (int i = 0; i < dropDowns.Length; i++)
			{
				base.List.Add(dropDowns[i]);
			}
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x0006A1E0 File Offset: 0x000683E0
		protected override void OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			GridEXDropDown gridEXDropDown = (GridEXDropDown)value;
			if (gridEXDropDown.a != null)
			{
				MessageBox.Show(global::a.a("ᓘᓠᓗᓎᓛᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓒᓜᒉᓗᓘᓝᒉᓗᓞᓕᓕ"));
				throw new InvalidOperationException();
			}
			if (gridEXDropDown.a is MultiColumnCombo)
			{
				MessageBox.Show(global::a.a("ᓘᓠᓗᓎᓛᒉᓒᓜᒉᓌᓘᓖᓋᓘ"));
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0006A240 File Offset: 0x00068440
		protected override void OnInsertComplete(int index, object value)
		{
			GridEXDropDown gridEXDropDown = (GridEXDropDown)value;
			gridEXDropDown.Location = new Point(-10000, -10000);
			this.a.Controls.Add(gridEXDropDown);
			gridEXDropDown.a = this;
			gridEXDropDown.a(this.a.i());
		}

		// Token: 0x17000376 RID: 886
		public GridEXDropDown this[int index]
		{
			get
			{
				return (GridEXDropDown)base.List[index];
			}
		}

		// Token: 0x17000377 RID: 887
		public GridEXDropDown this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					GridEXDropDown gridEXDropDown = (GridEXDropDown)obj;
					if (string.Compare(key, gridEXDropDown.Key, true) == 0)
					{
						return gridEXDropDown;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x0006A310 File Offset: 0x00068510
		public void Remove(GridEXDropDown dropDown)
		{
			base.List.Remove(dropDown);
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0006A31E File Offset: 0x0006851E
		public int IndexOf(GridEXDropDown dropDown)
		{
			return base.List.IndexOf(dropDown);
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x0006A32C File Offset: 0x0006852C
		protected override void OnClear()
		{
			if (this.a != null)
			{
				for (int num = base.Count - 1; num == 0; num--)
				{
					GridEXDropDown gridEXDropDown = this[num];
					gridEXDropDown.a = null;
					gridEXDropDown.Dispose();
				}
			}
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x0006A368 File Offset: 0x00068568
		protected override void OnClearComplete()
		{
			if (this.a != null)
			{
				this.a.bn();
			}
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x0006A380 File Offset: 0x00068580
		protected override void OnRemoveComplete(int index, object value)
		{
			if (this.a != null)
			{
				GridEXDropDown gridEXDropDown = (GridEXDropDown)value;
				gridEXDropDown.a = null;
				gridEXDropDown.Dispose();
				this.a.bn();
			}
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x0006A3B4 File Offset: 0x000685B4
		public bool Contains(string key)
		{
			foreach (object obj in base.List)
			{
				GridEXDropDown gridEXDropDown = (GridEXDropDown)obj;
				if (string.Compare(gridEXDropDown.Key, key, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000570 RID: 1392
		private GridEX a;
	}
}
