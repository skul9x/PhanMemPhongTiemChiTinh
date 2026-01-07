using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200012E RID: 302
	[Serializable]
	public class KnDmucMadangkyCollection : ActiveList<KnDmucMadangky, KnDmucMadangkyCollection>
	{
		// Token: 0x0600293D RID: 10557 RVA: 0x0009E18C File Offset: 0x0009C38C
		public KnDmucMadangkyCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KnDmucMadangky knDmucMadangky = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = knDmucMadangky.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(knDmucMadangky, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(knDmucMadangky);
						break;
					}
				}
			}
			return this;
		}
	}
}
