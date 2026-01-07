using System;
using Aspose.Words.NS013;
using Aspose.Words.NS025;

namespace Aspose.Words.Properties
{
	// Token: 0x0200063A RID: 1594
	public class DocumentProperty
	{
		// Token: 0x06003D6E RID: 15726 RVA: 0x001430A4 File Offset: 0x001412A4
		internal DocumentProperty(enum0000a5 group, int id, string name, object value)
		{
			c0001c3.m000651(name, "name");
			c0001c3.m000650(value, "value");
			this.f0015ff = group;
			this.f0001ce = id;
			this.f00055e = name;
			this.Value = value;
		}

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06003D6F RID: 15727 RVA: 0x00143104 File Offset: 0x00141304
		public string Name
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06003D70 RID: 15728 RVA: 0x0014310C File Offset: 0x0014130C
		// (set) Token: 0x06003D71 RID: 15729 RVA: 0x00143114 File Offset: 0x00141314
		public object Value
		{
			get
			{
				return this.f000a82;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f000a82 = value;
				this.m000c48();
			}
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x00143130 File Offset: 0x00141330
		private void m000c48()
		{
			switch (this.Type)
			{
			case PropertyType.String:
				this.f000a82 = ((string)this.f000a82).Trim();
				return;
			case PropertyType.StringArray:
			{
				string[] array = (string[])this.f000a82;
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = DocumentProperty.m000c49(array[i]);
				}
				return;
			}
			case PropertyType.ObjectArray:
			{
				object[] array2 = (object[])this.f000a82;
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j] is string)
					{
						array2[j] = DocumentProperty.m000c49((string)array2[j]);
					}
				}
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06003D73 RID: 15731 RVA: 0x001431D4 File Offset: 0x001413D4
		private static string m000c49(string p0)
		{
			foreach (char c in p0)
			{
				if (c != ' ')
				{
					return p0;
				}
			}
			return string.Empty;
		}

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x06003D74 RID: 15732 RVA: 0x0014320C File Offset: 0x0014140C
		public PropertyType Type
		{
			get
			{
				if (this.f000a82 is string)
				{
					return PropertyType.String;
				}
				if (this.f000a82 is bool)
				{
					return PropertyType.Boolean;
				}
				if (this.f000a82 is DateTime)
				{
					return PropertyType.DateTime;
				}
				if (this.f000a82 is int || this.f000a82 is uint)
				{
					return PropertyType.Number;
				}
				if (this.f000a82 is double)
				{
					return PropertyType.Double;
				}
				if (this.f000a82 is string[])
				{
					return PropertyType.StringArray;
				}
				if (this.f000a82 is object[])
				{
					return PropertyType.ObjectArray;
				}
				return PropertyType.Other;
			}
		}

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06003D75 RID: 15733 RVA: 0x00143290 File Offset: 0x00141490
		// (set) Token: 0x06003D76 RID: 15734 RVA: 0x00143298 File Offset: 0x00141498
		internal string p00032c
		{
			get
			{
				return this.f0013d8;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f0013d8 = value;
			}
		}

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06003D77 RID: 15735 RVA: 0x001432AC File Offset: 0x001414AC
		internal int p0000a6
		{
			get
			{
				return this.f0001ce;
			}
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06003D78 RID: 15736 RVA: 0x001432B4 File Offset: 0x001414B4
		internal enum0000a5 p00032d
		{
			get
			{
				return this.f0015ff;
			}
		}

		// Token: 0x06003D79 RID: 15737 RVA: 0x001432BC File Offset: 0x001414BC
		public override string ToString()
		{
			switch (this.Type)
			{
			case PropertyType.Boolean:
				if (!(bool)this.f000a82)
				{
					return "N";
				}
				return "Y";
			case PropertyType.DateTime:
				return ((DateTime)this.f000a82).ToShortDateString();
			case PropertyType.Double:
				return this.f000a82.ToString();
			case PropertyType.Number:
				return this.f000a82.ToString();
			case PropertyType.String:
				return (string)this.f000a82;
			default:
				return this.f000a82.ToString();
			}
		}

		// Token: 0x06003D7A RID: 15738 RVA: 0x00143348 File Offset: 0x00141548
		public int ToInt()
		{
			return (int)this.Value;
		}

		// Token: 0x06003D7B RID: 15739 RVA: 0x00143358 File Offset: 0x00141558
		public double ToDouble()
		{
			return (double)this.Value;
		}

		// Token: 0x06003D7C RID: 15740 RVA: 0x00143368 File Offset: 0x00141568
		public DateTime ToDateTime()
		{
			return (DateTime)this.Value;
		}

		// Token: 0x06003D7D RID: 15741 RVA: 0x00143378 File Offset: 0x00141578
		public bool ToBool()
		{
			return (bool)this.Value;
		}

		// Token: 0x06003D7E RID: 15742 RVA: 0x00143388 File Offset: 0x00141588
		internal DocumentProperty m0000f3()
		{
			return (DocumentProperty)base.MemberwiseClone();
		}

		// Token: 0x04002C28 RID: 11304
		internal const int f0015fe = 2;

		// Token: 0x04002C29 RID: 11305
		private readonly enum0000a5 f0015ff;

		// Token: 0x04002C2A RID: 11306
		private readonly int f0001ce;

		// Token: 0x04002C2B RID: 11307
		private readonly string f00055e = "";

		// Token: 0x04002C2C RID: 11308
		private object f000a82;

		// Token: 0x04002C2D RID: 11309
		private string f0013d8 = "";
	}
}
