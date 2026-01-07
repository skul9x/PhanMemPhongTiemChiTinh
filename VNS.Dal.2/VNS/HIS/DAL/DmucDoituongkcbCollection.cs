using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200003A RID: 58
	[Serializable]
	public class DmucDoituongkcbCollection : ActiveList<DmucDoituongkcb, DmucDoituongkcbCollection>
	{
		// Token: 0x060005E6 RID: 1510 RVA: 0x00015168 File Offset: 0x00013368
		public DmucDoituongkcbCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucDoituongkcb dmucDoituongkcb = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucDoituongkcb.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucDoituongkcb, null);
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
						base.Remove(dmucDoituongkcb);
						break;
					}
				}
			}
			return this;
		}
	}
}
