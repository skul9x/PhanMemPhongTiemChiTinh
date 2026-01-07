using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000076 RID: 118
	public class GridEXColumnSet : IFormatStyleOwner, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000389 RID: 905
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x0006B7B4 File Offset: 0x000699B4
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x0006B7BC File Offset: 0x000699BC
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x0006B7BF File Offset: 0x000699BF
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x0006B7C4 File Offset: 0x000699C4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.c = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒼᓒᓣᓎ"), typeof(bool), true);
			this.d = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒭᓛᓊᓐ"), typeof(bool), true);
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓊᓙᓝᓒᓘᓗ"), typeof(string), string.Empty);
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒽᓘᓘᓕᒽᓒᓙ"), typeof(string), string.Empty);
			this.a = (TextAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TextAlignment), TextAlignment.Empty);
			this.e = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), string.Empty);
			this.b = (TextAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TextAlignment), TextAlignment.Empty);
			this.d = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓘᓜᓒᓝᓒᓘᓗ"), typeof(int), -1);
			this.e = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓑᓘᓠᒲᓗᒯᓒᓎᓕᓍᒬᓑᓘᓘᓜᓎᓛ"), typeof(bool), true);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.f = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓞᓖᓗᒬᓘᓞᓗᓝ"), typeof(int), 2);
			this.a = new int[this.f];
			this.HeaderStyle = null;
			PropertyValue propertyValue = info[global::a.a("ᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎ")];
			if (propertyValue == null)
			{
				if (this.a() != null)
				{
					int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
					if (num > 0 && num < this.a().FormatStyles.Count)
					{
						this.HeaderStyle = this.a().FormatStyles[num];
					}
				}
			}
			else
			{
				propertyValue.DeserializeObject(this.a);
			}
			for (int i = 0; i < this.a.Length; i++)
			{
				this.a[i] = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓞᓖᓗᓀᓒᓍᓝᓑ") + i, typeof(int), 100);
			}
			this.c();
			if (this.Table != null)
			{
				int num2 = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓝᓛᓒᓎᓜᒬᓘᓞᓗᓝ"), typeof(int), 0);
				for (int j = 0; j < num2; j++)
				{
					int num3 = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ") + j, typeof(int), -1);
					if (num3 >= 0 && num3 < this.Table.Columns.Count)
					{
						int row = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓘᓠ") + j, typeof(int), -1);
						int col = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕ") + j, typeof(int), -1);
						int rowSpan = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓘᓠᒼᓙᓊᓗ") + j, typeof(int), -1);
						int colSpan = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᒼᓙᓊᓗ") + j, typeof(int), -1);
						try
						{
							this.Add(this.Table.Columns[num3], row, col, rowSpan, colSpan);
						}
						catch
						{
						}
					}
				}
			}
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x0006BC80 File Offset: 0x00069E80
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (!this.c)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒼᓒᓣᓎ"), this.c);
			}
			if (!this.d)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒭᓛᓊᓐ"), this.d);
			}
			if (this.b != string.Empty)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗ"), this.b);
			}
			if (this.f != 2)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒬᓘᓞᓗᓝ"), this.f);
			}
			if (this.a != TextAlignment.Empty)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.e != -1)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.e);
			}
			if (this.c.Length > 0)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒴᓎᓢ"), this.c);
			}
			if (this.b != TextAlignment.Empty)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (this.d != -1)
			{
				info.AddValue(global::a.a("ᒹᓘᓜᓒᓝᓒᓘᓗ"), this.d);
			}
			if (!this.e)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒲᓗᒯᓒᓎᓕᓍᒬᓑᓘᓘᓜᓎᓛ"), this.e);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.a);
			}
			if (this.d != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒽᓘᓘᓕᒽᓒᓙ"), this.d);
			}
			if (this.a != null)
			{
				if (this.a.a == this)
				{
					if (!this.a.b())
					{
						info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎ"), this.a);
					}
				}
				else if (this.a() != null)
				{
					int num = this.a().FormatStyles.IndexOf(this.HeaderStyle);
					info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num);
				}
			}
			for (int i = 0; i < this.f; i++)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᓀᓒᓍᓝᓑ") + i, this.a[i]);
			}
			GridEXTable table = this.Table;
			if (table != null)
			{
				int num2 = 0;
				foreach (object obj in this.Table.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.ColumnSet == this)
					{
						num2++;
					}
				}
				if (num2 > 0)
				{
					info.AddValue(global::a.a("ᒮᓗᓝᓛᓒᓎᓜᒬᓘᓞᓗᓝ"), num2);
					int num3 = 0;
					foreach (object obj2 in this.Table.Columns)
					{
						GridEXColumn gridEXColumn2 = (GridEXColumn)obj2;
						if (gridEXColumn2.ColumnSet == this)
						{
							info.AddValue(global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ") + num3, gridEXColumn2.Index);
							info.AddValue(global::a.a("ᒻᓘᓠ") + num3, gridEXColumn2.j);
							info.AddValue(global::a.a("ᒬᓘᓕ") + num3, gridEXColumn2.k);
							info.AddValue(global::a.a("ᒻᓘᓠᒼᓙᓊᓗ") + num3, gridEXColumn2.m);
							info.AddValue(global::a.a("ᒬᓘᓕᒼᓙᓊᓗ") + num3, gridEXColumn2.l);
							num3++;
						}
					}
				}
			}
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x0006C0D4 File Offset: 0x0006A2D4
		public GridEXColumnSet()
		{
			this.b = GridEXColumnSet.a;
			this.d = GridEXColumnSet.c;
			this.f = 2;
			this.a = new int[]
			{
				100,
				100
			};
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x0006C186 File Offset: 0x0006A386
		internal GridEXColumnSetCollection a()
		{
			return this.a;
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x0006C18E File Offset: 0x0006A38E
		internal void a(GridEXColumnSetCollection A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.d();
				if (this.a == null)
				{
					this.b = GridEXColumnSet.a;
				}
			}
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x0006C1B9 File Offset: 0x0006A3B9
		internal GridEX a()
		{
			if (this.a == null)
			{
				return null;
			}
			return this.a.a();
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0006C1D0 File Offset: 0x0006A3D0
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x0006C1D8 File Offset: 0x0006A3D8
		[Description("The key used to identify an object in a colletion.")]
		[DefaultValue("")]
		public string Key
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

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0006C1E1 File Offset: 0x0006A3E1
		[Browsable(false)]
		public GridEXTable Table
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.a;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x0006C1F8 File Offset: 0x0006A3F8
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0006C200 File Offset: 0x0006A400
		// (set) Token: 0x060010A8 RID: 4264 RVA: 0x0006C208 File Offset: 0x0006A408
		[DefaultValue("")]
		[Description("The text displayed in the column set header.")]
		public string Caption
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value != this.b)
				{
					this.b = value;
				}
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0006C21F File Offset: 0x0006A41F
		// (set) Token: 0x060010AA RID: 4266 RVA: 0x0006C228 File Offset: 0x0006A428
		[Browsable(false)]
		public int Position
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.a == null)
				{
					throw new InvalidOperationException();
				}
				if (value < 0 || value >= this.a.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.d)
				{
					this.a.a(this.d);
					this.a.b(value);
					this.d = value;
					this.a.d();
					this.a();
				}
			}
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x0006C299 File Offset: 0x0006A499
		internal void a()
		{
			if (this.a != null)
			{
				this.a.a();
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x060010AC RID: 4268 RVA: 0x0006C2AE File Offset: 0x0006A4AE
		// (set) Token: 0x060010AD RID: 4269 RVA: 0x0006C2B6 File Offset: 0x0006A4B6
		[DefaultValue(true)]
		[Description("Indicates whether the column set is visible or hidden.")]
		public bool Visible
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					if (this.a() != null)
					{
						this.a().a(this);
					}
					this.a();
					this.b();
				}
			}
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x0006C2E8 File Offset: 0x0006A4E8
		private void b()
		{
			if (this.a() != null && this.a().ColumnAutoResize)
			{
				this.Table.d = true;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0006C30B File Offset: 0x0006A50B
		// (set) Token: 0x060010B0 RID: 4272 RVA: 0x0006C328 File Offset: 0x0006A528
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		[Description("Format settings used to draw the header of the column.")]
		public GridEXFormatStyle HeaderStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (value != this.a)
				{
					if (value.a())
					{
						if (this.a() == null || this.a() != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.a != null && this.a.a == this)
					{
						this.a.a = null;
					}
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0006C3B0 File Offset: 0x0006A5B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeaderStyle()
		{
			this.HeaderStyle = null;
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0006C3B9 File Offset: 0x0006A5B9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeaderStyle()
		{
			return this.a != null && (this.a.a != this || !this.a.b());
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0006C3E3 File Offset: 0x0006A5E3
		// (set) Token: 0x060010B4 RID: 4276 RVA: 0x0006C3EB File Offset: 0x0006A5EB
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Description("The image list index value of the image displayed on the header.")]
		[TypeConverter(typeof(ImageIndexConverter))]
		public int HeaderImageIndex
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value != this.e)
				{
					this.e = value;
					if (this.e != -1)
					{
						this.c = global::a.a("");
					}
					this.a();
				}
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0006C41C File Offset: 0x0006A61C
		// (set) Token: 0x060010B6 RID: 4278 RVA: 0x0006C424 File Offset: 0x0006A624
		[DefaultValue("")]
		[TypeConverter(typeof(ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Description("The key of the image displayed on the header.")]
		public string HeaderImageKey
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.c != value)
				{
					this.c = value;
					if (this.c.Length > 0)
					{
						this.e = -1;
					}
					this.a();
				}
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0006C470 File Offset: 0x0006A670
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x0006C478 File Offset: 0x0006A678
		[DefaultValue(2)]
		[Description("The number of layout columns in the column set.")]
		public int ColumnCount
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.f)
				{
					int[] array = new int[value];
					for (int i = this.f; i < value; i++)
					{
						array[i] = 100;
					}
					int num = 0;
					while (num < this.f && num < value)
					{
						array[num] = this.a[num];
						num++;
					}
					this.a = array;
					this.f = value;
					this.c();
					this.h = -1;
					this.g();
					this.a();
				}
			}
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0006C4FC File Offset: 0x0006A6FC
		private void c()
		{
			try
			{
				if (this.Table == null)
				{
					this.Clear();
					this.a = null;
				}
				else
				{
					int columnSetRowCount = this.Table.ColumnSetRowCount;
					GridEXColumn[,] array = new GridEXColumn[columnSetRowCount, this.f];
					if (this.a != null)
					{
						ArrayList arrayList = new ArrayList();
						for (int i = 0; i < this.a.GetLength(0); i++)
						{
							for (int j = 0; j < this.a.GetLength(1); j++)
							{
								if (this.a[i, j] != null)
								{
									arrayList.Add(this.a[i, j]);
									this.a[i, j].a = null;
								}
							}
						}
						int length = this.a.GetLength(1);
						int num = this.a.GetLength(0);
						if (length > this.f)
						{
							length = this.f;
						}
						if (num > columnSetRowCount)
						{
							num = columnSetRowCount;
						}
						for (int k = 0; k < length; k++)
						{
							for (int l = 0; l < num; l++)
							{
								array[l, k] = this.a[l, k];
							}
						}
						foreach (object obj in arrayList)
						{
							GridEXColumn gridEXColumn = (GridEXColumn)obj;
							if (gridEXColumn.j < num && gridEXColumn.k < length)
							{
								if (gridEXColumn.j + gridEXColumn.m > this.Table.ColumnSetRowCount)
								{
									gridEXColumn.m = this.Table.ColumnSetRowCount - gridEXColumn.j;
								}
								if (gridEXColumn.k + gridEXColumn.l > this.f)
								{
									gridEXColumn.l = this.f - gridEXColumn.k;
								}
								gridEXColumn.a = this;
							}
						}
						foreach (object obj2 in arrayList)
						{
							GridEXColumn gridEXColumn2 = (GridEXColumn)obj2;
							if (gridEXColumn2.a == null)
							{
								gridEXColumn2.f();
							}
							else
							{
								gridEXColumn2.i = this.a(gridEXColumn2.k, gridEXColumn2.l);
							}
						}
						arrayList.Clear();
						arrayList = null;
					}
					this.a = array;
				}
			}
			catch
			{
			}
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0006C7AC File Offset: 0x0006A9AC
		private int a(int A_1, int A_2)
		{
			int num = 0;
			if (this.a != null)
			{
				for (int i = A_1; i < A_1 + A_2; i++)
				{
					num += this.a[i];
				}
			}
			return num;
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0006C7DD File Offset: 0x0006A9DD
		public int GetColumnWidth(int column)
		{
			return this.a[column];
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0006C7E7 File Offset: 0x0006A9E7
		public void SetColumnWidth(int column, int width)
		{
			this.a(column, width);
			this.h = -1;
			this.g();
			this.b();
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x0006C804 File Offset: 0x0006AA04
		private void a(int A_1, int A_2)
		{
			if (this.Table != null)
			{
				int num = A_2 - this.a[A_1];
				for (int i = 0; i < this.Table.ColumnSetRowCount; i++)
				{
					if (this.a[i, A_1] != null && this.a[i, A_1].j == i)
					{
						this.a[i, A_1].i += num;
					}
				}
				this.a[A_1] = A_2;
				this.b();
			}
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0006C888 File Offset: 0x0006AA88
		private void a(GridEXColumn A_1, int A_2, int A_3, int A_4, int A_5)
		{
			for (int i = A_2; i < A_2 + A_4; i++)
			{
				for (int j = A_3; j < A_3 + A_5; j++)
				{
					this.a[i, j] = A_1;
				}
			}
			A_1.a = this;
			A_1.i = this.a(A_3, A_5);
			A_1.j = A_2;
			A_1.k = A_3;
			A_1.m = A_4;
			A_1.l = A_5;
			if (this.a != null)
			{
				this.a().d();
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0006C908 File Offset: 0x0006AB08
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x0006C91E File Offset: 0x0006AB1E
		[Description("The width of the column set in pixels.")]
		public int Width
		{
			get
			{
				if (!this.b)
				{
					this.g();
				}
				return this.g;
			}
			set
			{
				if (value < 0 && value != -1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.h || value == -1)
				{
					this.h = value;
					this.b = false;
					this.g();
					this.a();
					this.b();
				}
			}
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0006C95C File Offset: 0x0006AB5C
		private void d()
		{
			if (this.Table == null)
			{
				this.Clear();
				return;
			}
			this.c();
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0006C980 File Offset: 0x0006AB80
		internal void e()
		{
			this.c();
		}

		// Token: 0x17000397 RID: 919
		public GridEXColumn this[int row, int column]
		{
			get
			{
				if (this.a == null)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.a[row, column];
			}
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0006C9A5 File Offset: 0x0006ABA5
		public void Add(GridEXColumn column, int row, int col)
		{
			this.Add(column, row, col, 1, 1);
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0006C9B4 File Offset: 0x0006ABB4
		public void Add(GridEXColumn column, int row, int col, int rowSpan, int colSpan)
		{
			if (column == null)
			{
				throw new ArgumentNullException();
			}
			if (this.Table == null || column.Table != this.Table)
			{
				throw new InvalidOperationException();
			}
			if (column.a != null)
			{
				column.a.Remove(column);
			}
			if (row > this.Table.ColumnSetRowCount - 1 || rowSpan < 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (row + rowSpan > this.Table.ColumnSetRowCount)
			{
				rowSpan = this.Table.ColumnSetRowCount - row;
			}
			if (col > this.f - 1 || colSpan < 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (col + colSpan > this.f)
			{
				colSpan = this.f - col;
			}
			this.a(column, row, col, rowSpan, colSpan);
			this.b = false;
			this.a();
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0006CA7C File Offset: 0x0006AC7C
		public void Remove(GridEXColumn column)
		{
			if (column == null)
			{
				throw new ArgumentNullException();
			}
			if (this.a == null || column.a != this)
			{
				throw new InvalidOperationException();
			}
			for (int i = column.j; i < column.j + column.m; i++)
			{
				for (int j = column.k; j < column.k + column.l; j++)
				{
					this.a[i, j] = null;
				}
			}
			column.f();
			this.a().d();
			this.a();
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0006CB08 File Offset: 0x0006AD08
		public void Clear()
		{
			if (this.a != null)
			{
				for (int i = 0; i < this.a.GetLength(0); i++)
				{
					for (int j = 0; j < this.a.GetLength(1); j++)
					{
						if (this.a[i, j] != null)
						{
							this.a[i, j].f();
							this.a[i, j] = null;
						}
					}
				}
			}
			if (this.a != null)
			{
				this.a().d();
			}
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0006CB90 File Offset: 0x0006AD90
		internal void f()
		{
			if (this.a != null)
			{
				for (int i = 0; i < this.a.GetLength(0); i++)
				{
					for (int j = 0; j < this.a.GetLength(1); j++)
					{
						if (this.a[i, j] != null)
						{
							this.a[i, j].i = this.a(this.a[i, j].k, this.a[i, j].l);
						}
					}
				}
			}
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0006CC20 File Offset: 0x0006AE20
		internal void g()
		{
			this.b = true;
			int num = 0;
			if (this.a != null)
			{
				if (this.h == -1)
				{
					num = this.a(0, this.f);
				}
				else
				{
					if (this.h < this.f * 8)
					{
						this.h = this.f * 8;
					}
					int[] array = new int[this.f];
					for (int i = 0; i < this.f; i++)
					{
						array[i] = this.a[i];
					}
					int num2 = this.a(0, this.f);
					int num3 = 0;
					int num4 = this.h - num2;
					for (int j = 0; j < this.f; j++)
					{
						int num5 = (int)((float)num4 * (float)array[j] / (float)num2);
						if (array[j] + num5 < 8)
						{
							num5 = 8 - array[j];
						}
						array[j] += num5;
						num3 += num5;
					}
					array[this.f - 1] += num4 - num3;
					for (int k = 0; k < this.f; k++)
					{
						this.a(k, array[k]);
					}
					num = this.h;
				}
			}
			this.g = num;
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x0006CD5F File Offset: 0x0006AF5F
		// (set) Token: 0x060010CB RID: 4299 RVA: 0x0006CD67 File Offset: 0x0006AF67
		[DefaultValue(TextAlignment.Empty)]
		[Description("Determines how text is aligned in the column set header.")]
		public TextAlignment HeaderAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x0006CD9C File Offset: 0x0006AF9C
		// (set) Token: 0x060010CD RID: 4301 RVA: 0x0006CDA4 File Offset: 0x0006AFA4
		[DefaultValue(TextAlignment.Empty)]
		[Description("Determines how the line(s) of text are aligned in the header.")]
		public TextAlignment HeaderLineAlignment
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.a();
				}
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x0006CDD9 File Offset: 0x0006AFD9
		// (set) Token: 0x060010CF RID: 4303 RVA: 0x0006CDE1 File Offset: 0x0006AFE1
		[DefaultValue(true)]
		[Description("Indicates whether the columnset can be sized by the user.")]
		public bool AllowSize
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

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x0006CDEA File Offset: 0x0006AFEA
		// (set) Token: 0x060010D1 RID: 4305 RVA: 0x0006CDF2 File Offset: 0x0006AFF2
		[Description("Indicates whether the column set can be dragged by the user.")]
		[DefaultValue(true)]
		public bool AllowDrag
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value != this.d)
				{
					this.d = value;
				}
			}
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x0006CE04 File Offset: 0x0006B004
		internal JNSCC a(GridEXFormatStyle A_1, bool A_2)
		{
			JNSCC jnscc = new JNSCC(A_2);
			if (this.a == TextAlignment.Empty)
			{
				jnscc.a(JNSDI.a(A_1.TextAlignment));
			}
			else
			{
				jnscc.a(JNSDI.a(this.a));
			}
			jnscc.a(StringTrimming.EllipsisCharacter);
			if (this.b == TextAlignment.Empty)
			{
				jnscc.b(JNSDI.b(A_1.LineAlignment));
			}
			else
			{
				jnscc.b(JNSDI.b(this.b));
			}
			if (this.Table != null && this.Table.ColumnSetHeaderLines > 1)
			{
				jnscc.b(true);
			}
			return jnscc;
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x0006CE95 File Offset: 0x0006B095
		// (set) Token: 0x060010D4 RID: 4308 RVA: 0x0006CE9D File Offset: 0x0006B09D
		[Description("Indicates whether the column set should be shown in the field chooser window.")]
		[DefaultValue(true)]
		public bool ShowInFieldChooser
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					if (this.a() != null)
					{
						this.a().a(this);
					}
				}
			}
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0006CEC3 File Offset: 0x0006B0C3
		internal void h()
		{
			if (!JNSDI.a(this.a))
			{
				this.a = null;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x060010D6 RID: 4310 RVA: 0x0006CED9 File Offset: 0x0006B0D9
		// (set) Token: 0x060010D7 RID: 4311 RVA: 0x0006CEE1 File Offset: 0x0006B0E1
		[Description("The text to display in the tool tip for the header.")]
		[DefaultValue("")]
		public string HeaderToolTip
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				this.d = value;
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0006CEF3 File Offset: 0x0006B0F3
		void IFormatStyleOwner.InvalidateFormatStyleLayout()
		{
			this.a();
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x0006CEFB File Offset: 0x0006B0FB
		GridEX IFormatStyleOwner.GridEX
		{
			get
			{
				return this.a();
			}
		}

		// Token: 0x040005AD RID: 1453
		private int[] a;

		// Token: 0x040005AE RID: 1454
		private GridEXColumnSetCollection a;

		// Token: 0x040005AF RID: 1455
		private string a = global::a.a("");

		// Token: 0x040005B0 RID: 1456
		private static readonly int a = -1;

		// Token: 0x040005B1 RID: 1457
		internal int b;

		// Token: 0x040005B2 RID: 1458
		private string b = global::a.a("");

		// Token: 0x040005B3 RID: 1459
		private static readonly int c = -1;

		// Token: 0x040005B4 RID: 1460
		internal int d;

		// Token: 0x040005B5 RID: 1461
		private bool a = true;

		// Token: 0x040005B6 RID: 1462
		private GridEXFormatStyle a;

		// Token: 0x040005B7 RID: 1463
		private int e = -1;

		// Token: 0x040005B8 RID: 1464
		private string c = global::a.a("");

		// Token: 0x040005B9 RID: 1465
		private int f;

		// Token: 0x040005BA RID: 1466
		private GridEXColumn[,] a;

		// Token: 0x040005BB RID: 1467
		private bool b;

		// Token: 0x040005BC RID: 1468
		private int g;

		// Token: 0x040005BD RID: 1469
		private int h = -1;

		// Token: 0x040005BE RID: 1470
		private TextAlignment a;

		// Token: 0x040005BF RID: 1471
		private TextAlignment b;

		// Token: 0x040005C0 RID: 1472
		private bool c = true;

		// Token: 0x040005C1 RID: 1473
		private bool d = true;

		// Token: 0x040005C2 RID: 1474
		private bool e = true;

		// Token: 0x040005C3 RID: 1475
		private string d = global::a.a("");

		// Token: 0x040005C4 RID: 1476
		internal bool f;
	}
}
