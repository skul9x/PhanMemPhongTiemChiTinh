using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000036 RID: 54
	[Serializable]
	public class DmucDoituongkcbCollection : ActiveList<DmucDoituongkcb, DmucDoituongkcbCollection>
	{
		// Token: 0x06000529 RID: 1321 RVA: 0x000128C0 File Offset: 0x00010AC0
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
