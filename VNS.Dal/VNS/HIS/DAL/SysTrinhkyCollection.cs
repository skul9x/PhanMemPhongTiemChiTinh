using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000197 RID: 407
	[Serializable]
	public class SysTrinhkyCollection : ActiveList<SysTrinhky, SysTrinhkyCollection>
	{
		// Token: 0x060030A7 RID: 12455 RVA: 0x000C0E5C File Offset: 0x000BF05C
		public SysTrinhkyCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysTrinhky sysTrinhky = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysTrinhky.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysTrinhky, null);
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
						base.Remove(sysTrinhky);
						break;
					}
				}
			}
			return this;
		}
	}
}
