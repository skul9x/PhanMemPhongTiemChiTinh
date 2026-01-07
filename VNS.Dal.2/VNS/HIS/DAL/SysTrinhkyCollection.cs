using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000227 RID: 551
	[Serializable]
	public class SysTrinhkyCollection : ActiveList<SysTrinhky, SysTrinhkyCollection>
	{
		// Token: 0x0600456D RID: 17773 RVA: 0x0011A8C4 File Offset: 0x00118AC4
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
